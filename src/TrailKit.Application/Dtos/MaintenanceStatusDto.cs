// Author: Caleb
// Purpose: One gear item's maintenance status, as the Maintenance Dashboard shows it.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos;

/// <summary>
/// How close one gear item is to needing service, worked out by MaintenanceMonitor.
/// </summary>
public class MaintenanceStatusDto
{
    /// <summary>The gear item's id.</summary>
    public int GearId { get; set; }

    /// <summary>The gear item's name.</summary>
    public string GearName { get; set; } = string.Empty;

    /// <summary>The serial number on the item.</summary>
    public string GearSerial { get; set; } = string.Empty;

    /// <summary>The gear type: Tent, Kayak or Bike.</summary>
    public string GearType { get; set; } = string.Empty;

    /// <summary>The gear's current status, such as Available or UnderRepair.</summary>
    public GearStatus Status { get; set; }

    /// <summary>Rentals since the item was last serviced.</summary>
    public int UseCount { get; set; }

    /// <summary>Rentals allowed between services for this gear type.</summary>
    public int Threshold { get; set; }

    /// <summary>The alert level.</summary>
    public MaintenanceAlertLevel AlertLevel { get; set; }

    /// <summary>Rentals left before service is due.</summary>
    public int UsesUntilDue { get; set; }

    /// <summary>Rentals past the threshold.</summary>
    public int UsesPastThreshold { get; set; }
}