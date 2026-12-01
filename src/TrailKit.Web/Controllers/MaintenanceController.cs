// Author: Caleb
// Purpose: The maintenance pages for UC5: the Maintenance Dashboard and the Log Maintenance form.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos;
using TrailKit.Application.Services;
using TrailKit.Domain.Enums;
using TrailKit.Web.Models.ViewModels;

namespace TrailKit.Web.Controllers;

/// <summary>
/// Pages staff use to see which gear needs service and to record the work.
/// All business rules live in MaintenanceService; this controller only moves data between it and the views.
/// </summary>
[Authorize(Roles = "CounterStaff,Manager")]
public class MaintenanceController : Controller
{
    /// <summary>UC5 business logic.</summary>
    private readonly IMaintenanceService _maintenanceService;

    /// <summary>Creates the controller.</summary>
    /// <param name="maintenanceService">UC5 business logic, injected by Program.cs.</param>
    public MaintenanceController(IMaintenanceService maintenanceService)
    {
        _maintenanceService = maintenanceService;
    }

    /// <summary>
    /// Shows the Maintenance Dashboard, most urgent items first.
    /// </summary>
    /// <param name="level">Show only this alert level, or null for all gear.</param>
    /// <returns>The dashboard page.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(MaintenanceAlertLevel? level)
    {
        List<MaintenanceItemViewModel> all = (await _maintenanceService.GetDashboardAsync())
            .Select(ToItem)
            .ToList();

        var model = new MaintenanceDashboardViewModel
        {
            Filter = level,
            Items = level == null ? all : all.Where(i => i.AlertLevel == level).ToList(),
            DueCount = all.Count(i => i.AlertLevel == MaintenanceAlertLevel.Due),
            ApproachingCount = all.Count(i => i.AlertLevel == MaintenanceAlertLevel.Approaching),
            TotalCount = all.Count,
            StatusMessage = TempData["Message"] as string
        };

        return View(model);
    }

    /// <summary>
    /// Shows the Log Maintenance form for one gear item, with its service history.
    /// </summary>
    /// <param name="id">The gear item id.</param>
    /// <returns>The form, or a redirect to the dashboard when the item does not exist.</returns>
    [HttpGet]
    public async Task<IActionResult> Log(int id)
    {
        ServiceResult<MaintenanceStatusDto> gear = await _maintenanceService.GetStatusAsync(id);

        if (!gear.Success)
        {
            TempData["Error"] = gear.Error;
            return RedirectToAction(nameof(Index));
        }

        var model = new LogMaintenanceViewModel { GearId = id };
        await FillDisplayFieldsAsync(model, gear.Value!);

        return View(model);
    }

    /// <summary>
    /// Saves a maintenance job.
    /// </summary>
    /// <param name="model">The details staff entered.</param>
    /// <returns>The form again with errors, or a redirect to the dashboard with a confirmation.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Log(LogMaintenanceViewModel model)
    {
        ServiceResult<MaintenanceStatusDto> gear = await _maintenanceService.GetStatusAsync(model.GearId);

        if (!gear.Success)
        {
            TempData["Error"] = gear.Error;
            return RedirectToAction(nameof(Index));
        }

        if (ModelState.IsValid)
        {
            ServiceResult<int> result = await _maintenanceService.LogAsync(
                model.GearId, model.ServicedOn, model.WorkDone, model.Cost!.Value, DateTime.Today);

            if (result.Success)
            {
                TempData["Message"] = $"Logged ${model.Cost:0.00} of maintenance on {gear.Value!.GearName} ({gear.Value.GearSerial}). Use count reset to 0.";
                return RedirectToAction(nameof(Index));
            }

            // The service caught a business rule the form could not, such as gear that is out on a rental.
            ModelState.AddModelError(string.Empty, result.Error ?? "The maintenance could not be saved.");
        }

        await FillDisplayFieldsAsync(model, gear.Value!);
        return View(model);
    }

    /// <summary>
    /// Marks gear that came back dirty as cleaned.
    /// </summary>
    /// <param name="id">The gear item id.</param>
    /// <returns>A redirect to the dashboard with a confirmation or an error.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkCleaned(int id)
    {
        ServiceResult<GearStatus> result = await _maintenanceService.MarkCleanedAsync(id);

        if (result.Success)
        {
            TempData["Message"] = result.Value == GearStatus.Available
                ? $"Gear #{id} marked cleaned and back on the shelf."
                : $"Gear #{id} marked cleaned. It is due for maintenance, so it went to repair.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Fills the form's display-only fields and history, which are not posted back with the form.
    /// </summary>
    /// <param name="model">The form to fill.</param>
    /// <param name="gear">The gear item being serviced.</param>
    private async Task FillDisplayFieldsAsync(LogMaintenanceViewModel model, MaintenanceStatusDto gear)
    {
        MaintenanceHistoryDto history = await _maintenanceService.GetHistoryAsync(gear.GearId);

        model.GearName = $"{gear.GearName} ({gear.GearSerial})";
        model.UseCount = gear.UseCount;
        model.Threshold = gear.Threshold;
        model.History = history.Records;
        model.TotalCost = history.TotalCost;
    }

    /// <summary>
    /// Copies a service result into a dashboard row.
    /// </summary>
    /// <param name="s">The gear's maintenance status from MaintenanceService.</param>
    /// <returns>The row the view shows.</returns>
    private static MaintenanceItemViewModel ToItem(MaintenanceStatusDto s) => new()
    {
        GearId = s.GearId,
        GearName = s.GearName,
        GearSerial = s.GearSerial,
        GearType = s.GearType,
        Status = s.Status,
        UseCount = s.UseCount,
        Threshold = s.Threshold,
        AlertLevel = s.AlertLevel,
        UsesUntilDue = s.UsesUntilDue,
        UsesPastThreshold = s.UsesPastThreshold
    };
}