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

    public SubmitOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto> Handle(SubmitOrderCommand request, CancellationToken cancellationToken)
    {
        var customerSession = await _context.CustomerSessions
            .Include(cs => cs.TableSession)
            .FirstOrDefaultAsync(cs => cs.SessionToken == request.CustomerSessionToken, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomerSession), request.CustomerSessionToken);

        var order = await new OrderBuilder(_context).BuildAsync(
            customerSession, "Client", null, request.Lines, cancellationToken, request.Latitude, request.Longitude);

        return OrderResultMapper.ToOrderDto(order);
    }
}
