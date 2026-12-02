// Author: Caleb
// Purpose: Business logic for UC3 Pick Up and Return Gear.

using TrailKit.Application.Dtos;
using TrailKit.Application.Interfaces;
using TrailKit.Application.Rules;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Entities.Customers;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;
using TrailKit.Domain.Policies;

namespace TrailKit.Application.Services;

/// <summary>
/// Contract for UC3. The Counter pages call this; they never touch a repository directly.
/// </summary>
public interface IRentalService
{
    /// <summary>Lists the reservations ready to hand out, oldest pickup date first.</summary>
    /// <param name="today">Today's date. Reservations due on or before it are listed.</param>
    /// <param name="search">An optional customer name or reservation number to filter by.</param>
    /// <returns>The reservations, with customer, gear and maintenance details filled in.</returns>
    Task<IReadOnlyList<PickupItemDto>> GetPickupDeskAsync(DateTime today, string? search);

    /// <summary>Hands a reserved item to the customer: creates the rental and takes the deposit.</summary>
    /// <param name="reservationId">The reservation being picked up.</param>
    /// <param name="now">The pickup date and time.</param>
    /// <returns>The new rental's id, or a failure explaining why the pickup is not allowed.</returns>
    Task<ServiceResult<int>> PickUpAsync(int reservationId, DateTime now);

    /// <summary>Lists every rental that is out, due soonest first.</summary>
    /// <returns>The active rentals.</returns>
    Task<IReadOnlyList<ActiveRentalDto>> GetActiveRentalsAsync();

    /// <summary>Gets one active rental for the Return form.</summary>
    /// <param name="rentalId">The rental number.</param>
    /// <returns>The rental, or a failure when it does not exist or is already returned.</returns>
    Task<ServiceResult<ActiveRentalDto>> GetActiveRentalAsync(int rentalId);

    /// <summary>
    /// Takes an item back: closes the rental, works out charges, settles the deposit,
    /// updates the gear and posts any unpaid amount to the customer's account.
    /// </summary>
    /// <param name="rentalId">The rental being returned.</param>
    /// <param name="returnedOn">When the item came back.</param>
    /// <param name="condition">The condition staff recorded.</param>
    /// <param name="needsCleaning">True when the item came back dirty.</param>
    /// <param name="damageCharge">The repair cost for a damaged item, otherwise null.</param>
    /// <returns>The money breakdown, or a failure explaining what was wrong.</returns>
    Task<ServiceResult<ReturnResultDto>> ReturnAsync(int rentalId, DateTime returnedOn, Condition condition,
        bool needsCleaning, decimal? damageCharge);
}

/// <summary>
/// Business logic for UC3. Depends only on interfaces and rule classes, all injected by constructor.
/// </summary>
public class RentalService : IRentalService
{
    /// <summary>Rental and deposit data access (Caleb).</summary>
    private readonly IRentalRepository _rentals;

    /// <summary>Gear data access (Alison).</summary>
    private readonly IGearRepository _gear;

    /// <summary>Reservation data access (Layan).</summary>
    private readonly IReservationRepository _reservations;

    /// <summary>Customer data access (Utsah).</summary>
    private readonly ICustomerRepository _customers;

    /// <summary>Customer charges and standing (Utsah).</summary>
    private readonly ICustomerService _customerService;

    /// <summary>Late and cleaning fee rules.</summary>
    private readonly RentalChargeCalculator _calculator;

    /// <summary>Maintenance alert rules.</summary>
    private readonly MaintenanceMonitor _monitor;

    // Layan: UC7 loyalty points, spent at pickup and earned at return
    /// <summary>Loyalty points for the customer (Layan, UC7).</summary>
    private readonly ILoyaltyService? _loyalty;

