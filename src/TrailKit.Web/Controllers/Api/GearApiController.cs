// Author: Alison
// Purpose: Web API for UC2 Gear Management: sends gear catalog data as JSON to the management view.
// Only managers may call it. Alternative to using the UI.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Services;

namespace TrailKit.Web.Controllers.Api;

/// <summary>
/// Management API for reading gear catalog data.
/// </summary>
[ApiController]
[Route("api/gear")]
[Authorize(Roles = "Manager")]
public class GearApiController : ControllerBase
{
    private readonly GearCatalogService _gearCatalogService;

    /// <summary>Creates the controller.</summary>
    /// <param name="gearCatalogService">Gear catalog business logic.</param>
    public GearApiController(GearCatalogService gearCatalogService)
    {
        _gearCatalogService = gearCatalogService;
    }

    /// <summary>Gets all gear in the catalog.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>JSON list of gear items.</returns>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GearDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await _gearCatalogService.GetAllGearAsync(cancellationToken));
    }

    /// <summary>Gets gear currently available for reservation.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>JSON list of available gear items.</returns>
    [HttpGet("available")]
    public async Task<ActionResult<IReadOnlyList<GearDto>>> GetAvailable(
        CancellationToken cancellationToken)
    {
        return Ok(await _gearCatalogService.GetAvailableGearAsync(cancellationToken));
    }

    /// <summary>Gets one gear item with its management details.</summary>
    /// <param name="id">Gear item ID.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The gear item, or 404 if it does not exist.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GearManagementDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        GearManagementDto? gear =
            await _gearCatalogService.GetGearForManagementByIdAsync(id, cancellationToken);

        return gear is null ? NotFound() : Ok(gear);
    }
}