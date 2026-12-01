// Author: Layan
// Purpose: MVC controller for UC1 Reserve Gear: reserve page, calendar, my reservations and cancel.

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrailKit.Application.Dtos;
using TrailKit.Application.Dtos.ReservationDTOs;
using TrailKit.Application.Services;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Web.Models.ViewModels;

namespace TrailKit.Web.Controllers
{
    /// <summary>
    /// Pages for customers to reserve gear, see the calendar, and see and cancel their reservations (UC1).
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class ReservationController : Controller
    {
        /// <summary>The UC1 business logic.</summary>
        private readonly IReservationService _reservationService;

        /// <summary>
        /// Creates the controller.
        /// </summary>
        /// <param name="reservationService">The UC1 business logic.</param>
        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        /// <summary>
        /// GET /Reservation/MyReservations: the signed-in customer's reservations.
        /// </summary>
        /// <returns>The My Reservations page.</returns>
        public async Task<IActionResult> MyReservations()
        {
            return View(await _reservationService.GetMyReservationsAsync(GetCustomerId()));
        }

        /// <summary>
        /// GET /Reservation/Reserve: shows the reserve form.
        /// The suggestion links and the calendar's Reserve links also come here with the gear and dates filled in.
        /// </summary>
        /// <param name="gearId">Optional gear to select.</param>
        /// <param name="pickup">Optional pickup day.</param>
        /// <param name="returnDate">Optional return day.</param>
        /// <returns>The Reserve page.</returns>
        public async Task<IActionResult> Reserve(int? gearId, DateTime? pickup, DateTime? returnDate)
        {
            var model = new ReserveViewModel();

            if (gearId != null)
            {
                model.Input.GearId = gearId.Value;
            }
            if (pickup != null)
            {
                model.Input.PickupDate = pickup.Value;
                model.Input.ReturnDate = pickup.Value.AddDays(1);   // default: return the next day
            }
            if (returnDate != null)
            {
                model.Input.ReturnDate = returnDate.Value;
            }

            model.GearList = await BuildGearListAsync();
            return View(model);
        }

        /// <summary>
        /// POST /Reservation/Check: shows the price and deposit, or why the reservation is blocked.
        /// Nothing is saved.
        /// </summary>
        /// <param name="model">The form the customer sent.</param>
        /// <returns>The Reserve page with the answer.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Check(ReserveViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.Check = await _reservationService.CheckAsync(GetCustomerId(), model.Input);
            }

            model.GearList = await BuildGearListAsync();
            return View("Reserve", model);
        }

        /// <summary>
        /// POST /Reservation/Confirm: saves the reservation as Pending.
        /// </summary>
        /// <param name="model">The gear and dates the customer confirmed.</param>
        /// <returns>My Reservations on success, or the Reserve page with the reason it failed.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(ReserveViewModel model)
        {
            ServiceResult<ReservationDto> result = await _reservationService.ReserveAsync(GetCustomerId(), model.Input);

            if (result.Success)
            {
                TempData["Message"] = "Your reservation for " + result.Value!.GearName + " is confirmed.";
                return RedirectToAction(nameof(MyReservations));
            }

            // Someone took the dates in the meantime: show the reason on the same page
            model.Check = new ReservationCheckDto { Message = result.Error };
            model.GearList = await BuildGearListAsync();
            return View("Reserve", model);
        }

        /// <summary>
        /// GET /Reservation/Calendar: 7 days for one gear item, booked or free.
        /// </summary>
        /// <param name="gearId">Optional gear to show.</param>
        /// <param name="weekStart">Optional first day of the week.</param>
        /// <returns>The Calendar page.</returns>
        public async Task<IActionResult> Calendar(int? gearId, DateTime? weekStart)
        {
            var model = new CalendarViewModel();

            if (weekStart != null)
            {
                model.WeekStart = weekStart.Value.Date;
            }

            // Never show weeks in the past
            if (model.WeekStart < DateTime.Today)
            {
                model.WeekStart = DateTime.Today;
            }

            if (gearId != null)
            {
                model.GearId = gearId.Value;
                model.Days = _reservationService.GetCalendar(model.GearId, model.WeekStart);
            }

            model.GearList = await BuildGearListAsync();
            return View(model);
        }

        /// <summary>
        /// POST /Reservation/Cancel/5: the customer cancels a Pending reservation before pickup.
        /// </summary>
        /// <param name="id">The reservation ID.</param>
        /// <returns>Back to My Reservations with a message.</returns>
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

        /// <summary>
        /// Gets the signed-in customer's ID, saved in the login cookie at sign-in.
        /// </summary>
        /// <returns>The customer ID.</returns>
        private int GetCustomerId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        /// <summary>
        /// Builds the gear dropdown: "Name ($rate/day)" for every item that isn't retired.
        /// </summary>
        /// <returns>The dropdown options.</returns>
        private async Task<List<SelectListItem>> BuildGearListAsync()
        {
            var list = new List<SelectListItem>();

            foreach (Gear gear in await _reservationService.GetReservableGearAsync())
            {
                list.Add(new SelectListItem
                {
                    Value = gear.Id.ToString(),
                    Text = gear.Name + " ($" + gear.DailyRate.ToString("0.00") + "/day)"
                });
            }

            return list;
        }
    }
}