    /// <summary>Creates the service.</summary>
    /// <param name="rentals">Rental and deposit data access.</param>
    /// <param name="gear">Gear data access.</param>
    /// <param name="reservations">Reservation data access.</param>
    /// <param name="customers">Customer data access.</param>
    /// <param name="customerService">Customer charges and standing.</param>
    /// <param name="calculator">Late and cleaning fee rules.</param>
    /// <param name="monitor">Maintenance alert rules.</param>
    /// <param name="loyalty">Layan: UC7 loyalty points. Optional so the existing tests still work.</param>
    public RentalService(IRentalRepository rentals, IGearRepository gear, IReservationRepository reservations,
        ICustomerRepository customers, ICustomerService customerService,
        RentalChargeCalculator calculator, MaintenanceMonitor monitor, ILoyaltyService? loyalty = null)
    {
        _rentals = rentals;
        _gear = gear;
        _reservations = reservations;
        _customers = customers;
        _customerService = customerService;
        _calculator = calculator;
        _monitor = monitor;
        _loyalty = loyalty;   // Layan: UC7
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PickupItemDto>> GetPickupDeskAsync(DateTime today, string? search)
    {
        var items = new List<PickupItemDto>();

        foreach (Reservation reservation in _reservations.GetReservationsForPickup(today))
        {
            Gear? gear = await _gear.GetGearByIdAsync(reservation.GearId);
            Customer? customer = await _customers.GetByIdAsync(reservation.CustomerId);

            if (gear == null || customer == null)
            {
                continue;   // A reservation pointing at deleted data cannot be picked up, so leave it off the desk.
            }

            int threshold = gear.GetGearPolicy().MaintenanceThreshold;

            items.Add(new PickupItemDto
            {
                ReservationId = reservation.Id,
                CustomerName = customer.Name,
                GearName = gear.Name,
                GearSerial = gear.SerialNumber,
                PickupDate = reservation.PickupDate,
                ReturnDate = reservation.ReturnDate,
                DepositAmount = DepositFor(reservation, gear),
                MaintenanceAlert = _monitor.Check(gear.UseCount, threshold),
                UsesUntilDue = _monitor.UsesUntilDue(gear.UseCount, threshold)
            });
        }

        if (string.IsNullOrWhiteSpace(search))
        {
            return items;
        }

        string term = search.Trim();
        return items
            .Where(i => i.CustomerName.Contains(term, StringComparison.OrdinalIgnoreCase)
                     || i.ReservationId.ToString() == term)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<ServiceResult<int>> PickUpAsync(int reservationId, DateTime now)
    {
        Reservation? reservation = _reservations.GetReservation(reservationId);
        if (reservation == null || reservation.Status != ReservationStatus.Pending)
        {
            return ServiceResult<int>.Fail($"Reservation #{reservationId} is not waiting for pickup.", "NotPending");
        }

        if (reservation.PickupDate.Date > now.Date)
        {
            return ServiceResult<int>.Fail($"Reservation #{reservationId} starts on {reservation.PickupDate:MMM d}.", "TooEarly");
        }

        if (reservation.ReturnDate.Date <= now.Date)
        {
            return ServiceResult<int>.Fail($"Reservation #{reservationId} ended on {reservation.ReturnDate:MMM d}. Book a new one.", "Expired");
        }

        Customer? customer = await _customers.GetByIdAsync(reservation.CustomerId);
        if (customer == null)
        {
            return ServiceResult<int>.Fail("The customer on this reservation no longer exists.", "CustomerMissing");
        }

        if (customer.Standing != CustomerStanding.Good)
        {
            return ServiceResult<int>.Fail($"{customer.Name}'s account is suspended: {customer.SuspensionReason}", "Suspended");
        }

        int activeRentals = await _rentals.CountActiveForCustomerAsync(customer.Id);
        if (activeRentals >= customer.MaxActiveRentals)
        {
            return ServiceResult<int>.Fail($"{customer.Name} already has {activeRentals} items out, the limit for their account.", "LimitReached");
        }

        Gear? gear = await _gear.GetGearByIdAsync(reservation.GearId);
        if (gear == null)
        {
            return ServiceResult<int>.Fail("The reserved gear item no longer exists.", "GearMissing");
        }

        if (gear.Status != GearStatus.Available || await _rentals.IsGearOutAsync(gear.Id))
        {
            return ServiceResult<int>.Fail($"{gear.Name} ({gear.SerialNumber}) is not on the shelf. Its status is {gear.Status}.", "GearUnavailable");
        }

        if (_monitor.IsDue(gear.UseCount, gear.GetGearPolicy().MaintenanceThreshold))
        {
            return ServiceResult<int>.Fail($"{gear.Name} ({gear.SerialNumber}) is due for maintenance. Service it first.", "MaintenanceDue");
        }

        decimal deposit = DepositFor(reservation, gear);
        if (deposit <= 0)
        {
            return ServiceResult<int>.Fail("This gear type has no deposit set. Ask a manager to set one.", "NoDeposit");
        }

        // All checks passed. Change everything in memory first...
        var rental = new Rental(gear.Id, customer.Id, reservation.Id, now, reservation.ReturnDate);
        reservation.MarkFulfilled();
        gear.UpdateStatus(GearStatus.Unavailable);

        // ...then save the rental, deposit, reservation and gear together in one transaction.
        await _rentals.AddWithDepositAsync(rental, deposit);

        // Layan: UC7 spend the points the customer held for this reservation
        if (_loyalty != null && reservation.PointsUsed > 0)
        {
            _loyalty.RedeemPoints(reservation.CustomerId, reservation.PointsUsed);
        }

        return ServiceResult<int>.Ok(rental.Id);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ActiveRentalDto>> GetActiveRentalsAsync()
    {
        var items = new List<ActiveRentalDto>();

        foreach (Rental rental in await _rentals.GetActiveAsync())
        {
            ActiveRentalDto? item = await ToActiveRentalAsync(rental);
            if (item != null)
            {
                items.Add(item);
            }
        }

        return items;
    }

    /// <inheritdoc />
    public async Task<ServiceResult<ActiveRentalDto>> GetActiveRentalAsync(int rentalId)
    {
        Rental? rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null || rental.IsReturned)
        {
            return ServiceResult<ActiveRentalDto>.Fail($"Rental #{rentalId} is not out.", "NotActive");
        }

        ActiveRentalDto? item = await ToActiveRentalAsync(rental);
        return item == null
            ? ServiceResult<ActiveRentalDto>.Fail($"Rental #{rentalId} points at a customer or gear item that no longer exists.", "DataMissing")
            : ServiceResult<ActiveRentalDto>.Ok(item);
    }

    /// <inheritdoc />
    public async Task<ServiceResult<ReturnResultDto>> ReturnAsync(int rentalId, DateTime returnedOn, Condition condition,
        bool needsCleaning, decimal? damageCharge)
    {
        Rental? rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null || rental.IsReturned)
        {
            return ServiceResult<ReturnResultDto>.Fail($"Rental #{rentalId} is not out.", "NotActive");
        }

        if (returnedOn < rental.PickedUpOn)
        {
            return ServiceResult<ReturnResultDto>.Fail("The return date cannot be before the pickup date.", "BeforePickup");
        }

        if (condition == Condition.Damaged && (damageCharge == null || damageCharge <= 0))
        {
            return ServiceResult<ReturnResultDto>.Fail("Enter a damage charge for a damaged item.", "DamageChargeMissing");
        }

        if (condition != Condition.Damaged && damageCharge != null)
        {
            return ServiceResult<ReturnResultDto>.Fail("Only damaged items get a damage charge.", "DamageChargeNotAllowed");
        }

        Customer? customer = await _customers.GetByIdAsync(rental.CustomerId);
        Gear? gear = await _gear.GetGearByIdAsync(rental.GearId);
        if (customer == null || gear == null)
        {
            return ServiceResult<ReturnResultDto>.Fail($"Rental #{rentalId} points at a customer or gear item that no longer exists.", "DataMissing");
        }

        // 1. Work out the charges with the customer's own rules.
        IChargePolicy policy = customer.GetPolicy();
        var result = new ReturnResultDto
        {
            LateDays = _calculator.LateDays(rental, returnedOn, policy),
            LateFee = _calculator.LateFee(rental, returnedOn, policy),
            CleaningFee = needsCleaning ? policy.CleaningFee : 0m,
            DamageCharge = damageCharge ?? 0m
        };
        result.TotalCharges = result.LateFee + result.CleaningFee + result.DamageCharge;

        // 2. Close the rental and settle the deposit.
        rental.Close(returnedOn, condition, needsCleaning);

        DepositHold? deposit = await _rentals.GetDepositAsync(rentalId);
        decimal owed = result.TotalCharges;

        if (deposit != null)
        {
            if (owed > 0)
            {
                owed = deposit.Apply(owed);
            }
            else
            {
                deposit.Release();
            }

            result.PaidFromDeposit = deposit.AppliedAmount;
            result.Refund = deposit.RefundAmount;
        }

        result.ChargedToAccount = owed;

        // 3. Update the gear: one more use, and a status that says where it goes next.
        gear.IncrementUseCount();
        result.GearStatus = NextGearStatus(gear, condition, needsCleaning);
        gear.UpdateStatus(result.GearStatus);

        // Rental, deposit and gear are tracked by the same context, so this one save writes all three.
        await _rentals.SaveChangesAsync();

        // Layan: UC7 earn points on the rental fees the customer paid, only if returned on time
        if (_loyalty != null && rental.ReservationId != null)
        {
            Reservation? booked = _reservations.GetReservation(rental.ReservationId.Value);
            if (booked != null)
            {
                decimal fees = booked.RentalPrice - booked.DiscountAmount;
                _loyalty.EarnPoints(rental.CustomerId, fees, result.LateDays == 0);
            }
        }

        // 4. Post what the deposit did not cover, then re-check standing.
        //    Utsah's AddChargeAsync re-checks standing itself; a late return can suspend an account even when nothing is owed.
        if (owed > 0)
        {
            ServiceResult charged = await _customerService.AddChargeAsync(customer.Id, owed, ChargeReason(result), rentalId);
            if (!charged.Success)
            {
                return ServiceResult<ReturnResultDto>.Fail($"The return was saved, but the ${owed:0.00} charge was not: {charged.Error}", "ChargeFailed");
            }
        }
        else
        {
            await _customerService.ReevaluateStandingAsync(customer.Id);
        }

        return ServiceResult<ReturnResultDto>.Ok(result);
    }

    /// <summary>
    /// Picks the deposit for a pickup: the amount quoted on the reservation, or the gear type's deposit
    /// when the reservation has none.
    /// </summary>
    /// <param name="reservation">The reservation being picked up.</param>
    /// <param name="gear">The reserved gear item.</param>
    /// <returns>The deposit to take.</returns>
    private static decimal DepositFor(Reservation reservation, Gear gear)
    {
        return reservation.DepositAmount > 0 ? reservation.DepositAmount : gear.GetGearPolicy().DepositAmount;
    }

    /// <summary>
    /// Decides where returned gear goes next. Damage comes first, then cleaning, then maintenance.
    /// </summary>
    /// <param name="gear">The gear item, with its use count already increased.</param>
    /// <param name="condition">The condition staff recorded.</param>
    /// <param name="needsCleaning">True when the item came back dirty.</param>
    /// <returns>The gear's new status.</returns>
    private GearStatus NextGearStatus(Gear gear, Condition condition, bool needsCleaning)
    {
        if (condition == Condition.Damaged)
        {
            return GearStatus.UnderRepair;
        }

        if (needsCleaning)
        {
            return GearStatus.NeedsCleaning;
        }

        // GearStatus has no "maintenance due" value, so an item that just reached its threshold goes to UnderRepair.
        return _monitor.IsDue(gear.UseCount, gear.GetGearPolicy().MaintenanceThreshold)
            ? GearStatus.UnderRepair
            : GearStatus.Available;
    }

    /// <summary>
    /// Builds the charge description shown on the customer's account.
    /// </summary>
    /// <param name="result">The return's money breakdown.</param>
    /// <returns>A reason such as "Return charges not covered by deposit: late $30.00, cleaning $20.00".</returns>
    private static string ChargeReason(ReturnResultDto result)
    {
        var parts = new List<string>();

        if (result.LateFee > 0) parts.Add($"late ${result.LateFee:0.00}");
        if (result.CleaningFee > 0) parts.Add($"cleaning ${result.CleaningFee:0.00}");
        if (result.DamageCharge > 0) parts.Add($"damage ${result.DamageCharge:0.00}");

        return "Return charges not covered by deposit: " + string.Join(", ", parts);
    }

    /// <summary>
    /// Joins a rental with its customer, gear and deposit for display.
    /// </summary>
    /// <param name="rental">The rental.</param>
    /// <returns>The display row, or null when the customer or gear no longer exists.</returns>
    private async Task<ActiveRentalDto?> ToActiveRentalAsync(Rental rental)
    {
        Customer? customer = await _customers.GetByIdAsync(rental.CustomerId);
        Gear? gear = await _gear.GetGearByIdAsync(rental.GearId);
        if (customer == null || gear == null)
        {
            return null;
        }

        DepositHold? deposit = await _rentals.GetDepositAsync(rental.Id);

        return new ActiveRentalDto
        {
            RentalId = rental.Id,
            CustomerName = customer.Name,
            GearName = gear.Name,
            GearSerial = gear.SerialNumber,
            PickedUpOn = rental.PickedUpOn,
            DueDate = rental.DueDate,
            DepositAmount = deposit?.Amount ?? 0m
        };
    }
}