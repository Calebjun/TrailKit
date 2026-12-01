// Author: Caleb
// Purpose: Web API for UC3 that returns pickups and active rentals as JSON.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos;
using TrailKit.Application.Services;

namespace TrailKit.Web.Controllers.Api;

/// <summary>
/// Read-only JSON endpoints for the counter. Pickups and returns are still done through the Counter pages,
/// so every change goes through the same forms and anti-forgery checks.
/// </summary>
[ApiController]
[Route("api/rentals")]
[Authorize(Roles = "CounterStaff,Manager")]
public class RentalsApiController : ControllerBase
{
    /// <summary>UC3 business logic.</summary>
    private readonly IRentalService _rentalService;

    /// <summary>Creates the controller.</summary>
    /// <param name="rentalService">UC3 business logic, injected by Program.cs.</param>
    public RentalsApiController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    /// <summary>Lists the reservations ready for pickup today. GET api/rentals/pickups?search=sam</summary>
    /// <param name="search">An optional customer name or reservation number.</param>
    /// <returns>JSON list of reservations.</returns>
    [HttpGet("pickups")]
    public async Task<ActionResult<IReadOnlyList<PickupItemDto>>> GetPickups([FromQuery] string? search)
    {
        return Ok(await _rentalService.GetPickupDeskAsync(DateTime.Today, search));
    }

    /// <summary>Lists every rental that is out, due soonest first. GET api/rentals/active</summary>
    /// <returns>JSON list of active rentals.</returns>
    [HttpGet("active")]
    public async Task<ActionResult<IReadOnlyList<ActiveRentalDto>>> GetActive()
    {
        return Ok(await _rentalService.GetActiveRentalsAsync());
    }

    /// <summary>Gets one active rental. GET api/rentals/5</summary>
    /// <param name="id">The rental number.</param>
    /// <returns>The rental as JSON, or 404 with an error message when it is not out.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActiveRentalDto>> Get(int id)
    {
        ServiceResult<ActiveRentalDto> result = await _rentalService.GetActiveRentalAsync(id);
        return result.Success ? Ok(result.Value) : NotFound(new { error = result.Error });
    }
}