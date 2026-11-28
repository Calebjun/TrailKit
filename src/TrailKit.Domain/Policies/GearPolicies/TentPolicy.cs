// Author: Alison
// Purpose: Charges and maintenance rules for Tents.

namespace TrailKit.Domain.Policies.GearPolicies;

/// <summary>
/// Charges and maintenance rules for Kayaks.
/// </summary>
public class TentPolicy : IGearPolicy
{
    /// <summary>The target profit margin % (as a decimal) for Tents.</summary>
    private const decimal _targetProfitMarginPercentage = 0.50m;
    
    /// <summary>The standard deposit amount ($) for Tents.</summary>
    private const decimal _depositAmount = 30.00m;

    /// <summary>The number of times a Tent can be used until it requires maintenance.</summary>
    private const int _maintenanceThreshold = 15;
    
    /// <inheritdoc />
    public decimal TargetProfitMarginPercentage => _targetProfitMarginPercentage;
    
    /// <inheritdoc />
    public decimal DepositAmount => _depositAmount;
    
    /// <inheritdoc />
    public int MaintenanceThreshold => _maintenanceThreshold;
}