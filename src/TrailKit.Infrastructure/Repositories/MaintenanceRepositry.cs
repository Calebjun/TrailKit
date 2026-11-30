// Author: Caleb
// Purpose: Database access for maintenance records (UC5).

using Microsoft.EntityFrameworkCore;
using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Data;
using TrailKit.Application.Interfaces;

namespace TrailKit.Infrastructure.Repositories;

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