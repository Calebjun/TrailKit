// Author: Alison
// Purpose: Calculates the daily rental rate for a gear item based on its type and associated policy.

using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Policies.GearPolicies;

namespace TrailKit.Domain.Services;

/// <summary>
/// Calculates the daily rental rate for a gear item based on its type and associated policy.
/// </summary>
public sealed class GearRateCalculator
{   
    /// <summary>
    /// Calculates the daily rental rate for a given gear item based on its purchase price, lifespan, and associated gear policy.
    /// </summary>
    /// <param name="gear">The gear item for which to calculate the daily rental rate.</param>
    /// <returns>The calculated daily rental rate.</returns>
    public decimal CalculateDailyRate(Gear gear)
    {
        IGearPolicy policy = gear.GetGearPolicy();
        
        // Annual depreciation is calculated as the purchase price divided by the lifespan of the gear.
        decimal annualDepreciation = gear.PurchasePrice / gear.Lifespan;
        
        // The daily rate is calculated as the sum of annual depreciation and estimated annual maintenance costs,
        decimal annualCost = annualDepreciation + policy.EstimatedAnnualMaintenanceCosts;
        
        // The daily rate is then calculated by dividing the annual cost by 365 and applying the target profit margin.
        decimal baseRate = annualCost / 365; // Assuming the gear can be rented out every day of the year
        decimal dailyRate = baseRate * (1 + policy.TargetProfitMargin) + 15 ; // We add a flat $15 to the daily rate to cover additional costs and ensure profitability
        
        return Math.Round(dailyRate, 2); // Round to 2 decimal places for currency representation
    }
}