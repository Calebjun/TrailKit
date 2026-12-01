// Author: Caleb
// Purpose: Business logic for UC5 Track Maintenance: the dashboard, logging service work and reading an item's history.

using TrailKit.Application.Dtos;
using TrailKit.Application.Interfaces;
using TrailKit.Application.Rules;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;

namespace TrailKit.Application.Services;

/// <summary>
/// Contract for UC5. The Maintenance pages call this; they never touch a repository directly.
/// </summary>
public interface IMaintenanceService
{
    /// <summary>Lists every gear item that is not retired, most urgent first.</summary>
    /// <returns>Each item's maintenance status.</returns>
    Task<IReadOnlyList<MaintenanceStatusDto>> GetDashboardAsync();

    /// <summary>Gets one gear item's maintenance status.</summary>
    /// <param name="gearId">The gear item.</param>
    /// <returns>The status, or a failure when the item does not exist.</returns>
    Task<ServiceResult<MaintenanceStatusDto>> GetStatusAsync(int gearId);

    /// <summary>
    /// Records maintenance work on a gear item, resets its use count, and puts it back on the shelf
    /// when it was waiting for repair.
    /// </summary>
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

    /// <summary>
    /// Marks gear that came back dirty as cleaned. It goes back on the shelf,
    /// or to repair when it has also reached its maintenance threshold.
    /// </summary>
    /// <param name="gearId">The gear item that was cleaned.</param>
    /// <returns>The gear's new status, or a failure explaining why it could not be marked cleaned.</returns>
    Task<ServiceResult<GearStatus>> MarkCleanedAsync(int gearId);
}

/// <summary>
/// Business logic for UC5. Depends only on interfaces and the MaintenanceMonitor rule, all injected by constructor.
/// </summary>
public class MaintenanceService : IMaintenanceService
{
    /// <summary>The highest cost one job can record. Anything above is almost certainly a typo.</summary>
    private const decimal _maxCost = 10000m;

    /// <summary>Data access for maintenance records (Caleb).</summary>
    private readonly IMaintenanceRepository _maintenanceRepository;

    /// <summary>Data access for gear (Alison).</summary>
    private readonly IGearRepository _gearRepository;

    /// <summary>Maintenance alert rules.</summary>
    private readonly MaintenanceMonitor _monitor;

    /// <summary>Creates the service.</summary>
    /// <param name="maintenanceRepository">Maintenance record data access.</param>
    /// <param name="gearRepository">Gear data access.</param>
    /// <param name="monitor">Maintenance alert rules.</param>
    public MaintenanceService(IMaintenanceRepository maintenanceRepository, IGearRepository gearRepository,
        MaintenanceMonitor monitor)
    {
        _maintenanceRepository = maintenanceRepository;
        _gearRepository = gearRepository;
        _monitor = monitor;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MaintenanceStatusDto>> GetDashboardAsync()
    {
        IReadOnlyList<Gear> gear = await _gearRepository.GetAllGearAsync();

        return gear
            .Where(g => g.Status != GearStatus.Retired)
            .Select(ToStatus)
            .OrderByDescending(s => s.AlertLevel)
            .ThenByDescending(s => s.UsesPastThreshold)
            .ThenBy(s => s.UsesUntilDue)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<ServiceResult<MaintenanceStatusDto>> GetStatusAsync(int gearId)
    {
        Gear? gear = await _gearRepository.GetGearByIdAsync(gearId);

        return gear == null
            ? ServiceResult<MaintenanceStatusDto>.Fail($"Gear item #{gearId} was not found.", "GearMissing")
            : ServiceResult<MaintenanceStatusDto>.Ok(ToStatus(gear));
    }

    /// <inheritdoc />
    public async Task<ServiceResult<int>> LogAsync(int gearId, DateTime servicedOn, string workDone, decimal cost, DateTime today)
    {
        // Check the business rules first and return a friendly message,
        // instead of letting MaintenanceRecord's constructor throw.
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

        Gear? gear = await _gearRepository.GetGearByIdAsync(gearId);
        if (gear == null)
        {
            return ServiceResult<int>.Fail("Choose a gear item.", "GearMissing");
        }

        if (gear.Status == GearStatus.Unavailable)
        {
            return ServiceResult<int>.Fail($"{gear.Name} ({gear.SerialNumber}) is out on a rental. Log the work after it comes back.", "GearOut");
        }

        if (gear.Status == GearStatus.Retired)
        {
            return ServiceResult<int>.Fail($"{gear.Name} ({gear.SerialNumber}) is retired.", "GearRetired");
        }

        var record = new MaintenanceRecord(gear.Id, servicedOn, workDone, cost);
        _maintenanceRepository.Add(record);

        // Serviced gear starts a fresh count. Gear waiting for repair goes back on the shelf;
        // gear waiting for cleaning still needs cleaning, so its status stays.
        gear.ResetUseCount();
        if (gear.Status == GearStatus.UnderRepair)
        {
            gear.UpdateStatus(GearStatus.Available);
        }

        // The record and the gear are tracked by the same context, so this one save writes both.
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

    /// <inheritdoc />
    public async Task<ServiceResult<GearStatus>> MarkCleanedAsync(int gearId)
    {
        Gear? gear = await _gearRepository.GetGearByIdAsync(gearId);
        if (gear == null)
        {
            return ServiceResult<GearStatus>.Fail($"Gear item #{gearId} was not found.", "GearMissing");
        }

        if (gear.Status != GearStatus.NeedsCleaning)
        {
            return ServiceResult<GearStatus>.Fail($"{gear.Name} ({gear.SerialNumber}) is not waiting for cleaning. Its status is {gear.Status}.", "NotDirty");
        }

        // Clean gear that is also due for maintenance goes to repair, not back to customers.
        GearStatus next = _monitor.IsDue(gear.UseCount, gear.GetGearPolicy().MaintenanceThreshold)
            ? GearStatus.UnderRepair
            : GearStatus.Available;

        gear.UpdateStatus(next);
        await _gearRepository.SaveChangesAsync();

        return ServiceResult<GearStatus>.Ok(next);
    }

    /// <summary>
    /// Works out one gear item's alert level and counts with MaintenanceMonitor.
    /// </summary>
    /// <param name="gear">The gear item.</param>
    /// <returns>The item's maintenance status.</returns>
    private MaintenanceStatusDto ToStatus(Gear gear)
    {
        int threshold = gear.GetGearPolicy().MaintenanceThreshold;

        return new MaintenanceStatusDto
        {
            GearId = gear.Id,
            GearName = gear.Name,
            GearSerial = gear.SerialNumber,
            GearType = gear.GetType().Name,
            Status = gear.Status,
            UseCount = gear.UseCount,
            Threshold = threshold,
            AlertLevel = _monitor.Check(gear.UseCount, threshold),
            UsesUntilDue = _monitor.UsesUntilDue(gear.UseCount, threshold),
            UsesPastThreshold = _monitor.UsesPastThreshold(gear.UseCount, threshold)
        };
    }
}