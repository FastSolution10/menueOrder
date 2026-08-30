using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;

namespace MenueOrder.Application.Features.Staff.Commands.Login;

public record LoginCommand(string EmailOrPhone, string Password) : IRequest<AuthResultDto>;
