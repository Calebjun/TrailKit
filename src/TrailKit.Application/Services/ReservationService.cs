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
        Task<List<Gear>> GetReservableGearAsync();
        List<CalendarDayDto> GetCalendar(int gearId, DateTime weekStart);
        Task<ReservationCheckDto> CheckAsync(int customerId, ReservationInputDto input);
        Task<ServiceResult<ReservationDto>> ReserveAsync(int customerId, ReservationInputDto input);
        List<ReservationDto> GetMyReservations(int customerId);
        ServiceResult Cancel(int customerId, int reservationId);
        bool IsBooked(int gearId, DateTime start, DateTime end);
    }

    /// <summary>
    /// Business logic for UC1 Reserve Gear.
    /// </summary>
    public class ReservationService : IReservationService
    {
        private const int SuggestionSearchDays = 60;   // how far ahead to look for free dates

        private readonly IReservationRepository _reservationRepository;
        private readonly IGearRepository _gearRepository;      // Alison (UC2)
        private readonly ICustomerService _customerService;    // Utsah (UC4)
        private readonly RentalPeriodRule _periodRule;

        public ReservationService(IReservationRepository reservationRepository, IGearRepository gearRepository,
                                  ICustomerService customerService, RentalPeriodRule periodRule)
        {
            _reservationRepository = reservationRepository;
            _gearRepository = gearRepository;
            _customerService = customerService;
            _periodRule = periodRule;
        }

        //  the items a customer can choose from (not retired)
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

        //  7 days starting at weekStart, each booked or free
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

        //  Nothing is saved here.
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

            //  standing must be Good (Utsah's UC4 rule): show the reason.
            ServiceResult standing = await _customerService.CanReserveAsync(customerId);
            if (!standing.Success)
            {
                check.Message = standing.Error;
                return check;
            }

            //  overlap with other reservations and active rentals. suggest alternatives.
            if (IsBooked(gear.Id, input.PickupDate, input.ReturnDate))
            {
                check.Message = "Those dates are already taken for " + gear.Name + ".";
                await AddSuggestionsAsync(check, gear, input);
                return check;
            }

            //  maximum rental days for this gear type
            int days = (input.ReturnDate.Date - input.PickupDate.Date).Days;
            if (!_periodRule.IsWithinLimit(gear, days))
            {
                check.Message = gear.Name + " can be rented for at most " + _periodRule.MaxRentalDays(gear) + " days.";
                return check;
            }

            //  rental price and deposit
            check.Days = days;
            check.RentalPrice = gear.DailyRate * days;
            check.DepositAmount = gear.GetGearPolicy().DepositAmount;
            check.IsAllowed = true;
            return check;
        }

        //  the customer confirms -> save as Pending
        public async Task<ServiceResult<ReservationDto>> ReserveAsync(int customerId, ReservationInputDto input)
        {
            // Run every check again: the dates may have been taken since the customer saw the price
            ReservationCheckDto check = await CheckAsync(customerId, input);
            if (!check.IsAllowed)
            {
                return ServiceResult<ReservationDto>.Fail(check.Message ?? "This reservation isn't allowed.");
            }

            var reservation = new Reservation
            {
                GearId = input.GearId,
                CustomerId = customerId,
                PickupDate = input.PickupDate,
                ReturnDate = input.ReturnDate,
                RentalPrice = check.RentalPrice,
                DepositAmount = check.DepositAmount
            };

            _reservationRepository.AddReservation(reservation);   // Status starts as Pending

            ReservationDto dto = ToDto(reservation);
            dto.GearName = check.GearName;
            return ServiceResult<ReservationDto>.Ok(dto);
        }

        // My Reservations page
        public List<ReservationDto> GetMyReservations(int customerId)
        {
            var list = new List<ReservationDto>();

            foreach (Reservation reservation in _reservationRepository.GetReservationsForCustomer(customerId))
            {
                list.Add(ToDto(reservation));
            }

            return list;
        }

        //  alternate flow: the customer cancels a Pending reservation before pickup
        public ServiceResult Cancel(int customerId, int reservationId)
        {
            Reservation? reservation = _reservationRepository.GetReservation(reservationId);

            if (reservation == null || reservation.CustomerId != customerId)
            {
                return ServiceResult.Fail("Reservation not found.");
            }

            //  only a Pending reservation can be cancelled
            if (reservation.Status != ReservationStatus.Pending)
            {
                return ServiceResult.Fail("Only a Pending reservation can be cancelled.");
            }

            reservation.Cancel();
            _reservationRepository.UpdateReservation(reservation);
            return ServiceResult.Ok();
        }

        //  is the item taken on any day from start to end?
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

        //  the next free dates for the same item, and a free item of the same type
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

        // Entity -> DTO (mapped by hand)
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
                Status = reservation.Status.ToString(),
                CanCancel = reservation.Status == ReservationStatus.Pending
            };
        }
    }
}
