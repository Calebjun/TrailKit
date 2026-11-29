// Author: Alison
// Purpose: Charges and maintenance rules for Bikes.

namespace TrailKit.Domain.Policies.GearPolicies;

/// <summary>
/// Charges and maintenance rules for Bikes.
/// </summary>
public class BikePolicy : IGearPolicy
{
    /// <summary>The target profit margin % (as a decimal) for Bikes.</summary>
    private const decimal _targetProfitMargin = 0.65m;
    
    /// <summary>The standard deposit amount ($) for Bikes.</summary>
    private const decimal _depositAmount = 50.00m;

    /// <summary>The number of times a Bike can be used until it requires maintenance.</summary>
    private const int _maintenanceThreshold = 8;
    
    /// <summary>The estimated annual maintenance costs in Canadian dollars for Bikes.</summary>
    private const decimal _estimatedAnnualMaintenanceCosts = 200.00m;
    
    /// <inheritdoc />
    public decimal TargetProfitMargin => _targetProfitMargin;
    
    /// <inheritdoc />
    public decimal DepositAmount => _depositAmount;
    
    /// <inheritdoc />
    public int MaintenanceThreshold => _maintenanceThreshold;
    
    /// <inheritdoc />
    public decimal EstimatedAnnualMaintenanceCosts => _estimatedAnnualMaintenanceCosts;
}