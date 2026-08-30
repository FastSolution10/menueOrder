using MediatR;
using MenueOrder.Application.Features.Sessions.DTOs;

namespace MenueOrder.Application.Features.Sessions.Queries.GetCustomerSession;

/// <summary>Resumes a browser's stored session on page reload — "Continue previous session".</summary>
public record GetCustomerSessionQuery(string SessionToken) : IRequest<ScanResultDto>;
