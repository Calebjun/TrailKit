using Microsoft.AspNetCore.Mvc.Rendering;
using TrailKit.Application.Dtos.ReservationDTOs;
namespace TrailKit.Web.Models.ViewModels
{
    //Author: Layan
    //Purpose:Everything the UC1 Reserve page shows: the form, the gear dropdown and the check result.


    /// <summary>
    /// The Reserve page: what the customer typed, the gear to choose from, and the answer from the check.
    /// </summary>
    public class ReserveViewModel
    {


        // what the customer typed in the form
        public ReservationInputDto Input { get; set; } = new ReservationInputDto();
        // the gear to choose from
        public List<SelectListItem> GearList { get; set; } = new List<SelectListItem>();
        // the answer from the check: price and deposit, or why it is blocked
        public ReservationCheckDto? Check { get; set; }
    }
}
