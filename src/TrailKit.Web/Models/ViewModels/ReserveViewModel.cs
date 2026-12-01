// Author: Layan
// Purpose: Everything the UC1 Reserve page shows: the form, the gear dropdown and the check result.

using Microsoft.AspNetCore.Mvc.Rendering;
using TrailKit.Application.Dtos.ReservationDTOs;

namespace TrailKit.Web.Models.ViewModels
{
    /// <summary>
    /// The Reserve page: what the customer typed, the gear to choose from, and the answer from the check.
    /// </summary>
    public class ReserveViewModel
    {
        /// <summary>What the customer typed in the form (gear, pickup date, return date).</summary>
        public ReservationInputDto Input { get; set; } = new ReservationInputDto();

        /// <summary>The options for the gear dropdown.</summary>
        public List<SelectListItem> GearList { get; set; } = new List<SelectListItem>();

        /// <summary>The answer from the check: price and deposit, or why it is blocked. Null before the first check.</summary>
        public ReservationCheckDto? Check { get; set; }
    }
}
