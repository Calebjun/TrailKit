using System;
using System.Collections.Generic;
using System.Text;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;


// Author: Layan
// Purpose:to Contract for reservation data access (UC1).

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
        Reservation? GetReservation(int id);
        /// <summary>
        /// Gets all reservations for a specific customer.
        /// </summary>
        IEnumerable<Reservation> GetReservationsForCustomer(int customerId);
        /// <summary>
        /// Gets all pending reservations for a specific gear item.
        /// </summary>
        IEnumerable<Reservation> GetPendingReservationsForGear(int gearId);
        /// <summary>
        /// Gets all active rentals for a specific gear item.
        /// </summary>
        IEnumerable<Rental> GetActiveRentalsForGear(int gearId);
        /// <summary>
        /// Gets all reservations for a specific pickup day.
        /// </summary>
        IEnumerable<Reservation> GetReservationsForPickup(DateTime day);
        /// <summary>
        /// Adds a new reservation.
        /// </summary>
        Reservation AddReservation(Reservation reservation);
        /// <summary>
        /// Updates an existing reservation.
        /// </summary>
        Reservation UpdateReservation(Reservation reservation);
    }
}
