using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Application.Features.Staff.Commands.Login;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>The Staff Login screen's backend — entirely separate from the customer ordering flow.</summary>
[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Logs a staff user in with email/phone + password, returning a bearer token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResultDto>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new LoginCommand(request.EmailOrPhone, request.Password), cancellationToken);
        return Ok(result);
    }
}
