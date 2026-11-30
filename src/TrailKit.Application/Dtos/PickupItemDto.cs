// Author: Caleb
// Purpose: One reservation ready to hand out, as the Pickup Desk shows it.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos;

/// <summary>
/// A pending reservation joined with its customer and gear, ready for the Pickup Desk.
/// </summary>
public class PickupItemDto
{
    /// <summary>The reservation being picked up.</summary>
    public int ReservationId { get; set; }

    /// <summary>The customer's full name.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>The gear item's name.</summary>
    public string GearName { get; set; } = string.Empty;

    /// <summary>The serial number staff match against the item on the shelf.</summary>
    public string GearSerial { get; set; } = string.Empty;

    /// <summary>The reserved pickup date.</summary>
    public DateTime PickupDate { get; set; }

    /// <summary>The reserved return date, which becomes the rental's due date.</summary>
    public DateTime ReturnDate { get; set; }

    /// <summary>The deposit to collect at pickup.</summary>
    public decimal DepositAmount { get; set; }

    /// <summary>The item's maintenance alert.</summary>
    public MaintenanceAlertLevel MaintenanceAlert { get; set; }

    /// <summary>Rentals left before the item needs maintenance.</summary>
    public int UsesUntilDue { get; set; }
}