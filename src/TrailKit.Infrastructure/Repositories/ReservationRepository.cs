using System;
using System.Collections.Generic;
using System.Text;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;
using TrailKit.Infrastructure.Data;
// Author: Layan
// Purpose: EF Core repository for reservations (UC1).

namespace TrailKit.Infrastructure.Repositories
{
  /// <summary>
  /// EF Core repository for managing reservations.
  /// </summary>
  public class ReservationRepository : IReservationRepository
  {
        /// <summary>
        /// The EF Core database context.
        /// </summary>
        private readonly TrailKitDbContext _context;
        /// <summary>
        /// Initializes a new instance of the <see cref="ReservationRepository"/> class.
        /// </summary>
        /// <param name="context">The EF Core database context.</param>
        public ReservationRepository(TrailKitDbContext context)
        {
            _context = context;
        }
        public Reservation? GetReservation(int id)
        {
            return _context.Reservations.FirstOrDefault(r => r.Id == id);
        }

        // My Reservations page
        public IEnumerable<Reservation> GetReservationsForCustomer(int customerId)
        {
            return _context.Reservations
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.PickupDate)
                .ToList();
        }

        // Calendar + overlap check (UC1 step 5)
        public IEnumerable<Reservation> GetPendingReservationsForGear(int gearId)
        {
            return _context.Reservations
                .Where(r => r.GearId == gearId && r.Status == ReservationStatus.Pending)
                .ToList();
        }

        // Gear that is out and not returned yet (UC1 step 5)
        public IEnumerable<Rental> GetActiveRentalsForGear(int gearId)
        {
            return _context.Rentals
                .Where(r => r.GearId == gearId && r.ReturnedOn == null)
                .ToList();
        }

        // Caleb's Pickup Desk (UC3)
        public IEnumerable<Reservation> GetReservationsForPickup(DateTime day)
        {
            return _context.Reservations
                .Where(r => r.Status == ReservationStatus.Pending && r.PickupDate <= day.Date)
                .OrderBy(r => r.PickupDate)
                .ToList();
        }

        public Reservation AddReservation(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            _context.SaveChanges();
            return reservation;
        }

        public Reservation UpdateReservation(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            _context.SaveChanges();
            return reservation;
        }
    }
}
