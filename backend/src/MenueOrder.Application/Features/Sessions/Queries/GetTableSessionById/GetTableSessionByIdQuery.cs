using MediatR;
using MenueOrder.Application.Features.Sessions.DTOs;

namespace MenueOrder.Application.Features.Sessions.Queries.GetTableSessionById;

/// <summary>The Table Session Monitor drill-in — one table's customer sessions.</summary>
public record GetTableSessionByIdQuery(Guid TableSessionId) : IRequest<TableSessionDetailDto>;
