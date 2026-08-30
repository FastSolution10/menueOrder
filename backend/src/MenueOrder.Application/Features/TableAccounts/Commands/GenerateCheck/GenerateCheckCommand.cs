using MediatR;
using MenueOrder.Application.Features.TableAccounts.DTOs;

namespace MenueOrder.Application.Features.TableAccounts.Commands.GenerateCheck;

/// <summary>Locks the TableSession into Bill Requested and freezes the check numbers.</summary>
public record GenerateCheckCommand(Guid TableSessionId, decimal DiscountAmount, string? DiscountLabel) : IRequest<TableAccountDto>;
