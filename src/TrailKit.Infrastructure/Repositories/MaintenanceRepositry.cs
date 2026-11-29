// Author: Caleb
// Purpose: Database access for maintenance records (UC5).

using Microsoft.EntityFrameworkCore;
using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Data;

namespace TrailKit.Infrastructure.Repositories;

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

/// <summary>
/// EF Core repository for maintenance records.
/// </summary>
public class MaintenanceRepository : IMaintenanceRepository
{
    /// <summary>The shared EF Core context.</summary>
    private readonly TrailKitDbContext _context;

    /// <summary>Creates the repository.</summary>
    /// <param name="context">The shared EF Core context, supplied by dependency injection.</param>
    public MaintenanceRepository(TrailKitDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public void Add(MaintenanceRecord record)
    {
        _context.MaintenanceRecords.Add(record);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MaintenanceRecord>> GetForGearAsync(int gearId)
    {
        return await _context.MaintenanceRecords
            .Where(m => m.GearId == gearId)
            .OrderByDescending(m => m.ServicedOn)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<decimal> GetTotalCostForGearAsync(int gearId)
    {
        // Load the costs and add them up in C#. One item has few records,
        // and this avoids SQLite's limits on summing money columns.
        List<decimal> costs = await _context.MaintenanceRecords
            .Where(m => m.GearId == gearId)
            .Select(m => m.Cost)
            .ToListAsync();

        return costs.Sum();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MaintenanceRecord>> GetBetweenAsync(DateTime from, DateTime to)
    {
        DateTime start = from.Date;
        DateTime end = to.Date;

        return await _context.MaintenanceRecords
            .Where(m => m.ServicedOn >= start && m.ServicedOn <= end)
            .OrderBy(m => m.ServicedOn)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}