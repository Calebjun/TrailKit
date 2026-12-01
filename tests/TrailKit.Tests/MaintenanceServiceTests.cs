// Author: Caleb
// Purpose: Unit tests for MaintenanceService, using fake repositories instead of a database.

using TrailKit.Application.Dtos;
using TrailKit.Application.Rules;
using TrailKit.Application.Services;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;
using TrailKit.Tests.Fakes;

namespace TrailKit.Tests;

/// <summary>
/// Checks that maintenance is logged only when valid, that logging resets the gear,
/// that history comes back newest first with a total, and that the dashboard puts urgent gear first.
/// </summary>
[TestFixture]
public class MaintenanceServiceTests
{
    /// <summary>The in-memory maintenance repository the service writes to.</summary>
    private FakeMaintenanceRepository _repository = null!;

    /// <summary>The in-memory gear repository.</summary>
    private FakeGearRepository _gear = null!;

    /// <summary>The service under test.</summary>
    private MaintenanceService _service = null!;

    /// <summary>Gear #3, a tent: maintenance every 15 uses.</summary>
    private Tent _tent = null!;

    /// <summary>A fixed "today" so the tests give the same result on any date.</summary>
    private readonly DateTime _today = new DateTime(2027, 3, 15);

    /// <summary>
    /// Creates fresh fakes, one tent (#3) and the service before each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        _repository = new FakeMaintenanceRepository();
        _gear = new FakeGearRepository();

        _tent = EntityIds.WithId(new Tent("T-204", "2-Person Dome Tent", null, 300m, 5, "Backpacking", 2, 4.5m), 3);
        _gear.Items.Add(_tent);

