using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Orders.Queries.GetMyOrders;

public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, List<OrderDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMyOrdersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var customerSession = await _context.CustomerSessions.AsNoTracking()
            .FirstOrDefaultAsync(cs => cs.SessionToken == request.CustomerSessionToken, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomerSession), request.CustomerSessionToken);

        var orders = await _context.Orders.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Modifiers)
            .Where(o => o.CustomerSessionId == customerSession.Id)
            .OrderByDescending(o => o.SubmittedAt)
            .ToListAsync(cancellationToken);

        return orders.Select(OrderResultMapper.ToOrderDto).ToList();
    }
}
