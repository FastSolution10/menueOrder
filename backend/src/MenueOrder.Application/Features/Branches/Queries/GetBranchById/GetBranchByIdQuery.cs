using MediatR;
using MenueOrder.Application.Features.Branches.DTOs;

namespace MenueOrder.Application.Features.Branches.Queries.GetBranchById;

public record GetBranchByIdQuery(Guid Id) : IRequest<BranchDto>;
