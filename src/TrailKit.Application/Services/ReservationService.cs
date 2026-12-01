// Author: Layan
// Purpose: UC1 Reserve Gear business logic: gear list, calendar, checks (standing, overlap, max days),
//          price and deposit, save as Pending, my reservations and cancel.

using TrailKit.Application.Dtos;
using TrailKit.Application.Dtos.ReservationDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Application.Rules;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;

namespace TrailKit.Application.Services
{
    /// <summary>
    /// Contract for UC1 Reserve Gear.
    /// </summary>
    public interface IReservationService
    {
        /// <summary>
        /// Gets the gear a customer can reserve (everything that is not retired).
        /// </summary>
        /// <returns>The reservable gear items.</returns>
        Task<List<Gear>> GetReservableGearAsync();

        /// <summary>
        /// Gets 7 days for one gear item, each booked or free.
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <param name="weekStart">The first day to show.</param>
        /// <returns>The 7 calendar days.</returns>
        List<CalendarDayDto> GetCalendar(int gearId, DateTime weekStart);

        /// <summary>
        /// Checks if a reservation is allowed and works out the price and deposit. Nothing is saved.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <param name="input">The gear and dates the customer chose.</param>
        /// <returns>The price and deposit, or why it is blocked plus suggestions.</returns>
        Task<ReservationCheckDto> CheckAsync(int customerId, ReservationInputDto input);

        /// <summary>
        /// Checks the reservation again and saves it as Pending.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <param name="input">The gear and dates the customer chose.</param>
        /// <returns>The saved reservation, or the reason it failed.</returns>
        Task<ServiceResult<ReservationDto>> ReserveAsync(int customerId, ReservationInputDto input);

        /// <summary>
        /// Gets all reservations of a customer for the My Reservations page, with the gear names.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <returns>The customer's reservations.</returns>
        Task<List<ReservationDto>> GetMyReservationsAsync(int customerId);

        /// <summary>
        /// Cancels a Pending reservation that belongs to the customer.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <param name="reservationId">The reservation to cancel.</param>
        /// <returns>Success, or the reason it failed.</returns>
        ServiceResult Cancel(int customerId, int reservationId);

        /// <summary>
        /// Checks if a gear item is reserved or rented on any day from start to end.
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <param name="start">The first day.</param>
        /// <param name="end">The last day.</param>
        /// <returns>True if any day is taken.</returns>
        bool IsBooked(int gearId, DateTime start, DateTime end);
    }

    /// <summary>
    /// Business logic for UC1 Reserve Gear.
    /// </summary>
    public class ReservationService : IReservationService
    {
        /// <summary>How many days ahead to look for free dates to suggest.</summary>
        private const int SuggestionSearchDays = 60;

        /// <summary>Reservation data access (Layan).</summary>
        private readonly IReservationRepository _reservationRepository;

        /// <summary>Gear data access (Alison, UC2).</summary>
        private readonly IGearRepository _gearRepository;

        /// <summary>Customer standing check (Utsah, UC4).</summary>
        private readonly ICustomerService _customerService;

        /// <summary>The maximum rental days rule.</summary>
        private readonly RentalPeriodRule _periodRule;

        /// <summary>Loyalty points (Layan, UC7).</summary>
        private readonly ILoyaltyService _loyaltyService;

        /// <summary>The loyalty money rules (UC7).</summary>
        private readonly LoyaltyCalculator _loyaltyCalculator;

        /// <summary>
        /// Creates the service. ASP.NET Core passes in every dependency (dependency injection).
        /// </summary>
        /// <param name="reservationRepository">Reservation data access.</param>
        /// <param name="gearRepository">Gear data access.</param>
        /// <param name="customerService">Customer standing check.</param>
        /// <param name="periodRule">The maximum rental days rule.</param>
        /// <param name="loyaltyService">Loyalty points (UC7).</param>
        /// <param name="loyaltyCalculator">The loyalty money rules (UC7).</param>
        public ReservationService(IReservationRepository reservationRepository, IGearRepository gearRepository,
                                  ICustomerService customerService, RentalPeriodRule periodRule,
                                  ILoyaltyService loyaltyService, LoyaltyCalculator loyaltyCalculator)
        {
            _reservationRepository = reservationRepository;
            _gearRepository = gearRepository;
            _customerService = customerService;
            _periodRule = periodRule;
            _loyaltyService = loyaltyService;
            _loyaltyCalculator = loyaltyCalculator;
        }

        /// <summary>
        /// Gets the gear a customer can reserve (everything that is not retired).
        /// </summary>
        /// <returns>The reservable gear items.</returns>
        public async Task<List<Gear>> GetReservableGearAsync()
        {
            var list = new List<Gear>();

            foreach (Gear gear in await _gearRepository.GetAllGearAsync())
            {
                if (gear.Status != GearStatus.Retired)
                {
                    list.Add(gear);
                }
            }

            return list;
        }

