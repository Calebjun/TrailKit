// Author: Caleb
// Purpose: Tests for RentalService (UC3 Pick Up and Return Gear).

using NUnit.Framework;
using TrailKit.Application.Rules;
using TrailKit.Application.Services;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Entities.Customers;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;
using TrailKit.Tests.Fakes;

namespace TrailKit.Tests;

/// <summary>
/// Tests RentalService against fake repositories. Every test starts with one standard customer (#1),
/// one tent (#10, $30 deposit, maintenance every 15 uses) and one reservation (#100) for today to today + 3.
/// </summary>
[TestFixture]
public class RentalServiceTests
{
    /// <summary>Today in every test.</summary>
    private static readonly DateTime Today = new(2026, 12, 1, 10, 0, 0);

    private FakeRentalRepository _rentals = null!;
    private FakeGearRepository _gear = null!;
    private FakeReservationRepository _reservations = null!;
    private FakeCustomerRepository _customers = null!;
    private FakeCustomerService _customerService = null!;
    private RentalService _service = null!;

    private StandardCustomer _customer = null!;
    private Tent _tent = null!;
    private Reservation _reservation = null!;

    /// <summary>Builds fresh fakes and the starting data before each test.</summary>
    [SetUp]
    public void SetUp()
    {
        _rentals = new FakeRentalRepository();
        _gear = new FakeGearRepository();
        _reservations = new FakeReservationRepository();
        _customers = new FakeCustomerRepository();
        _customerService = new FakeCustomerService();

        _customer = new StandardCustomer { Id = 1, Name = "Sam Rivera" };
        _customers.Items.Add(_customer);

        _tent = EntityIds.WithId(new Tent("TN-001", "Trail 2P Tent", null, 300m, 5, "Backpacking", 2, 4.5m), 10);
        _gear.Items.Add(_tent);

        _reservation = new Reservation
        {
            Id = 100,
            CustomerId = 1,
            GearId = 10,
            PickupDate = Today,
            ReturnDate = Today.AddDays(3)
        };
        _reservations.Items.Add(_reservation);

        _service = new RentalService(_rentals, _gear, _reservations, _customers, _customerService,
            new RentalChargeCalculator(), new MaintenanceMonitor());
    }

    // ---------- Pickup desk ----------

    /// <summary>The desk joins the reservation with its customer and gear.</summary>
    [Test]
    public async Task GetPickupDesk_ListsReservationWithNames()
    {
        var items = await _service.GetPickupDeskAsync(Today, null);

        Assert.That(items, Has.Count.EqualTo(1));
        Assert.That(items[0].CustomerName, Is.EqualTo("Sam Rivera"));
        Assert.That(items[0].GearSerial, Is.EqualTo("TN-001"));
        Assert.That(items[0].DepositAmount, Is.EqualTo(30m));
    }

    /// <summary>Search matches part of the name, ignoring case, or the exact reservation number.</summary>
    [TestCase("rivera", 1)]
    [TestCase("100", 1)]
    [TestCase("10", 0)]
    [TestCase("Alex", 0)]
    public async Task GetPickupDesk_Search_Filters(string search, int expected)
    {
        var items = await _service.GetPickupDeskAsync(Today, search);

        Assert.That(items, Has.Count.EqualTo(expected));
    }

    // ---------- Pick up ----------

    /// <summary>A good pickup creates the rental, takes the deposit, fulfils the reservation and takes the gear off the shelf.</summary>
    [Test]
    public async Task PickUp_Valid_CreatesRentalAndDeposit()
    {
        var result = await _service.PickUpAsync(100, Today);

        Assert.That(result.Success, Is.True, result.Error);
        Rental rental = _rentals.Rentals.Single();
        Assert.That(result.Value, Is.EqualTo(rental.Id));
        Assert.That(rental.DueDate, Is.EqualTo(Today.AddDays(3).Date));
        Assert.That(_rentals.Deposits.Single().Amount, Is.EqualTo(30m));
        Assert.That(_reservation.Status, Is.EqualTo(ReservationStatus.Fulfilled));
        Assert.That(_tent.Status, Is.EqualTo(GearStatus.Unavailable));
    }

    /// <summary>A deposit quoted on the reservation wins over the gear type's deposit.</summary>
    [Test]
    public async Task PickUp_ReservationDeposit_IsUsed()
    {
        _reservation.DepositAmount = 45m;

        await _service.PickUpAsync(100, Today);

        Assert.That(_rentals.Deposits.Single().Amount, Is.EqualTo(45m));
    }

    /// <summary>A reservation already picked up cannot be picked up again.</summary>
    [Test]
    public async Task PickUp_Twice_FailsSecondTime()
    {
        await _service.PickUpAsync(100, Today);
        var second = await _service.PickUpAsync(100, Today);

        Assert.That(second.Code, Is.EqualTo("NotPending"));
        Assert.That(_rentals.Rentals, Has.Count.EqualTo(1));
    }

