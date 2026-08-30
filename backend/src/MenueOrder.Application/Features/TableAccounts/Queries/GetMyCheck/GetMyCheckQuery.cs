using MediatR;
using MenueOrder.Application.Features.TableAccounts.DTOs;

namespace MenueOrder.Application.Features.TableAccounts.Queries.GetMyCheck;

public record GetMyCheckQuery(string CustomerSessionToken) : IRequest<MyCheckDto>;
