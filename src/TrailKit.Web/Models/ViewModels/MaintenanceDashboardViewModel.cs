// Author: Caleb
// Purpose: Everything the Maintenance Dashboard shows.

using TrailKit.Domain.Enums;

namespace TrailKit.Web.Models.ViewModels;

/// <summary>
/// The Maintenance Dashboard: alert counts, a filter, and the gear list sorted most urgent first.
/// </summary>
public class MaintenanceDashboardViewModel
{
    /// <summary>The alert level being shown, or null to show all gear.</summary>
    public MaintenanceAlertLevel? Filter { get; set; }

    /// <summary>The gear matching the filter, most urgent first.</summary>
    public List<MaintenanceItemViewModel> Items { get; set; } = new();

    /// <summary>How many items are due now, across all gear.</summary>
    public int DueCount { get; set; }

    /// <summary>How many items are approaching their threshold, across all gear.</summary>
    public int ApproachingCount { get; set; }

    /// <summary>How many gear items there are in total.</summary>
    public int TotalCount { get; set; }

    /// <summary>A confirmation shown after maintenance is logged.</summary>
    public string? StatusMessage { get; set; }
}