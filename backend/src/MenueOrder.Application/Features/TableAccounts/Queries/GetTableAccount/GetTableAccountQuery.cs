using MediatR;
using MenueOrder.Application.Features.TableAccounts.DTOs;

namespace MenueOrder.Application.Features.TableAccounts.Queries.GetTableAccount;

/// <summary>Live preview before Generate Check; once a Check exists for this TableSession, returns the frozen numbers instead.</summary>
public record GetTableAccountQuery(Guid TableSessionId, decimal? PreviewDiscountAmount, string? PreviewDiscountLabel) : IRequest<TableAccountDto>;
