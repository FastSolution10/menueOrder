using MediatR;
using MenueOrder.Application.Features.Sessions.DTOs;

namespace MenueOrder.Application.Features.Sessions.Commands.CreateManualCustomerSession;

/// <summary>Captain-initiated fallback for customers who fail the location check or have no smartphone.</summary>
public record CreateManualCustomerSessionCommand(Guid TableId) : IRequest<ScanResultDto>;