        _service = new MaintenanceService(_repository, _gear, new MaintenanceMonitor());
    }

    /// <summary>Adds a use to the tent the given number of times.</summary>
    /// <param name="uses">How many uses to add.</param>
    private void UseTent(int uses)
    {
        for (int i = 0; i < uses; i++) _tent.IncrementUseCount();
    }

    /// <summary>Valid work is added and saved once.</summary>
    [Test]
    public async Task LogAsync_ValidWork_SavesRecord()
    {
        ServiceResult<int> result = await _service.LogAsync(3, _today, "Replaced tent poles", 45m, _today);

        Assert.That(result.Success, Is.True);
        Assert.That(_repository.Records.Count, Is.EqualTo(1));
        Assert.That(_repository.Records[0].Cost, Is.EqualTo(45m));
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
    }

    /// <summary>Logging work on gear waiting for repair resets its count and puts it back on the shelf.</summary>
    [Test]
    public async Task LogAsync_UnderRepair_ResetsAndMakesAvailable()
    {
        UseTent(15);
        _tent.UpdateStatus(GearStatus.UnderRepair);

        await _service.LogAsync(3, _today, "Full service", 30m, _today);

        Assert.That(_tent.UseCount, Is.EqualTo(0));
        Assert.That(_tent.Status, Is.EqualTo(GearStatus.Available));
    }

    /// <summary>Gear waiting for cleaning has its count reset but still needs cleaning.</summary>
    [Test]
    public async Task LogAsync_NeedsCleaning_StatusStays()
    {
        UseTent(5);
        _tent.UpdateStatus(GearStatus.NeedsCleaning);

        await _service.LogAsync(3, _today, "Seam check", 0m, _today);

        Assert.That(_tent.UseCount, Is.EqualTo(0));
        Assert.That(_tent.Status, Is.EqualTo(GearStatus.NeedsCleaning));
    }

    /// <summary>Gear out on a rental cannot be serviced.</summary>
    [Test]
    public async Task LogAsync_GearOut_Fails()
    {
        _tent.UpdateStatus(GearStatus.Unavailable);

        ServiceResult<int> result = await _service.LogAsync(3, _today, "Tune-up", 20m, _today);

        Assert.That(result.Code, Is.EqualTo("GearOut"));
        Assert.That(_repository.Records.Count, Is.EqualTo(0));
    }

    /// <summary>An unknown gear item is rejected.</summary>
    [Test]
    public async Task LogAsync_UnknownGear_Fails()
    {
        ServiceResult<int> result = await _service.LogAsync(99, _today, "Tune-up", 20m, _today);

        Assert.That(result.Code, Is.EqualTo("GearMissing"));
    }

    /// <summary>A future date is rejected and nothing is saved.</summary>
    [Test]
    public async Task LogAsync_FutureDate_FailsWithoutSaving()
    {
        ServiceResult<int> result = await _service.LogAsync(3, _today.AddDays(1), "Tune-up", 20m, _today);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Code, Is.EqualTo("FutureDate"));
        Assert.That(_repository.Records.Count, Is.EqualTo(0));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
    }

    /// <summary>A blank description is rejected.</summary>
    [Test]
    public async Task LogAsync_BlankWork_Fails()
    {
        ServiceResult<int> result = await _service.LogAsync(3, _today, "   ", 20m, _today);

        Assert.That(result.Code, Is.EqualTo("WorkMissing"));
    }

    /// <summary>A negative cost is rejected.</summary>
    [Test]
    public async Task LogAsync_NegativeCost_Fails()
    {
        ServiceResult<int> result = await _service.LogAsync(3, _today, "Tune-up", -5m, _today);

        Assert.That(result.Code, Is.EqualTo("CostOutOfRange"));
    }

    /// <summary>A free inspection with a cost of zero is allowed.</summary>
    [Test]
    public async Task LogAsync_ZeroCost_Succeeds()
    {
        ServiceResult<int> result = await _service.LogAsync(3, _today, "Inspection only", 0m, _today);

        Assert.That(result.Success, Is.True);
    }

    /// <summary>History lists only that item's jobs, newest first, with the right total.</summary>
    [Test]
    public async Task GetHistoryAsync_TwoJobs_NewestFirstWithTotal()
    {
        _repository.Add(new MaintenanceRecord(5, new DateTime(2027, 1, 10), "Patched hull", 40m));
        _repository.Add(new MaintenanceRecord(5, new DateTime(2027, 3, 2), "New seat strap", 25m));
        _repository.Add(new MaintenanceRecord(6, new DateTime(2027, 2, 1), "Other item", 99m));

        MaintenanceHistoryDto history = await _service.GetHistoryAsync(5);

        Assert.That(history.Records.Count, Is.EqualTo(2));
        Assert.That(history.Records[0].WorkDone, Is.EqualTo("New seat strap"));
        Assert.That(history.TotalCost, Is.EqualTo(65m));
    }

    /// <summary>An item never serviced has an empty history and a total of zero.</summary>
    [Test]
    public async Task GetHistoryAsync_NoJobs_ReturnsEmpty()
    {
        MaintenanceHistoryDto history = await _service.GetHistoryAsync(9);

        Assert.That(history.Records.Count, Is.EqualTo(0));
        Assert.That(history.TotalCost, Is.EqualTo(0m));
    }

    /// <summary>The dashboard puts due gear first, then approaching, and leaves out retired gear.</summary>
    [Test]
    public async Task GetDashboardAsync_MostUrgentFirst_SkipsRetired()
    {
        Bike dueBike = EntityIds.WithId(new Bike("B-317", "Trail Bike", null, 1200m, 6, "Mountain", "Adult", "M"), 4);
        for (int i = 0; i < 8; i++) dueBike.IncrementUseCount();

        Bike retired = EntityIds.WithId(new Bike("B-001", "Old Bike", null, 500m, 6, "Mountain", "Adult", "M"), 5);
        retired.UpdateStatus(GearStatus.Retired);

        UseTent(12);    // 12 of 15 is 80%, so the tent is approaching.
        _gear.Items.Add(dueBike);
        _gear.Items.Add(retired);

        IReadOnlyList<MaintenanceStatusDto> dashboard = await _service.GetDashboardAsync();

        Assert.That(dashboard.Count, Is.EqualTo(2));
        Assert.That(dashboard[0].GearSerial, Is.EqualTo("B-317"));
        Assert.That(dashboard[0].AlertLevel, Is.EqualTo(MaintenanceAlertLevel.Due));
        Assert.That(dashboard[1].AlertLevel, Is.EqualTo(MaintenanceAlertLevel.Approaching));
        Assert.That(dashboard[1].GearType, Is.EqualTo("Tent"));
    }
    /// <summary>Cleaned gear goes back on the shelf.</summary>
    [Test]
    public async Task MarkCleanedAsync_NeedsCleaning_BecomesAvailable()
    {
        _tent.UpdateStatus(GearStatus.NeedsCleaning);

        ServiceResult<GearStatus> result = await _service.MarkCleanedAsync(3);

        Assert.That(result.Value, Is.EqualTo(GearStatus.Available));
        Assert.That(_tent.Status, Is.EqualTo(GearStatus.Available));
    }

    /// <summary>Cleaned gear that is also due for maintenance goes to repair.</summary>
    [Test]
    public async Task MarkCleanedAsync_MaintenanceDue_GoesToRepair()
    {
        UseTent(15);
        _tent.UpdateStatus(GearStatus.NeedsCleaning);

        await _service.MarkCleanedAsync(3);

        Assert.That(_tent.Status, Is.EqualTo(GearStatus.UnderRepair));
    }

    /// <summary>Only gear waiting for cleaning can be marked cleaned.</summary>
    [Test]
    public async Task MarkCleanedAsync_NotDirty_Fails()
    {
        ServiceResult<GearStatus> result = await _service.MarkCleanedAsync(3);

        Assert.That(result.Code, Is.EqualTo("NotDirty"));
        Assert.That(_tent.Status, Is.EqualTo(GearStatus.Available));
    }
}