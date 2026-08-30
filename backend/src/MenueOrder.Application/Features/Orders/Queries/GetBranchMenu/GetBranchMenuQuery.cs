using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Queries.GetBranchMenu;

/// <summary>The public, Available-only menu customers browse — distinct from the staff menu-management endpoints.</summary>
public record GetBranchMenuQuery(Guid BranchId) : IRequest<BranchMenuDto>;
