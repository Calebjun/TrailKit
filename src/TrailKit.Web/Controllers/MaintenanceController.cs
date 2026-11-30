// Author: Caleb
// Purpose: The maintenance pages for UC5: the Maintenance Dashboard and the Log Maintenance form.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos;
using TrailKit.Application.Rules;
using TrailKit.Application.Services;
using TrailKit.Domain.Enums;
using TrailKit.Web.Models.ViewModels;

namespace TrailKit.Web.Controllers;

/// <summary>
/// Pages staff use to see which gear needs service and to record the work.
/// Maintenance records are real and saved to the database.
/// TEMPORARY: the gear list is sample data until Alison maps Gear; then it comes from the database.
/// </summary>
[Authorize(Roles = "CounterStaff,Manager")]
public class MaintenanceController : Controller
{
    /// <summary>UC5 business logic.</summary>
    private readonly IMaintenanceService _maintenanceService;

    /// <summary>Works out each item's alert level.</summary>
    private readonly MaintenanceMonitor _monitor;

    /// <summary>Creates the controller.</summary>
    /// <param name="maintenanceService">UC5 business logic.</param>
    /// <param name="monitor">The maintenance alert rule.</param>
    public MaintenanceController(IMaintenanceService maintenanceService, MaintenanceMonitor monitor)
    {
        _maintenanceService = maintenanceService;
        _monitor = monitor;
    }

    /// <summary>
    /// Shows the Maintenance Dashboard, most urgent items first.
    /// </summary>
    /// <param name="level">Show only this alert level, or null for all gear.</param>
    /// <returns>The dashboard page.</returns>
    [HttpGet]
    public IActionResult Index(MaintenanceAlertLevel? level)
    {
        List<MaintenanceItemViewModel> all = GetSampleGear()
            .Select(AddAlerts)
            .OrderByDescending(i => i.AlertLevel)
            .ThenByDescending(i => i.UsesPastThreshold)
            .ThenBy(i => i.UsesUntilDue)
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
        MaintenanceItemViewModel? gear = FindSampleGear(id);

        if (gear == null)
        {
            TempData["Error"] = $"Gear item #{id} was not found.";
            return RedirectToAction(nameof(Index));
        }

        var model = new LogMaintenanceViewModel { GearId = gear.GearId };
        await FillDisplayFieldsAsync(model, gear);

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
        MaintenanceItemViewModel? gear = FindSampleGear(model.GearId);

        if (gear == null)
        {
            TempData["Error"] = $"Gear item #{model.GearId} was not found.";
            return RedirectToAction(nameof(Index));
        }

        if (ModelState.IsValid)
        {
            ServiceResult<int> result = await _maintenanceService.LogAsync(
                model.GearId, model.ServicedOn, model.WorkDone, model.Cost!.Value, DateTime.Today);

            if (result.Success)
            {
                TempData["Message"] = $"Logged ${model.Cost:0.00} of maintenance on {gear.GearName} ({gear.GearSerial}).";
                return RedirectToAction(nameof(Index));
            }

            // The service caught a business rule the form could not, such as a future date.
            ModelState.AddModelError(string.Empty, result.Error ?? "The maintenance could not be saved.");
        }

        await FillDisplayFieldsAsync(model, gear);
        return View(model);
    }

    /// <summary>
    /// Fills the form's display-only fields and history, which are not posted back with the form.
    /// </summary>
    /// <param name="model">The form to fill.</param>
    /// <param name="gear">The gear item being serviced.</param>
    private async Task FillDisplayFieldsAsync(LogMaintenanceViewModel model, MaintenanceItemViewModel gear)
    {
        MaintenanceHistoryDto history = await _maintenanceService.GetHistoryAsync(gear.GearId);

        model.GearName = $"{gear.GearName} ({gear.GearSerial})";
        model.UseCount = gear.UseCount;
        model.Threshold = gear.Threshold;
        model.History = history.Records;
        model.TotalCost = history.TotalCost;
    }

    /// <summary>
    /// Works out an item's alert level and counts using the real MaintenanceMonitor rule.
    /// </summary>
    /// <param name="item">An item with its use count and threshold filled in.</param>
    /// <returns>The same item with its alert fields filled in.</returns>
    private MaintenanceItemViewModel AddAlerts(MaintenanceItemViewModel item)
    {
        item.AlertLevel = _monitor.Check(item.UseCount, item.Threshold);
        item.UsesUntilDue = _monitor.UsesUntilDue(item.UseCount, item.Threshold);
        item.UsesPastThreshold = _monitor.UsesPastThreshold(item.UseCount, item.Threshold);
        return item;
    }

    /// <summary>
    /// Finds one sample gear item by id.
    /// </summary>
    /// <param name="id">The gear item id.</param>
    /// <returns>The item, or null when it does not exist.</returns>
    private MaintenanceItemViewModel? FindSampleGear(int id)
    {
        MaintenanceItemViewModel? item = GetSampleGear().FirstOrDefault(g => g.GearId == id);
        return item == null ? null : AddAlerts(item);
    }

    /// <summary>
    /// TEMPORARY sample gear. Thresholds match Alison's policies: tents 15, kayaks 10, bikes 8.
    /// Replaced by a gear query once Gear is mapped in TrailKitDbContext.
    /// </summary>
    /// <returns>Five items covering every alert level.</returns>
    private static List<MaintenanceItemViewModel> GetSampleGear()
    {
        return new List<MaintenanceItemViewModel>
        {
            new MaintenanceItemViewModel { GearId = 1, GearName = "2-Person Dome Tent", GearSerial = "T-204", GearType = "Tent", UseCount = 6, Threshold = 15 },
            new MaintenanceItemViewModel { GearId = 2, GearName = "4-Person Cabin Tent", GearSerial = "T-118", GearType = "Tent", UseCount = 13, Threshold = 15 },
            new MaintenanceItemViewModel { GearId = 3, GearName = "Sit-On-Top Kayak", GearSerial = "K-102", GearType = "Kayak", UseCount = 8, Threshold = 10 },
            new MaintenanceItemViewModel { GearId = 4, GearName = "Touring Kayak", GearSerial = "K-205", GearType = "Kayak", UseCount = 10, Threshold = 10 },
            new MaintenanceItemViewModel { GearId = 5, GearName = "Trail Mountain Bike", GearSerial = "B-317", GearType = "Bike", UseCount = 9, Threshold = 8 }
        };
    }
}