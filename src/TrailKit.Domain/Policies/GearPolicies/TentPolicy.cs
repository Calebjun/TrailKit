// Author: Alison
// Purpose: Charges and maintenance rules for Tents.

namespace TrailKit.Domain.Policies.GearPolicies;

/// <summary>
/// Charges and maintenance rules for Tents.
/// </summary>
public class TentPolicy : IGearPolicy
{
    /// <summary>The target profit margin % (as a decimal) for Tents.</summary>
    private const decimal _targetProfitMargin = 1.50m;
    
    /// <summary>The standard deposit amount ($) for Tents.</summary>
    private const decimal _depositAmount = 30.00m;

    /// <summary>The number of times a Tent can be used until it requires maintenance.</summary>
    private const int _maintenanceThreshold = 15;
    
    /// <summary>The estimated annual maintenance costs in Canadian dollars for Tents.</summary>
    private const decimal _estimatedAnnualMaintenanceCosts = 100.00m;
    
    /// <inheritdoc />
    public decimal TargetProfitMargin => _targetProfitMargin;
    
    /// <inheritdoc />
    public decimal DepositAmount => _depositAmount;
    
    /// <inheritdoc />
    public int MaintenanceThreshold => _maintenanceThreshold;
    
    /// <inheritdoc />
    public decimal EstimatedAnnualMaintenanceCosts => _estimatedAnnualMaintenanceCosts;
}