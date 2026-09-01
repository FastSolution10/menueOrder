using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Application.Features.Branches.Commands.CreateBranch;
using MenueOrder.Application.Features.Branches.Queries.GetBranchesByRestaurant;
using MenueOrder.Application.Features.Restaurants.DTOs;
using MenueOrder.Application.Features.Restaurants.Commands.CreateRestaurant;
using MenueOrder.Application.Features.Restaurants.Commands.UpdateRestaurant;
using MenueOrder.Application.Features.Restaurants.Queries.GetRestaurantById;
using MenueOrder.Application.Features.Restaurants.Queries.GetRestaurants;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Application.Features.Staff.Commands.CreateOwner;
using MenueOrder.Application.Features.Staff.Commands.CreateStaffUser;
using MenueOrder.Application.Features.Staff.Queries.GetStaffUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>
/// Manages restaurants and branches. Reachable anonymously (self-service restaurant onboarding, before any
/// staff account exists), but every handler scopes a logged-in Owner/Admin to their own restaurant only —
/// see the ICurrentUser.RestaurantId checks in each Application-layer handler.
/// </summary>
[ApiController]
[Route("api/v1/restaurants")]
public class RestaurantsController : ControllerBase
{
    private readonly ISender _sender;

    public RestaurantsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Gets a paged list of restaurants.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<RestaurantDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetRestaurantsQuery(page, pageSize), cancellationToken);
        return Ok(result);
    }

    /// <summary>Gets a single restaurant by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetRestaurantByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a new restaurant.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RestaurantDto>> Create([FromBody] RestaurantRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateRestaurantCommand(request.Name, request.LegalName, request.LogoUrl, request.DefaultCurrency);
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Updates an existing restaurant's profile.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> Update(Guid id, [FromBody] RestaurantRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateRestaurantCommand(id, request.Name, request.LegalName, request.LogoUrl, request.DefaultCurrency);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>Gets a paged list of branches belonging to a restaurant.</summary>
    [HttpGet("{restaurantId:guid}/branches")]
    [ProducesResponseType(typeof(PagedResult<BranchDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BranchDto>>> GetBranches(Guid restaurantId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetBranchesByRestaurantQuery(restaurantId, page, pageSize), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a new branch under a restaurant.</summary>
    [HttpPost("{restaurantId:guid}/branches")]
    [ProducesResponseType(typeof(BranchDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BranchDto>> CreateBranch(Guid restaurantId, [FromBody] BranchRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateBranchCommand(
            restaurantId,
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
        return CreatedAtAction(nameof(BranchesController.GetById), "Branches", new { id = result.Id }, result);
    }

    /// <summary>
    /// One-time bootstrap of the restaurant's Owner account. Unauthenticated by design — there's no Owner yet
    /// to authorize against — but rejected once an Owner already exists.
    /// </summary>
    [HttpPost("{restaurantId:guid}/owner")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(StaffUserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffUserDto>> CreateOwner(Guid restaurantId, [FromBody] CreateOwnerRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateOwnerCommand(restaurantId, request.Name, request.Email, request.Password);
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(StaffUsersController.GetById), "StaffUsers", new { id = result.Id }, result);
    }

    /// <summary>Gets a paged list of staff users (Name/Email/Role/Branch(es)/Status) for this restaurant.</summary>
    [HttpGet("{restaurantId:guid}/staff-users")]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(typeof(PagedResult<StaffUserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<StaffUserDto>>> GetStaffUsers(Guid restaurantId, [FromQuery] Guid? branchId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetStaffUsersQuery(restaurantId, branchId, page, pageSize), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a Captain, Kitchen, or (Owner-only) Admin staff user for this restaurant.</summary>
    [HttpPost("{restaurantId:guid}/staff-users")]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(typeof(StaffUserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffUserDto>> CreateStaffUser(Guid restaurantId, [FromBody] CreateStaffUserRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateStaffUserCommand(
            restaurantId,
            request.Name,
            request.Email,
            request.Phone,
            request.Role,
            request.BranchIds,
            request.StationIds ?? new List<Guid>());
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(StaffUsersController.GetById), "StaffUsers", new { id = result.Id }, result);
    }
}
