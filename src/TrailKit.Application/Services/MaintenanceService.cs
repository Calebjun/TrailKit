// Author: Caleb
// Purpose: Business logic for UC5 Track Maintenance: logging service work and reading an item's history.

using TrailKit.Application.Dtos;
using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Repositories;

namespace TrailKit.Application.Services;

/// <summary>
/// Contract for UC5. The Maintenance pages call this; they never touch the repository directly.
/// </summary>
public interface IMaintenanceService
{
    /// <summary>Records maintenance work on a gear item.</summary>
    /// <param name="gearId">The gear item that was serviced.</param>
    /// <param name="servicedOn">The date the work was done.</param>
    /// <param name="workDone">A short description of the work.</param>
    /// <param name="cost">What the work cost.</param>
    /// <param name="today">Today's date. Passed in so tests can control it.</param>
    /// <returns>The new record's id, or a failure explaining what was wrong.</returns>
    Task<ServiceResult<int>> LogAsync(int gearId, DateTime servicedOn, string workDone, decimal cost, DateTime today);

    /// <summary>Gets a gear item's service history and total maintenance cost.</summary>
    /// <param name="gearId">The gear item.</param>
    /// <returns>The history, newest first. Empty when the item has never been serviced.</returns>
    Task<MaintenanceHistoryDto> GetHistoryAsync(int gearId);
}

/// <summary>
/// Business logic for UC5. Depends only on the repository interface, injected by constructor.
/// </summary>
public class MaintenanceService : IMaintenanceService
{
    /// <summary>The highest cost one job can record. Anything above is almost certainly a typo.</summary>
    private const decimal _maxCost = 10000m;

    /// <summary>Data access for maintenance records.</summary>
    private readonly IMaintenanceRepository _maintenanceRepository;

    /// <summary>Creates the service.</summary>
    /// <param name="maintenanceRepository">Maintenance record data access.</param>
    public MaintenanceService(IMaintenanceRepository maintenanceRepository)
    {
        _maintenanceRepository = maintenanceRepository;
    }

    /// <inheritdoc />
    public async Task<ServiceResult<int>> LogAsync(int gearId, DateTime servicedOn, string workDone, decimal cost, DateTime today)
    {
        // Check the business rules first and return a friendly message,
        // instead of letting MaintenanceRecord's constructor throw.
        if (gearId <= 0)
        {
            return ServiceResult<int>.Fail("Choose a gear item.", "GearMissing");
        }

        if (string.IsNullOrWhiteSpace(workDone))
        {
            return ServiceResult<int>.Fail("Describe the work that was done.", "WorkMissing");
        }

        if (servicedOn.Date > today.Date)
        {
            return ServiceResult<int>.Fail("The service date cannot be in the future.", "FutureDate");
        }

        if (cost < 0 || cost > _maxCost)
        {
            return ServiceResult<int>.Fail($"Enter a cost between $0 and ${_maxCost:#,0}.", "CostOutOfRange");
        }

        var record = new MaintenanceRecord(gearId, servicedOn, workDone, cost);
        _maintenanceRepository.Add(record);

        // Later, once Gear is mapped: load the gear here, call ResetUseCount() and set it Available,
        // so the record and the gear change save together in the one SaveChangesAsync below.
        await _maintenanceRepository.SaveChangesAsync();

        return ServiceResult<int>.Ok(record.Id);
    }

    /// <inheritdoc />
    public async Task<MaintenanceHistoryDto> GetHistoryAsync(int gearId)
    {
        IReadOnlyList<MaintenanceRecord> records = await _maintenanceRepository.GetForGearAsync(gearId);

        return new MaintenanceHistoryDto
        {
            GearId = gearId,
            Records = records
                .Select(r => new MaintenanceRecordDto { ServicedOn = r.ServicedOn, WorkDone = r.WorkDone, Cost = r.Cost })
                .ToList(),
            TotalCost = records.Sum(r => r.Cost)
        };
    }
}