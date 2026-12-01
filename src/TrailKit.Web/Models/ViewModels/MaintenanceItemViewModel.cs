// Author: Caleb
// Purpose: One gear item's maintenance status, as shown in a row on the Maintenance Dashboard.

using System.ComponentModel.DataAnnotations;
using TrailKit.Domain.Enums;

namespace TrailKit.Web.Models.ViewModels;

/// <summary>
/// How close one gear item is to needing service.
/// </summary>
public class MaintenanceItemViewModel
{
    /// <summary>The gear item's id, used in the Log service link.</summary>
    public int GearId { get; set; }

    /// <summary>The gear item's name.</summary>
    [Display(Name = "Gear")]
    public string GearName { get; set; } = string.Empty;

    /// <summary>The serial number on the item.</summary>
    [Display(Name = "Serial")]
    public string GearSerial { get; set; } = string.Empty;

    /// <summary>The gear type: Tent, Kayak or Bike.</summary>
    [Display(Name = "Type")]
    public string GearType { get; set; } = string.Empty;

    /// <summary>Rentals since the item was last serviced.</summary>
    [Display(Name = "Uses")]
    public int UseCount { get; set; }

    /// <summary>Rentals allowed between services for this gear type.</summary>
    public int Threshold { get; set; }

    /// <summary>The alert level from MaintenanceMonitor.</summary>
    [Display(Name = "Status")]
    public MaintenanceAlertLevel AlertLevel { get; set; }

    /// <summary>Rentals left before service is due.</summary>
    public int UsesUntilDue { get; set; }

    /// <summary>Rentals past the threshold. Used to put the most overused items first.</summary>
    public int UsesPastThreshold { get; set; }

    /// <summary>The gear's current status, such as Available or NeedsCleaning.</summary>
    public GearStatus Status { get; set; }

    /// <summary>How much of the threshold is used, from 0 to 100, for the progress bar.</summary>
    public int PercentUsed => Threshold <= 0 ? 0 : Math.Min(100, UseCount * 100 / Threshold);
}