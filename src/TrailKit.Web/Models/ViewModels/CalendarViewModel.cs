// Author: Layan
// Purpose: Everything the UC1 Calendar page shows: the gear dropdown and 7 days, booked or free.

using Microsoft.AspNetCore.Mvc.Rendering;
using TrailKit.Application.Dtos.ReservationDTOs;

namespace TrailKit.Web.Models.ViewModels
{
    /// <summary>
    /// The Calendar page: which gear, which week, and whether each day is booked or free.
    /// </summary>
    public class CalendarViewModel
    {
        // The gear the customer picked (0 = nothing picked yet)
        public int GearId { get; set; }

        // The first day of the week shown
        public DateTime WeekStart { get; set; } = DateTime.Today;

        // The gear dropdown
        public List<SelectListItem> GearList { get; set; } = new List<SelectListItem>();

        // The 7 days, each booked or free
        public List<CalendarDayDto> Days { get; set; } = new List<CalendarDayDto>();
    }
}