    /// <summary>An unknown reservation fails.</summary>
    [Test]
    public async Task PickUp_UnknownReservation_Fails()
    {
        var result = await _service.PickUpAsync(999, Today);

        Assert.That(result.Code, Is.EqualTo("NotPending"));
    }

    /// <summary>A reservation that starts tomorrow cannot be picked up today.</summary>
    [Test]
    public async Task PickUp_BeforePickupDate_Fails()
    {
        _reservation.PickupDate = Today.AddDays(1);

        var result = await _service.PickUpAsync(100, Today);

        Assert.That(result.Code, Is.EqualTo("TooEarly"));
    }

    /// <summary>A reservation whose return date has come cannot start a rental.</summary>
    [Test]
    public async Task PickUp_OnReturnDate_Fails()
    {
        var result = await _service.PickUpAsync(100, Today.AddDays(3));

        Assert.That(result.Code, Is.EqualTo("Expired"));
    }

    /// <summary>A suspended customer cannot pick up.</summary>
    [Test]
    public async Task PickUp_SuspendedCustomer_Fails()
    {
        _customer.ApplyStanding(CustomerStanding.Suspended, "Unpaid charges");

        var result = await _service.PickUpAsync(100, Today);

        Assert.That(result.Code, Is.EqualTo("Suspended"));
        Assert.That(_rentals.Rentals, Is.Empty);
    }

    /// <summary>A standard customer with 2 items out has reached the limit.</summary>
    [Test]
    public async Task PickUp_AtRentalLimit_Fails()
    {
        _rentals.Seed(new Rental(20, 1, null, Today.AddDays(-1), Today.AddDays(2)), 30m);
        _rentals.Seed(new Rental(21, 1, null, Today.AddDays(-1), Today.AddDays(2)), 30m);

        var result = await _service.PickUpAsync(100, Today);

        Assert.That(result.Code, Is.EqualTo("LimitReached"));
    }

    /// <summary>Gear that is not Available cannot go out.</summary>
    [TestCase(GearStatus.UnderRepair)]
    [TestCase(GearStatus.NeedsCleaning)]
    [TestCase(GearStatus.Retired)]
    public async Task PickUp_GearNotAvailable_Fails(GearStatus status)
    {
        _tent.UpdateStatus(status);

        var result = await _service.PickUpAsync(100, Today);

        Assert.That(result.Code, Is.EqualTo("GearUnavailable"));
    }

    /// <summary>Gear marked Available but still on an open rental cannot go out twice.</summary>
    [Test]
    public async Task PickUp_GearStillOut_Fails()
    {
        _rentals.Seed(new Rental(10, 2, null, Today.AddDays(-2), Today.AddDays(1)), 30m);

        var result = await _service.PickUpAsync(100, Today);

        Assert.That(result.Code, Is.EqualTo("GearUnavailable"));
    }

    /// <summary>Gear at its maintenance threshold must be serviced first.</summary>
    [Test]
    public async Task PickUp_MaintenanceDue_Fails()
    {
        for (int i = 0; i < 15; i++) _tent.IncrementUseCount();

        var result = await _service.PickUpAsync(100, Today);

        Assert.That(result.Code, Is.EqualTo("MaintenanceDue"));
    }

    // ---------- Return ----------

    /// <summary>Picks up reservation #100 and returns the new rental's id.</summary>
    private async Task<int> PickUpAsync()
    {
        var result = await _service.PickUpAsync(100, Today);
        Assert.That(result.Success, Is.True, result.Error);
        return result.Value;
    }

    /// <summary>An on-time, clean, good return costs nothing, refunds the deposit and puts the gear back.</summary>
    [Test]
    public async Task Return_OnTimeClean_RefundsAll()
    {
        int id = await PickUpAsync();

        var result = await _service.ReturnAsync(id, Today.AddDays(3), Condition.Good, false, null);

        Assert.That(result.Success, Is.True, result.Error);
        Assert.That(result.Value!.TotalCharges, Is.EqualTo(0m));
        Assert.That(result.Value.Refund, Is.EqualTo(30m));
        Assert.That(result.Value.GearStatus, Is.EqualTo(GearStatus.Available));
        Assert.That(_rentals.Deposits.Single().State, Is.EqualTo(HoldState.Released));
        Assert.That(_tent.UseCount, Is.EqualTo(1));
        Assert.That(_customerService.Charges, Is.Empty);
        Assert.That(_customerService.StandingChecks, Is.EqualTo(new[] { 1 }));
    }

