using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Common;

public interface IApplicationDbContext
{
    DbSet<Restaurant> Restaurants { get; }
    DbSet<Branch> Branches { get; }
    DbSet<StaffUser> StaffUsers { get; }
    DbSet<StaffAssignment> StaffAssignments { get; }
    DbSet<Station> Stations { get; }
    DbSet<Table> Tables { get; }
    DbSet<MenuCategory> MenuCategories { get; }
    DbSet<MenuItem> MenuItems { get; }
    DbSet<ModifierGroup> ModifierGroups { get; }
    DbSet<Modifier> Modifiers { get; }
    DbSet<TableSession> TableSessions { get; }
    DbSet<CustomerSession> CustomerSessions { get; }
    DbSet<AuditLogEntry> AuditLogEntries { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<OrderItemModifier> OrderItemModifiers { get; }
    DbSet<Ticket> Tickets { get; }
    DbSet<Check> Checks { get; }
    DbSet<CheckCustomerBreakdown> CheckCustomerBreakdowns { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Receipt> Receipts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
