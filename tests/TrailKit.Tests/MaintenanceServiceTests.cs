// Author: Caleb
// Purpose: Unit tests for MaintenanceService, using a fake repository instead of a database.

using TrailKit.Application.Dtos;
using TrailKit.Application.Services;
using TrailKit.Domain.Entities;
using TrailKit.Tests.Fakes;

namespace TrailKit.Tests;

/// <summary>
/// Checks that maintenance is logged only when valid, and that history comes back newest first with a total.
/// </summary>
[TestFixture]
public class MaintenanceServiceTests
{
    /// <summary>The in-memory repository the service writes to.</summary>
    private FakeMaintenanceRepository _repository = null!;

    /// <summary>The service under test.</summary>
    private MaintenanceService _service = null!;

    /// <summary>A fixed "today" so the tests give the same result on any date.</summary>
    private readonly DateTime _today = new DateTime(2027, 3, 15);

    /// <summary>
    /// Creates a fresh fake repository and service before each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        _repository = new FakeMaintenanceRepository();
        _service = new MaintenanceService(_repository);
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
}