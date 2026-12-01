// Author: Layan
// Purpose: EF Core repository for reservations (UC1).

using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;
using TrailKit.Infrastructure.Data;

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
        /// Creates the repository.
        /// </summary>
        /// <param name="context">The EF Core database context.</param>
        public ReservationRepository(TrailKitDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets a reservation by its ID.
        /// </summary>
        /// <param name="id">The reservation ID.</param>
        /// <returns>The reservation, or null if not found.</returns>
        public Reservation? GetReservation(int id)
        {
            return _context.Reservations.FirstOrDefault(r => r.Id == id);
        }

        /// <summary>
        /// Gets all reservations for a customer, newest pickup first (My Reservations page).
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <returns>The customer's reservations.</returns>
        public IEnumerable<Reservation> GetReservationsForCustomer(int customerId)
        {
            return _context.Reservations
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.PickupDate)
                .ToList();
        }

        /// <summary>
        /// Gets the pending reservations for a gear item (calendar and overlap check).
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <returns>The pending reservations for that gear.</returns>
        public IEnumerable<Reservation> GetPendingReservationsForGear(int gearId)
        {
            return _context.Reservations
                .Where(r => r.GearId == gearId && r.Status == ReservationStatus.Pending)
                .ToList();
        }

        /// <summary>
        /// Gets the rentals for a gear item that are out and not returned yet (overlap check).
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <returns>The active rentals for that gear.</returns>
        public IEnumerable<Rental> GetActiveRentalsForGear(int gearId)
        {
            return _context.Rentals
                .Where(r => r.GearId == gearId && r.ReturnedOn == null)
                .ToList();
        }

        /// <summary>
        /// Gets the pending reservations to pick up on or before a day (Caleb's Pickup Desk, UC3).
        /// </summary>
        /// <param name="day">The pickup day.</param>
        /// <returns>The reservations ready for pickup, earliest first.</returns>
        public IEnumerable<Reservation> GetReservationsForPickup(DateTime day)
        {
            return _context.Reservations
                .Where(r => r.Status == ReservationStatus.Pending && r.PickupDate <= day.Date)
                .OrderBy(r => r.PickupDate)
                .ToList();
        }

        /// <summary>
        /// Saves a new reservation to the database.
        /// </summary>
        /// <param name="reservation">The reservation to add.</param>
        /// <returns>The saved reservation with its new ID.</returns>
        public Reservation AddReservation(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            _context.SaveChanges();
            return reservation;
        }

        /// <summary>
        /// Saves changes to an existing reservation.
        /// </summary>
        /// <param name="reservation">The reservation to update.</param>
        /// <returns>The updated reservation.</returns>
        public Reservation UpdateReservation(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            _context.SaveChanges();
            return reservation;
        }
    }
}
