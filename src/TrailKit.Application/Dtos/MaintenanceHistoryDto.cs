// Author: Caleb
// Purpose: A gear item's full service history and what it has cost so far.

namespace TrailKit.Application.Dtos;

/// <summary>
/// Every maintenance job done on one gear item, newest first, with the running total.
/// </summary>
public class MaintenanceHistoryDto
{
    /// <summary>The gear item this history belongs to.</summary>
    public int GearId { get; set; }

    /// <summary>The maintenance jobs, newest first.</summary>
    public List<MaintenanceRecordDto> Records { get; set; } = new();

    /// <summary>The total spent maintaining this item.</summary>
    public decimal TotalCost { get; set; }
}