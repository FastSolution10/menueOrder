using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Orders.Commands.SubmitOrder;

public class SubmitOrderCommandHandler : IRequestHandler<SubmitOrderCommand, OrderDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IRealtimeNotifier _notifier;

    public SubmitOrderCommandHandler(IApplicationDbContext context, IRealtimeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public async Task<OrderDto> Handle(SubmitOrderCommand request, CancellationToken cancellationToken)
    {
        var customerSession = await _context.CustomerSessions
            .Include(cs => cs.TableSession)
            .FirstOrDefaultAsync(cs => cs.SessionToken == request.CustomerSessionToken, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomerSession), request.CustomerSessionToken);

        var order = await new OrderBuilder(_context, _notifier).BuildAsync(
            customerSession, "Client", null, request.Lines, cancellationToken, request.Latitude, request.Longitude);

        return OrderResultMapper.ToOrderDto(order);
    }
}
