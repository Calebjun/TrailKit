// Author: Layan
// Purpose: UC1 Reserve Gear business logic: my reservations, cancel, pickup and the overlap check.

using TrailKit.Application.Dtos;
using TrailKit.Application.Dtos.ReservationDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;

namespace TrailKit.Application.Services
{
    /// <summary>
    /// Contract for UC1. Caleb's Pickup Desk calls MarkPickedUp.
    /// </summary>
    public interface IReservationService
    {
        List<ReservationDto> GetMyReservations(int customerId);
        ServiceResult Cancel(int customerId, int reservationId);
        ServiceResult MarkPickedUp(int reservationId);
        bool IsBooked(int gearId, DateTime start, DateTime end);
    }

    /// <summary>
    /// Business logic for UC1 Reserve Gear.
    /// </summary>
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;

        public ReservationService(IReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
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

        // UC1 alternate flow: the customer cancels a Pending reservation before pickup
        public ServiceResult Cancel(int customerId, int reservationId)
        {
            Reservation? reservation = _reservationRepository.GetReservation(reservationId);

            // Can't cancel a reservation that doesn't exist or belongs to someone else
            if (reservation == null || reservation.CustomerId != customerId)
            {
                return ServiceResult.Fail("Reservation not found.");
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                return ServiceResult.Fail("Only a Pending reservation can be cancelled.");
            }

            reservation.Cancel();
            _reservationRepository.UpdateReservation(reservation);
            return ServiceResult.Ok();
        }

        // Called by Caleb's Pickup Desk (UC3) when staff hand the gear to the customer
        public ServiceResult MarkPickedUp(int reservationId)
        {
            Reservation? reservation = _reservationRepository.GetReservation(reservationId);

            if (reservation == null || reservation.Status != ReservationStatus.Pending)
            {
                return ServiceResult.Fail("No Pending reservation with that number.");
            }

            reservation.MarkFulfilled();
            _reservationRepository.UpdateReservation(reservation);
            return ServiceResult.Ok();
        }

        // UC1 step 5: is the item taken on any day from start to end?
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

        // Entity -> DTO (mapped by hand, like the Week 9 Advanced Architecture lab)
        private ReservationDto ToDto(Reservation reservation)
        {
            return new ReservationDto
            {
                Id = reservation.Id,
                GearName = "Gear #" + reservation.GearId,   // real name after Alison's GearRepository is merged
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
