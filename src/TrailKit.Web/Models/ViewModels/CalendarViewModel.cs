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
        /// <summary>The gear the customer picked (0 = nothing picked yet).</summary>
        public int GearId { get; set; }

        /// <summary>The first day of the week shown.</summary>
        public DateTime WeekStart { get; set; } = DateTime.Today;

        /// <summary>The options for the gear dropdown.</summary>
        public List<SelectListItem> GearList { get; set; } = new List<SelectListItem>();

        /// <summary>The 7 days, each booked or free.</summary>
        public List<CalendarDayDto> Days { get; set; } = new List<CalendarDayDto>();
    }
}
