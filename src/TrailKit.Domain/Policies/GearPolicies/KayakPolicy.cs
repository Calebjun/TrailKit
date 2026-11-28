// Author: Alison
// Purpose: Charges and maintenance rules for Kayaks.

namespace TrailKit.Domain.Policies.GearPolicies;

/// <summary>
/// Charges and maintenance rules for Kayaks.
/// </summary>
public class KayakPolicy : IGearPolicy
{
    /// <summary>The target profit margin % (as a decimal) for Kayaks.</summary>
    private const decimal _targetProfitMarginPercentage = 0.75m;
    
    /// <summary>The standard deposit amount ($) for Kayaks.</summary>
    private const decimal _depositAmount = 70.00m;

    /// <summary>The number of times a Kayak can be used until it requires maintenance.</summary>
    private const int _maintenanceThreshold = 10;
    
    /// <inheritdoc />
    public decimal TargetProfitMarginPercentage => _targetProfitMarginPercentage;
    
    /// <inheritdoc />
    public decimal DepositAmount => _depositAmount;
    
    /// <inheritdoc />
    public int MaintenanceThreshold => _maintenanceThreshold;
}