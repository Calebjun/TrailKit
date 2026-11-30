// Author: Caleb
// Purpose: One maintenance job, shaped for display in an item's service history.

namespace TrailKit.Application.Dtos;

/// <summary>
/// A read-only copy of one maintenance record for the web layer.
/// </summary>
public class MaintenanceRecordDto
{
    /// <summary>The date the work was done.</summary>
    public DateTime ServicedOn { get; set; }

    /// <summary>A short description of the work.</summary>
    public string WorkDone { get; set; } = string.Empty;

    /// <summary>What the work cost.</summary>
    public decimal Cost { get; set; }
}