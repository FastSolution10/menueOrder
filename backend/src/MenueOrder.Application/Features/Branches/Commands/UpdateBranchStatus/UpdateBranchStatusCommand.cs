using MediatR;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Branches.Commands.UpdateBranchStatus;

public record UpdateBranchStatusCommand(Guid Id, BranchStatus Status) : IRequest<BranchDto>;
