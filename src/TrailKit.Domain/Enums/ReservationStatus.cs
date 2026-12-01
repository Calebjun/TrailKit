// Author: Layan
// Purpose: The current status of a reservation (UC1).

namespace TrailKit.Domain.Enums
{
    /// <summary>
    /// Represents the current status of a reservation.
    /// </summary>
    public enum ReservationStatus
    {
        /// <summary>Booked by the customer, waiting for pickup.</summary>
        Pending,

        /// <summary>The customer picked up the gear and a rental was created (UC3).</summary>
        Fulfilled,

        /// <summary>The customer cancelled before pickup.</summary>
        Cancelled
    }
}
