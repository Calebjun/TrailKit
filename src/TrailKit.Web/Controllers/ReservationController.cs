// Author: Layan
// Purpose: MVC controller for UC1 Reserve Gear: my reservations and cancel.

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos;
using TrailKit.Application.Services;

namespace TrailKit.Web.Controllers
{
    /// <summary>
    /// Pages for customers to see and cancel their reservations (UC1).
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        // GET /Reservation/MyReservations
        public IActionResult MyReservations()
        {
            return View(_reservationService.GetMyReservations(GetCustomerId()));
        }

        // POST /Reservation/Cancel/5  (UC1 alternate flow: cancel before pickup)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            ServiceResult result = _reservationService.Cancel(GetCustomerId(), id);

            if (result.Success)
            {
                TempData["Message"] = "Reservation #" + id + " was cancelled.";
            }
            else
            {
                TempData["Message"] = result.Error;
            }

            return RedirectToAction(nameof(MyReservations));
        }

        // The signed-in customer's id, saved in the login cookie at sign-in
        private int GetCustomerId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
