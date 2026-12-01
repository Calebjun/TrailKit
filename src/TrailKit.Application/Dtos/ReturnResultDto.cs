// Author: Caleb
// Purpose: The money breakdown of a completed return, shown to staff as a receipt.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos;

/// <summary>
/// What a return cost the customer and where the money came from.
/// </summary>
public class ReturnResultDto
{
    /// <summary>Chargeable late days, after grace days.</summary>
    public int LateDays { get; set; }

    /// <summary>The late fee.</summary>
    public decimal LateFee { get; set; }

    /// <summary>The cleaning fee, or zero when the item came back clean.</summary>
    public decimal CleaningFee { get; set; }

    /// <summary>The damage charge, or zero when the item was not damaged.</summary>
    public decimal DamageCharge { get; set; }

    /// <summary>Late fee plus cleaning fee plus damage charge.</summary>
    public decimal TotalCharges { get; set; }

    /// <summary>The part of the charges paid from the deposit.</summary>
    public decimal PaidFromDeposit { get; set; }

    /// <summary>The deposit money going back to the customer.</summary>
    public decimal Refund { get; set; }

    /// <summary>Charges the deposit could not cover, posted to the customer's account.</summary>
    public decimal ChargedToAccount { get; set; }

    /// <summary>The gear's status after the return.</summary>
    public GearStatus GearStatus { get; set; }
}