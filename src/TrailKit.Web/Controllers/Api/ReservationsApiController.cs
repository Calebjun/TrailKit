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
        /// <summary>The UC1 business logic.</summary>
        private readonly IReservationService _reservationService;

        /// <summary>
        /// Creates the controller.
        /// </summary>
        /// <param name="reservationService">The UC1 business logic.</param>
        public ReservationsApiController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        /// <summary>
        /// GET api/reservations/calendar/3?weekStart=2026-12-08: 7 days for one gear item, booked or free.
        /// Weeks in the past start at today.
        /// </summary>
        /// <param name="gearId">The gear ID.</param>
        /// <param name="weekStart">Optional first day of the week.</param>
        /// <returns>JSON list of 7 days.</returns>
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

        /// <summary>
        /// GET api/reservations/mine: the signed-in customer's reservations.
        /// </summary>
        /// <returns>JSON list of reservations.</returns>
        [HttpGet("mine")]
        public async Task<ActionResult<List<ReservationDto>>> GetMine()
        {
            int customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _reservationService.GetMyReservationsAsync(customerId));
        }
    }
}
