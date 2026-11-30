// Author: Caleb
// Purpose: An in-memory stand-in for MaintenanceRepository, so MaintenanceService can be tested without a database.

using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Repositories;

namespace TrailKit.Tests.Fakes;

/// <summary>
/// Keeps maintenance records in a list and counts saves, so tests can check what the service did.
/// </summary>
public class FakeMaintenanceRepository : IMaintenanceRepository
{
    /// <summary>Every record added, in the order it was added.</summary>
    public List<MaintenanceRecord> Records { get; } = new();

    /// <summary>How many times SaveChangesAsync was called.</summary>
    public int SaveCount { get; private set; }

    /// <inheritdoc />
    public void Add(MaintenanceRecord record)
    {
        Records.Add(record);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<MaintenanceRecord>> GetForGearAsync(int gearId)
    {
        IReadOnlyList<MaintenanceRecord> result = Records
            .Where(r => r.GearId == gearId)
            .OrderByDescending(r => r.ServicedOn)
            .ToList();

        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<decimal> GetTotalCostForGearAsync(int gearId)
    {
        return Task.FromResult(Records.Where(r => r.GearId == gearId).Sum(r => r.Cost));
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<MaintenanceRecord>> GetBetweenAsync(DateTime from, DateTime to)
    {
        IReadOnlyList<MaintenanceRecord> result = Records
            .Where(r => r.ServicedOn >= from.Date && r.ServicedOn <= to.Date)
            .OrderBy(r => r.ServicedOn)
            .ToList();

        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task SaveChangesAsync()
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}