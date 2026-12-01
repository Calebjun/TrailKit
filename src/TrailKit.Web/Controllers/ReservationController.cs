
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos;
using TrailKit.Application.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrailKit.Application.Dtos.ReservationDTOs;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Web.Models.ViewModels;

// Author: Layan
// Purpose: MVC controller for UC1 Reserve Gear: reserve page, my reservations and cancel.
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

        // GET /Reservation/Reserve   (UC1  show the form)
        // The  suggestion links also come here with the gear and dates filled in.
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

        // POST /Reservation/Check   (UC1 price and deposit, or why it's blocked)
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

        // POST /Reservation/Confirm   (UC1  save as Pending)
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

        // GET /Reservation/Calendar   (UC1: 7 days for one gear item, booked or free)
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

        // The gear dropdown: "Name ($rate/day)" for every item that isn't retired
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