    /// <summary>One day late plus cleaning: $15 + $20 = $35. The $30 deposit covers $30, $5 goes to the account.</summary>
    [Test]
    public async Task Return_LateAndDirty_ChargesAccountForRest()
    {
        int id = await PickUpAsync();

        var result = await _service.ReturnAsync(id, Today.AddDays(4), Condition.Good, true, null);

        Assert.That(result.Value!.LateDays, Is.EqualTo(1));
        Assert.That(result.Value.TotalCharges, Is.EqualTo(35m));
        Assert.That(result.Value.PaidFromDeposit, Is.EqualTo(30m));
        Assert.That(result.Value.Refund, Is.EqualTo(0m));
        Assert.That(result.Value.ChargedToAccount, Is.EqualTo(5m));
        Assert.That(result.Value.GearStatus, Is.EqualTo(GearStatus.NeedsCleaning));

        var charge = _customerService.Charges.Single();
        Assert.That(charge.Amount, Is.EqualTo(5m));
        Assert.That(charge.RentalId, Is.EqualTo(id));
        Assert.That(charge.Reason, Does.Contain("late $15.00").And.Contain("cleaning $20.00"));
    }

    /// <summary>A member gets a grace day and a lower cleaning fee: 1 day late plus cleaning costs $10.</summary>
    [Test]
    public async Task Return_Member_UsesMemberPolicy()
    {
        _customers.Items.Clear();
        _customers.Items.Add(new MemberCustomer { Id = 1, Name = "Sam Rivera" });
        int id = await PickUpAsync();

        var result = await _service.ReturnAsync(id, Today.AddDays(4), Condition.Good, true, null);

        Assert.That(result.Value!.LateFee, Is.EqualTo(0m));
        Assert.That(result.Value.CleaningFee, Is.EqualTo(10m));
        Assert.That(result.Value.Refund, Is.EqualTo(20m));
    }

    /// <summary>Damaged gear goes to repair and the damage charge counts against the deposit.</summary>
    [Test]
    public async Task Return_Damaged_GoesToRepair()
    {
        int id = await PickUpAsync();

        var result = await _service.ReturnAsync(id, Today.AddDays(3), Condition.Damaged, true, 50m);

        Assert.That(result.Value!.GearStatus, Is.EqualTo(GearStatus.UnderRepair));
        Assert.That(result.Value.TotalCharges, Is.EqualTo(70m));
        Assert.That(result.Value.ChargedToAccount, Is.EqualTo(40m));
    }

    /// <summary>Damaged needs a charge; other conditions must not have one.</summary>
    [TestCase(Condition.Damaged, null, "DamageChargeMissing")]
    [TestCase(Condition.Damaged, 0.0, "DamageChargeMissing")]
    [TestCase(Condition.Good, 25.0, "DamageChargeNotAllowed")]
    [TestCase(Condition.Worn, 25.0, "DamageChargeNotAllowed")]
    public async Task Return_DamageChargeRule(Condition condition, double? charge, string code)
    {
        int id = await PickUpAsync();

        var result = await _service.ReturnAsync(id, Today.AddDays(3), condition, false, (decimal?)charge);

        Assert.That(result.Code, Is.EqualTo(code));
        Assert.That(_rentals.Rentals.Single().IsReturned, Is.False);
    }

    /// <summary>The use that reaches the threshold sends the gear to maintenance.</summary>
    [Test]
    public async Task Return_ReachesThreshold_GoesToRepair()
    {
        for (int i = 0; i < 14; i++) _tent.IncrementUseCount();
        int id = await PickUpAsync();

        var result = await _service.ReturnAsync(id, Today.AddDays(3), Condition.Good, false, null);

        Assert.That(_tent.UseCount, Is.EqualTo(15));
        Assert.That(result.Value!.GearStatus, Is.EqualTo(GearStatus.UnderRepair));
    }

    /// <summary>A rental cannot be returned twice.</summary>
    [Test]
    public async Task Return_Twice_FailsSecondTime()
    {
        int id = await PickUpAsync();
        await _service.ReturnAsync(id, Today.AddDays(3), Condition.Good, false, null);

        var second = await _service.ReturnAsync(id, Today.AddDays(3), Condition.Good, false, null);

        Assert.That(second.Code, Is.EqualTo("NotActive"));
        Assert.That(_tent.UseCount, Is.EqualTo(1));
    }

    /// <summary>A return dated before the pickup is rejected.</summary>
    [Test]
    public async Task Return_BeforePickup_Fails()
    {
        int id = await PickUpAsync();

        var result = await _service.ReturnAsync(id, Today.AddDays(-1), Condition.Good, false, null);

        Assert.That(result.Code, Is.EqualTo("BeforePickup"));
    }

    // ---------- Active rentals ----------

    /// <summary>An active rental shows with names and its deposit; a returned one disappears.</summary>
    [Test]
    public async Task GetActiveRentals_ShowsOnlyOpenRentals()
    {
        int id = await PickUpAsync();

        var before = await _service.GetActiveRentalsAsync();
        await _service.ReturnAsync(id, Today.AddDays(3), Condition.Good, false, null);
        var after = await _service.GetActiveRentalsAsync();
        var single = await _service.GetActiveRentalAsync(id);

        Assert.That(before.Single().GearName, Is.EqualTo("Trail 2P Tent"));
        Assert.That(before.Single().DepositAmount, Is.EqualTo(30m));
        Assert.That(after, Is.Empty);
        Assert.That(single.Code, Is.EqualTo("NotActive"));
    }
}