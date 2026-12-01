// Author: Layan
// Purpose: UC1 Web API: sends reservation data as JSON (calendar and my reservations).

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos.ReservationDTOs;
using TrailKit.Application.Services;

namespace TrailKit.Web.Controllers.Api
{
    /// <summary>
    /// JSON endpoints for UC1 Reserve Gear. Only customers may call it.
    /// </summary>
    [ApiController]
    [Route("api/reservations")]
    [Authorize(Roles = "Customer")]
    public class ReservationsApiController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationsApiController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        // GET api/reservations/calendar/3?weekStart=2026-12-08
        // 7 days for one gear item, booked or free
        [HttpGet("calendar/{gearId:int}")]
        public ActionResult<List<CalendarDayDto>> GetCalendar(int gearId, [FromQuery] DateTime? weekStart)
        {
            DateTime start = DateTime.Today;

            if (weekStart != null && weekStart.Value.Date > DateTime.Today)
            {
                start = weekStart.Value.Date;
            }

            return Ok(_reservationService.GetCalendar(gearId, start));
        }

        // GET api/reservations/mine
        // The signed-in customer's reservations
        [HttpGet("mine")]
        public ActionResult<List<ReservationDto>> GetMine()
        {
            int customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(_reservationService.GetMyReservations(customerId));
        }
    }
}