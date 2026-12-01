// Author: Layan
// Purpose: Contract for reservation data access (UC1).

using TrailKit.Domain.Entities;

namespace TrailKit.Application.Interfaces
{
    /// <summary>
    /// Repository interface for managing reservations.
    /// </summary>
    public interface IReservationRepository
    {
        /// <summary>
        /// Gets a reservation by its ID.
        /// </summary>
        /// <param name="id">The reservation ID.</param>
        /// <returns>The reservation, or null if not found.</returns>
        Reservation? GetReservation(int id);

        /// <summary>
        /// Gets all reservations for a specific customer.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <returns>The customer's reservations.</returns>
        IEnumerable<Reservation> GetReservationsForCustomer(int customerId);

        /// <summary>
        /// Gets all pending reservations for a specific gear item.
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <returns>The pending reservations for that gear.</returns>
        IEnumerable<Reservation> GetPendingReservationsForGear(int gearId);

        /// <summary>
        /// Gets all active rentals (not returned yet) for a specific gear item.
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <returns>The active rentals for that gear.</returns>
        IEnumerable<Rental> GetActiveRentalsForGear(int gearId);

        /// <summary>
        /// Gets all pending reservations to pick up on or before a day.
        /// </summary>
        /// <param name="day">The pickup day.</param>
        /// <returns>The reservations ready for pickup.</returns>
        IEnumerable<Reservation> GetReservationsForPickup(DateTime day);

        /// <summary>
        /// Adds a new reservation.
        /// </summary>
        /// <param name="reservation">The reservation to add.</param>
        /// <returns>The saved reservation with its new ID.</returns>
        Reservation AddReservation(Reservation reservation);

        /// <summary>
        /// Updates an existing reservation.
        /// </summary>
        /// <param name="reservation">The reservation to update.</param>
        /// <returns>The updated reservation.</returns>
        Reservation UpdateReservation(Reservation reservation);
    }
}
