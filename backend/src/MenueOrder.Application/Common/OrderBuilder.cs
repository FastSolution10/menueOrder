using MenueOrder.Application.Features.Orders.Commands;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Common;

/// <summary>Shared order-submission logic for the customer cart flow and Captain Manual Ordering.</summary>
public class OrderBuilder
{
    private readonly IApplicationDbContext _context;
    private readonly IRealtimeNotifier _notifier;

    public OrderBuilder(IApplicationDbContext context, IRealtimeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public async Task<Order> BuildAsync(
        CustomerSession customerSession,
        string actorType,
        Guid? actorId,
        List<CartLineInput> lines,
        CancellationToken cancellationToken,
        decimal? latitude = null,
        decimal? longitude = null)
    {
        if (customerSession.Status != CustomerSessionStatus.Active || customerSession.TableSession.Status != TableSessionStatus.Active)
        {
            throw new ForbiddenException("This table isn't accepting new orders right now.");
        }

        if (lines.Count == 0)
        {
            throw new ConflictException("Add at least one item before submitting an order.");
        }

        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == customerSession.TableSession.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), customerSession.TableSession.BranchId);

        // Captain's Manual Ordering is staff-verified in person — rate limiting and the geofence
        // re-check only apply to the customer's own self-service submissions.
        if (actorType == "Client")
        {
            await EnforceRateLimitAsync(customerSession.Id, branch, cancellationToken);
            EnforceGeofence(branch, latitude, longitude, customerSession.TableSession.TableId);
        }

        var menuItemIds = lines.Select(l => l.MenuItemId).Distinct().ToList();
        var menuItems = await _context.MenuItems
            .Include(i => i.ModifierGroups).ThenInclude(g => g.Modifiers)
            .Where(i => menuItemIds.Contains(i.Id) && i.BranchId == customerSession.TableSession.BranchId)
            .ToDictionaryAsync(i => i.Id, cancellationToken);

        var order = new Order
        {
            CustomerSessionId = customerSession.Id,
            TableSessionId = customerSession.TableSessionId,
            BranchId = customerSession.TableSession.BranchId,
        };

        foreach (var line in lines)
        {
            if (!menuItems.TryGetValue(line.MenuItemId, out var menuItem))
            {
                throw new NotFoundException(nameof(MenuItem), line.MenuItemId);
            }

            if (menuItem.Availability != MenuItemAvailability.Available)
            {
                throw new ConflictException($"'{menuItem.Name}' is no longer available — please remove it and try again.");
            }

            if (line.Quantity < 1)
            {
                throw new ConflictException($"'{menuItem.Name}' needs a quantity of at least 1.");
            }

            var selectedModifiers = ValidateAndResolveModifiers(menuItem, line.SelectedModifierIds);

            var orderItem = new OrderItem
            {
                MenuItemId = menuItem.Id,
                ItemNameSnapshot = menuItem.Name,
                UnitPriceSnapshot = menuItem.Price,
                Quantity = line.Quantity,
                Status = OrderItemStatus.PendingApproval,
                Modifiers = selectedModifiers.Select(m => new OrderItemModifier
                {
                    ModifierId = m.Id,
                    NameSnapshot = m.Name,
                    PriceAdjustmentSnapshot = m.PriceAdjustment,
                }).ToList(),
            };

            order.Items.Add(orderItem);
        }

        _context.Orders.Add(order);

