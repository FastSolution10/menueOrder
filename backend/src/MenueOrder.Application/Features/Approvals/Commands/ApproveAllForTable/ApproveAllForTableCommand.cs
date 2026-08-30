using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Approvals.Commands.ApproveAllForTable;

/// <summary>Bulk "Approve all" — still logs each item individually.</summary>
public record ApproveAllForTableCommand(Guid TableId) : IRequest<List<OrderItemDto>>;
