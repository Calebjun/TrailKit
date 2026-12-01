// Author: Caleb
// Purpose: One rental that is out, as the Return form shows it.

namespace TrailKit.Application.Dtos;

/// <summary>
/// A rental that has not come back yet, joined with its customer, gear and deposit.
/// </summary>
public class ActiveRentalDto
{
    /// <summary>The rental number.</summary>
    public int RentalId { get; set; }

    /// <summary>The customer's full name.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>The gear item's name.</summary>
    public string GearName { get; set; } = string.Empty;

    /// <summary>The gear item's serial number.</summary>
    public string GearSerial { get; set; } = string.Empty;

    /// <summary>When the item was picked up.</summary>
    public DateTime PickedUpOn { get; set; }

    /// <summary>The date the item is due back.</summary>
    public DateTime DueDate { get; set; }

    /// <summary>The deposit held on this rental.</summary>
    public decimal DepositAmount { get; set; }
}