        /// <summary>
        /// Gets 7 days starting at weekStart, each booked or free.
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <param name="weekStart">The first day to show.</param>
        /// <returns>The 7 calendar days.</returns>
        public List<CalendarDayDto> GetCalendar(int gearId, DateTime weekStart)
        {
            var days = new List<CalendarDayDto>();

            for (int i = 0; i < 7; i++)
            {
                DateTime day = weekStart.Date.AddDays(i);
                days.Add(new CalendarDayDto { Date = day, IsBooked = IsBooked(gearId, day, day) });
            }

            return days;
        }

        /// <summary>
        /// Checks the dates, the gear, the customer's standing, overlaps and the maximum days,
        /// then works out the price and deposit. Nothing is saved here.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <param name="input">The gear and dates the customer chose.</param>
        /// <returns>The price and deposit, or why it is blocked plus suggestions.</returns>
        public async Task<ReservationCheckDto> CheckAsync(int customerId, ReservationInputDto input)
        {
            var check = new ReservationCheckDto();

            // Basic date rules
            if (input.PickupDate.Date < DateTime.Today)
            {
                check.Message = "The pickup date can't be in the past.";
                return check;
            }
            if (input.ReturnDate.Date <= input.PickupDate.Date)
            {
                check.Message = "The return date must be after the pickup date.";
                return check;
            }

            Gear? gear = await _gearRepository.GetGearByIdAsync(input.GearId);
            if (gear == null || gear.Status == GearStatus.Retired)
            {
                check.Message = "That gear item can't be reserved.";
                return check;
            }
            check.GearName = gear.Name;

            // Standing must be Good (Utsah's UC4 rule): show the reason if not
            ServiceResult standing = await _customerService.CanReserveAsync(customerId);
            if (!standing.Success)
            {
                check.Message = standing.Error;
                return check;
            }

            // Overlap with other reservations and active rentals: suggest alternatives
            if (IsBooked(gear.Id, input.PickupDate, input.ReturnDate))
            {
                check.Message = "Those dates are already taken for " + gear.Name + ".";
                await AddSuggestionsAsync(check, gear, input);
                return check;
            }

            // Maximum rental days for this gear type
            int days = (input.ReturnDate.Date - input.PickupDate.Date).Days;
            if (!_periodRule.IsWithinLimit(gear, days))
            {
                check.Message = gear.Name + " can be rented for at most " + _periodRule.MaxRentalDays(gear) + " days.";
                return check;
            }

            // Rental price and deposit
            check.Days = days;
            check.RentalPrice = gear.DailyRate * days;
            check.DepositAmount = gear.GetGearPolicy().DepositAmount;

            // Loyalty points (UC7): blocks of 100, never more than the balance or the price allows
            check.PointsBalance = _loyaltyService.GetRewards(customerId).Balance;
            check.MaxPointsUsable = _loyaltyService.GetMaxPointsUsable(customerId, check.RentalPrice);

            if (input.PointsToUse > 0)
            {
                if (input.PointsToUse % LoyaltyCalculator.PointsPerBlock != 0)
                {
                    check.Message = "Points must be used in blocks of 100.";
                    return check;
                }
                if (input.PointsToUse > check.MaxPointsUsable)
                {
                    check.Message = "You can use at most " + check.MaxPointsUsable + " points on this rental.";
                    return check;
                }

                check.PointsUsed = input.PointsToUse;
                check.Discount = _loyaltyCalculator.DiscountFor(input.PointsToUse);
            }

            check.TotalPrice = check.RentalPrice - check.Discount;
            check.IsAllowed = true;
            return check;
        }

        /// <summary>
        /// The customer confirms: checks everything again, then saves the reservation as Pending.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <param name="input">The gear and dates the customer chose.</param>
        /// <returns>The saved reservation, or the reason it failed.</returns>
        public async Task<ServiceResult<ReservationDto>> ReserveAsync(int customerId, ReservationInputDto input)
        {
            // Run every check again: the dates may have been taken since the customer saw the price
            ReservationCheckDto check = await CheckAsync(customerId, input);
            if (!check.IsAllowed)
            {
                return ServiceResult<ReservationDto>.Fail(check.Message ?? "This reservation isn't allowed.");
            }

            // Loyalty points (UC7): put them on hold now, they are spent at pickup
            if (check.PointsUsed > 0)
            {
                ServiceResult<decimal> hold = _loyaltyService.HoldPoints(customerId, check.PointsUsed, check.RentalPrice);
                if (!hold.Success)
                {
                    return ServiceResult<ReservationDto>.Fail(hold.Error ?? "Your points could not be used.");
                }
            }

            var reservation = new Reservation
            {
                GearId = input.GearId,
                CustomerId = customerId,
                PickupDate = input.PickupDate,
                ReturnDate = input.ReturnDate,
                RentalPrice = check.RentalPrice,
                DepositAmount = check.DepositAmount,
                PointsUsed = check.PointsUsed,
                DiscountAmount = check.Discount
            };

            _reservationRepository.AddReservation(reservation);   // Status starts as Pending

            ReservationDto dto = ToDto(reservation);
            dto.GearName = check.GearName;
            return ServiceResult<ReservationDto>.Ok(dto);
        }

