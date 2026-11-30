using System;
using System.Collections.Generic;
using System.Text;
//Author : Layan
// Purpose : The current status of a reservation.



namespace TrailKit.Domain.Enums
{

    /// <summary>
    /// Represents the current status of a reservation.
    /// </summary>
    public enum ReservationStatus
    {
        Pending,    // booked by the customer, waiting for pickup
        Fulfilled,  // customer picked up the gear, a rental was created (UC3)
        Cancelled   // customer cancelled before pickup
    }
}
