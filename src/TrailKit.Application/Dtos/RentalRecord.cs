namespace TrailKit.Application.Dtos;

/// <summary>
/// Author: Utsah Tamang
/// Description: One rental as needed by the My Account page. A flat read-only record so the Application
/// layer does not depend on the Rental and Gear entities.
/// </summary>
public class RentalRecord
{
    /// <summary>Name of the rented gear item.</summary>
    public string GearName { get; set; } = string.Empty;

    /// <summary>When the item was picked up.</summary>
    public DateTime PickedUpOn { get; set; }

    /// <summary>The date the item is due back.</summary>
    public DateTime DueDate { get; set; }

    /// <summary>When the item came back; null while the rental is active.</summary>
    public DateTime? ReturnedOn { get; set; }

    /// <summary>Deposit amount taken at pickup.</summary>
    public decimal DepositAmount { get; set; }

    /// <summary>Held, Released or Applied.</summary>
    public string DepositState { get; set; } = string.Empty;
}