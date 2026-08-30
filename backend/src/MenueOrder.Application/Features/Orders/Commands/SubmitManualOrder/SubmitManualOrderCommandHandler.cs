using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Orders.Commands.SubmitManualOrder;

public class SubmitManualOrderCommandHandler : IRequestHandler<SubmitManualOrderCommand, OrderDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public SubmitManualOrderCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<OrderDto> Handle(SubmitManualOrderCommand request, CancellationToken cancellationToken)
    {
        var customerSession = await _context.CustomerSessions
            .Include(cs => cs.TableSession)
            .FirstOrDefaultAsync(cs => cs.Id == request.CustomerSessionId, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomerSession), request.CustomerSessionId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, customerSession.TableSession.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, customerSession.TableSession.BranchId))
        {
            throw new ForbiddenException("You can only place orders for branches you manage.");
        }

        var order = await new OrderBuilder(_context, _notifier).BuildAsync(customerSession, "Captain", _currentUser.UserId, request.Lines, cancellationToken);

        return OrderResultMapper.ToOrderDto(order);
    }
}
