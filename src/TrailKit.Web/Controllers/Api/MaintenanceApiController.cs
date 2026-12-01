// Author: Caleb
// Purpose: Web API for UC5 that returns gear maintenance status and history as JSON.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos;
using TrailKit.Application.Services;
using TrailKit.Domain.Enums;

namespace TrailKit.Web.Controllers.Api;

/// <summary>
/// Read-only JSON endpoints for maintenance. Maintenance is still logged through the Maintenance pages.
/// </summary>
[ApiController]
[Route("api/maintenance")]
[Authorize(Roles = "CounterStaff,Manager")]
public class MaintenanceApiController : ControllerBase
{
    /// <summary>UC5 business logic.</summary>
    private readonly IMaintenanceService _maintenanceService;

    /// <summary>Creates the controller.</summary>
    /// <param name="maintenanceService">UC5 business logic, injected by Program.cs.</param>
    public MaintenanceApiController(IMaintenanceService maintenanceService)
    {
        _maintenanceService = maintenanceService;
    }

    /// <summary>Lists gear, most urgent first. GET api/maintenance?level=Due</summary>
    /// <param name="level">Due, Approaching or None; omit for all gear.</param>
    /// <returns>JSON list of each item's maintenance status.</returns>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MaintenanceStatusDto>>> Get([FromQuery] MaintenanceAlertLevel? level)
    {
        IReadOnlyList<MaintenanceStatusDto> all = await _maintenanceService.GetDashboardAsync();
        return Ok(level == null ? all : all.Where(s => s.AlertLevel == level).ToList());
    }

    /// <summary>Gets one gear item's status. GET api/maintenance/3</summary>
    /// <param name="gearId">The gear item.</param>
    /// <returns>The status as JSON, or 404 with an error message when the item does not exist.</returns>
    [HttpGet("{gearId:int}")]
    public async Task<ActionResult<MaintenanceStatusDto>> GetStatus(int gearId)
    {
        ServiceResult<MaintenanceStatusDto> result = await _maintenanceService.GetStatusAsync(gearId);
        return result.Success ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Gets one gear item's service history. GET api/maintenance/3/history</summary>
    /// <param name="gearId">The gear item.</param>
    /// <returns>The history as JSON, newest first, with the total cost.</returns>
    [HttpGet("{gearId:int}/history")]
    public async Task<ActionResult<MaintenanceHistoryDto>> GetHistory(int gearId)
    {
        return Ok(await _maintenanceService.GetHistoryAsync(gearId));
    }
}