        var now = DateTime.UtcNow;
        customerSession.LastActivityAt = now;
        customerSession.TableSession.LastActivityAt = now;

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = customerSession.TableSession.BranchId,
            TableId = customerSession.TableSession.TableId,
            Action = "order_submitted",
            ActorType = actorType,
            ActorId = actorId,
            Success = true,
            Details = $"{order.Items.Count} item(s)",
        });

        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyBranchAsync(customerSession.TableSession.BranchId, "OrderSubmitted", new { order.Id, order.TableSessionId }, cancellationToken);

        return order;
    }

    private async Task EnforceRateLimitAsync(Guid customerSessionId, Branch branch, CancellationToken cancellationToken)
    {
        var windowStart = DateTime.UtcNow.AddMinutes(-branch.RateLimitWindowMinutes);
        var recentOrderCount = await _context.Orders
            .CountAsync(o => o.CustomerSessionId == customerSessionId && o.SubmittedAt >= windowStart, cancellationToken);

        if (recentOrderCount >= branch.MaxOrdersPerCustomerSessionPerWindow)
        {
            _context.AuditLogEntries.Add(new AuditLogEntry
            {
                BranchId = branch.Id,
                Action = "rate_limit_exceeded",
                ActorType = "Client",
                Success = false,
                Details = $"{recentOrderCount} orders in the last {branch.RateLimitWindowMinutes} minute(s)",
            });
            throw new ForbiddenException("You're submitting orders too quickly — please wait a moment and try again.");
        }
    }

    private void EnforceGeofence(Branch branch, decimal? latitude, decimal? longitude, Guid tableId)
    {
        if (!branch.Latitude.HasValue || !branch.Longitude.HasValue)
        {
            return;
        }

        if (latitude is null || longitude is null)
        {
            _context.AuditLogEntries.Add(new AuditLogEntry
            {
                BranchId = branch.Id,
                TableId = tableId,
                Action = "geofence_recheck_fail",
                ActorType = "Client",
                Success = false,
                Details = "location_missing",
            });
            throw new ForbiddenException("Please enable location to submit an order.");
        }

        var distance = GeofenceChecker.DistanceMeters(branch.Latitude.Value, branch.Longitude.Value, latitude.Value, longitude.Value);
        if (distance > branch.GeofenceRadiusMeters)
        {
            _context.AuditLogEntries.Add(new AuditLogEntry
            {
                BranchId = branch.Id,
                TableId = tableId,
                Action = "geofence_recheck_fail",
                ActorType = "Client",
                Success = false,
                Details = "out_of_range",
            });
            throw new ForbiddenException("You must be at the restaurant to order — please ask a Captain for a Manual Order.");
        }
    }

    private static List<Modifier> ValidateAndResolveModifiers(MenuItem menuItem, List<Guid> selectedModifierIds)
    {
        var allGroupModifierIds = menuItem.ModifierGroups.SelectMany(g => g.Modifiers).Select(m => m.Id).ToHashSet();
        var unknown = selectedModifierIds.Where(id => !allGroupModifierIds.Contains(id)).ToList();
        if (unknown.Count > 0)
        {
            throw new ConflictException($"'{menuItem.Name}' has a modifier selection that no longer exists — please rebuild this line.");
        }

        var resolved = new List<Modifier>();
        foreach (var group in menuItem.ModifierGroups)
        {
            var selectedInGroup = group.Modifiers.Where(m => selectedModifierIds.Contains(m.Id)).ToList();

            switch (group.SelectionType)
            {
                case ModifierSelectionType.RequiredSingle when selectedInGroup.Count != 1:
                    throw new ConflictException($"'{menuItem.Name}' requires exactly one choice for '{group.Name}'.");
                case ModifierSelectionType.RequiredMulti when selectedInGroup.Count == 0:
                    throw new ConflictException($"'{menuItem.Name}' requires at least one choice for '{group.Name}'.");
            }

            if (group.SelectionType != ModifierSelectionType.RequiredSingle && selectedInGroup.Count > group.MaxQuantity)
            {
                throw new ConflictException($"'{menuItem.Name}' allows at most {group.MaxQuantity} choice(s) for '{group.Name}'.");
            }

            if (selectedInGroup.Any(m => !m.IsAvailable))
            {
                throw new ConflictException($"A selected option for '{group.Name}' on '{menuItem.Name}' is no longer available.");
            }

            resolved.AddRange(selectedInGroup);
        }

        return resolved;
    }
}
