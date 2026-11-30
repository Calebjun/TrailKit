// Author: Caleb
// Purpose: Contract for maintenance record data access (UC5). Implemented in TrailKit.Infrastructure.

using TrailKit.Domain.Entities;

namespace TrailKit.Application.Interfaces;

/// <summary>
/// Contract for the maintenance record queries UC5 and the business insights report need.
/// </summary>
public interface IMaintenanceRepository
{
    /// <summary>
    /// Adds a maintenance record. Nothing is written until SaveChangesAsync runs,
    /// so the record and the gear's reset use count save together.
    /// </summary>
    /// <param name="record">The new record.</param>
    void Add(MaintenanceRecord record);

    /// <summary>Lists the maintenance history of one gear item, newest first.</summary>
    /// <param name="gearId">The gear item id.</param>
    /// <returns>The item's maintenance records.</returns>
    Task<IReadOnlyList<MaintenanceRecord>> GetForGearAsync(int gearId);

    /// <summary>Adds up everything spent maintaining one gear item.</summary>
    /// <param name="gearId">The gear item id.</param>
    /// <returns>The total cost in dollars.</returns>
    Task<decimal> GetTotalCostForGearAsync(int gearId);

    /// <summary>Lists the maintenance done in a date range, oldest first. Used by business insights.</summary>
    /// <param name="from">The first day of the range.</param>
    /// <param name="to">The last day of the range, included.</param>
    /// <returns>The records in the range.</returns>
    Task<IReadOnlyList<MaintenanceRecord>> GetBetweenAsync(DateTime from, DateTime to);

    /// <summary>Saves added records and any other pending changes.</summary>
    Task SaveChangesAsync();
}