        /// <summary>
        /// Gets all reservations of a customer for the My Reservations page, with the gear names.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <returns>The customer's reservations.</returns>
        public async Task<List<ReservationDto>> GetMyReservationsAsync(int customerId)
        {
            var list = new List<ReservationDto>();

            foreach (Reservation reservation in _reservationRepository.GetReservationsForCustomer(customerId))
            {
                ReservationDto dto = ToDto(reservation);

                // Show the real gear name (Alison's gear repository) instead of "Gear #5"
                Gear? gear = await _gearRepository.GetGearByIdAsync(reservation.GearId);
                if (gear != null)
                {
                    dto.GearName = gear.Name;
                }

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// The customer cancels a Pending reservation before pickup.
        /// </summary>
        /// <param name="customerId">The signed-in customer.</param>
        /// <param name="reservationId">The reservation to cancel.</param>
        /// <returns>Success, or the reason it failed.</returns>
        public ServiceResult Cancel(int customerId, int reservationId)
        {
            Reservation? reservation = _reservationRepository.GetReservation(reservationId);

            if (reservation == null || reservation.CustomerId != customerId)
            {
                return ServiceResult.Fail("Reservation not found.");
            }

            // Only a Pending reservation can be cancelled
            if (reservation.Status != ReservationStatus.Pending)
            {
                return ServiceResult.Fail("Only a Pending reservation can be cancelled.");
            }

            reservation.Cancel();
            _reservationRepository.UpdateReservation(reservation);

            // Loyalty points (UC7): give back the points that were on hold
            if (reservation.PointsUsed > 0)
            {
                _loyaltyService.ReleasePoints(customerId, reservation.PointsUsed);
            }

            return ServiceResult.Ok();
        }

        /// <summary>
        /// Checks if a gear item is reserved or rented on any day from start to end.
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <param name="start">The first day.</param>
        /// <param name="end">The last day.</param>
        /// <returns>True if any day is taken.</returns>
        public bool IsBooked(int gearId, DateTime start, DateTime end)
        {
            foreach (Reservation reservation in _reservationRepository.GetPendingReservationsForGear(gearId))
            {
                if (reservation.Overlaps(start, end))
                {
                    return true;
                }
            }

            foreach (Rental rental in _reservationRepository.GetActiveRentalsForGear(gearId))
            {
                // An overdue item is still out, so it blocks at least until today
                DateTime outUntil = rental.DueDate > DateTime.Today ? rental.DueDate : DateTime.Today;

                if (rental.PickedUpOn.Date <= end.Date && start.Date <= outUntil)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Adds suggestions when the dates are taken: the next free dates for the same item,
        /// and a free item of the same type on the same dates.
        /// </summary>
        /// <param name="check">The check result to add the suggestions to.</param>
        /// <param name="gear">The gear the customer chose.</param>
        /// <param name="input">The dates the customer chose.</param>
        private async Task AddSuggestionsAsync(ReservationCheckDto check, Gear gear, ReservationInputDto input)
        {
            int days = (input.ReturnDate.Date - input.PickupDate.Date).Days;

            for (int shift = 1; shift <= SuggestionSearchDays; shift++)
            {
                DateTime start = input.PickupDate.Date.AddDays(shift);
                DateTime end = start.AddDays(days);

                if (!IsBooked(gear.Id, start, end))
                {
                    check.NextFreePickup = start;
                    check.NextFreeReturn = end;
                    break;
                }
            }

            foreach (Gear other in await _gearRepository.GetAllGearAsync())
            {
                // Same type = same class (Tent, Bike or Kayak)
                if (other.Id != gear.Id && other.GetType() == gear.GetType() && other.Status != GearStatus.Retired
                    && !IsBooked(other.Id, input.PickupDate, input.ReturnDate))
                {
                    check.OtherGearId = other.Id;
                    check.OtherGearName = other.Name;
                    break;
                }
            }
        }

        /// <summary>
        /// Copies a reservation entity into a DTO for the pages (mapped by hand).
        /// </summary>
        /// <param name="reservation">The reservation entity.</param>
        /// <returns>The reservation DTO.</returns>
        private ReservationDto ToDto(Reservation reservation)
        {
            return new ReservationDto
            {
                Id = reservation.Id,
                GearName = "Gear #" + reservation.GearId,
                PickupDate = reservation.PickupDate,
                ReturnDate = reservation.ReturnDate,
                Days = reservation.Days,
                RentalPrice = reservation.RentalPrice,
                DepositAmount = reservation.DepositAmount,
                PointsUsed = reservation.PointsUsed,
                Discount = reservation.DiscountAmount,
                Status = reservation.Status.ToString(),
                CanCancel = reservation.Status == ReservationStatus.Pending
            };
        }
    }
}
