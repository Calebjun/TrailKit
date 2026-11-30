// Author: Layan
// Purpose: One day of the Availability Calendar (UC1 step 2).

namespace TrailKit.Application.Dtos.ReservationDTOs
{
    /// <summary>
    /// One day on the calendar: booked or free.
    /// </summary>
    public class CalendarDayDto
    {
        public DateTime Date { get; set; }
        public bool IsBooked { get; set; }
    }
}
