// Author: Layan
// Purpose: One day of the gear calendar (UC1).

namespace TrailKit.Application.Dtos.ReservationDTOs
{
    /// <summary>
    /// One day on the calendar: booked or free.
    /// </summary>
    public class CalendarDayDto
    {
        /// <summary>The day.</summary>
        public DateTime Date { get; set; }

        /// <summary>True if the gear is reserved or rented on this day.</summary>
        public bool IsBooked { get; set; }
    }
}
