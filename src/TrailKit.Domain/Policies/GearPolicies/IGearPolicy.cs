// Author: Alison
// Purpose: The rules for setting the daily rate to rent a gear item that differs per gear type.

namespace TrailKit.Domain.Policies.GearPolicies;

/// <summary>
/// The charge and maintenance rules for one type of gear.
/// </summary>
public interface IGearPolicy
{
    /// <summary>The target profit margin % (as a decimal) for the type of gear.</summary>
    decimal TargetProfitMargin { get; }
    
    /// <summary>The deposit amount in Canadian dollars for the type of gear.</summary>
    decimal DepositAmount  { get; }
    
    /// <summary>The number of times a gear item can be used until it requires maintenance.</summary>
    int MaintenanceThreshold { get; }
    
    /// <summary>The estimated annual maintenance costs in Canadian dollars for the type of gear.</summary>
    decimal EstimatedAnnualMaintenanceCosts { get; }
}