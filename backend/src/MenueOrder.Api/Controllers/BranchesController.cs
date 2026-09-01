using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Application.Features.Branches.Commands.UpdateBranch;
using MenueOrder.Application.Features.Branches.Commands.UpdateBranchStatus;
using MenueOrder.Application.Features.Branches.Queries.GetBranchById;
using MenueOrder.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>
/// Manages individual branches. Reachable anonymously (self-service restaurant onboarding, before any staff
/// account exists), but every handler scopes a logged-in Owner/Admin to their own restaurant only — see the
/// ICurrentUser.RestaurantId checks in each Application-layer handler.
/// </summary>
[ApiController]
[Route("api/v1/branches")]
public class BranchesController : ControllerBase
{
    private readonly ISender _sender;

    public BranchesController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Gets a single branch by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BranchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BranchDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetBranchByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Updates a branch's settings.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(BranchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BranchDto>> Update(Guid id, [FromBody] BranchRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateBranchCommand(
            id,
            request.Name,
            request.Address,
            request.City,
            request.Latitude,
            request.Longitude,
            request.GeofenceRadiusMeters,
            request.TaxRatePercent,
            request.ServiceChargePercent,
            request.CurrencyOverride,
            request.OpeningHours,
            request.MaxOrdersPerCustomerSessionPerWindow,
            request.RateLimitWindowMinutes);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>Activates or deactivates a branch.</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(BranchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BranchDto>> UpdateStatus(Guid id, [FromBody] BranchStatusRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<BranchStatus>(request.Status, ignoreCase: true, out var status))
        {
            return ValidationProblem($"'{request.Status}' is not a valid branch status.");
        }

        var result = await _sender.Send(new UpdateBranchStatusCommand(id, status), cancellationToken);
        return Ok(result);
    }
}
