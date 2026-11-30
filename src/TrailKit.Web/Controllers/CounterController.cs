// Author: Caleb
// Purpose: The counter pages for UC3: the Pickup Desk and the Return form.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Domain.Enums;
using TrailKit.Web.Models.ViewModels;

namespace TrailKit.Web.Controllers;

/// <summary>
/// Pages counter staff use to hand gear out and take it back.
/// TEMPORARY: reads made-up sample data until the gear and reservation tables exist.
/// Each sample method is replaced by a RentalService call later; the views stay the same.
/// </summary>
[Authorize(Roles = "CounterStaff,Manager")]
public class CounterController : Controller
{
    /// <summary>
    /// Shows the Pickup Desk: today's reservations, optionally filtered by a search.
    /// </summary>
    /// <param name="search">A customer name or reservation number to filter by.</param>
    /// <returns>The Pickup Desk page.</returns>
    [HttpGet]
    public IActionResult Pickup(string? search)
    {
        List<PickupRowViewModel> rows = GetSampleReservations();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();
            rows = rows
                .Where(r => r.CustomerName.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || r.ReservationId.ToString() == term)
                .ToList();
        }

        var model = new PickupDeskViewModel
        {
            Search = search,
            Reservations = rows,
            StatusMessage = TempData["Message"] as string
        };

        return View(model);
    }

    /// <summary>
    /// Hands a reserved item to the customer.
    /// </summary>
    /// <param name="reservationId">The reservation being picked up.</param>
    /// <returns>A redirect back to the Pickup Desk with a confirmation or an error.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PickUp(int reservationId)
    {
        PickupRowViewModel? row = GetSampleReservations().FirstOrDefault(r => r.ReservationId == reservationId);

        if (row == null)
        {
            TempData["Error"] = $"Reservation #{reservationId} was not found.";
        }
        else if (!row.CanPickUp)
        {
            TempData["Error"] = $"{row.GearName} ({row.GearSerial}) is due for maintenance. Swap in another item of the same type.";
        }
        else
        {
            // Later: RentalService.PickUpAsync creates the rental, takes the deposit and marks the gear Unavailable.
            TempData["Message"] = $"{row.GearName} ({row.GearSerial}) handed to {row.CustomerName}. Deposit taken: ${row.DepositAmount:0.00}.";
        }

        return RedirectToAction(nameof(Pickup));
    }

    /// <summary>
    /// Shows the Return form for an active rental.
    /// </summary>
    /// <param name="id">The rental number.</param>
    /// <returns>The Return form, or a redirect with an error when the rental is not out.</returns>
    [HttpGet]
    public IActionResult Return(int id)
    {
        ReturnFormViewModel? model = GetSampleRental(id);

        if (model == null)
        {
            TempData["Error"] = $"Rental #{id} is not out. Check the number and try again.";
            return RedirectToAction(nameof(Pickup));
        }

        return View(model);
    }

    /// <summary>
    /// Records a return after staff inspect the item.
    /// </summary>
    /// <param name="model">The details staff entered on the Return form.</param>
    /// <returns>The form again with errors, or a redirect to the Pickup Desk with a confirmation.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Return(ReturnFormViewModel model)
    {
        ReturnFormViewModel? rental = GetSampleRental(model.RentalId);

        if (rental == null)
        {
            TempData["Error"] = $"Rental #{model.RentalId} is not out.";
            return RedirectToAction(nameof(Pickup));
        }

        if (!ModelState.IsValid)
        {
            // Display-only fields are not posted back, so fill them in again before showing the form.
            model.CustomerName = rental.CustomerName;
            model.GearName = rental.GearName;
            model.DueDate = rental.DueDate;
            model.DepositAmount = rental.DepositAmount;
            return View(model);
        }

        // Later: RentalService.ReturnAsync closes the rental, settles the deposit, posts charges and updates the gear.
        TempData["Message"] = $"{rental.GearName} returned by {rental.CustomerName} ({model.Condition}).";
        return RedirectToAction(nameof(Pickup));
    }

    /// <summary>
    /// TEMPORARY sample reservations for the Pickup Desk. Replaced by RentalService later.
    /// </summary>
    /// <returns>Three reservations covering each maintenance alert level.</returns>
    private static List<PickupRowViewModel> GetSampleReservations()
    {
        DateTime today = DateTime.Today;

        return new List<PickupRowViewModel>
        {
            new PickupRowViewModel
            {
                ReservationId = 101, CustomerName = "Sam Lee", GearName = "2-Person Dome Tent", GearSerial = "T-204",
                PickupDate = today, ReturnDate = today.AddDays(3), DepositAmount = 30m,
                MaintenanceAlert = MaintenanceAlertLevel.None, UsesUntilDue = 9
            },
            new PickupRowViewModel
            {
                ReservationId = 102, CustomerName = "Priya Shah", GearName = "Sit-On-Top Kayak", GearSerial = "K-102",
                PickupDate = today, ReturnDate = today.AddDays(2), DepositAmount = 75m,
                MaintenanceAlert = MaintenanceAlertLevel.Approaching, UsesUntilDue = 2
            },
            new PickupRowViewModel
            {
                ReservationId = 103, CustomerName = "Jordan Diaz", GearName = "Trail Mountain Bike", GearSerial = "B-317",
                PickupDate = today, ReturnDate = today.AddDays(1), DepositAmount = 50m,
                MaintenanceAlert = MaintenanceAlertLevel.Due, UsesUntilDue = 0
            }
        };
    }

    /// <summary>
    /// TEMPORARY sample active rental for the Return form. Replaced by RentalService later.
    /// </summary>
    /// <param name="id">The rental number. Only 501 exists in the sample data.</param>
    /// <returns>The rental's Return form, or null when it is not out.</returns>
    private static ReturnFormViewModel? GetSampleRental(int id)
    {
        if (id != 501)
        {
            return null;
        }

        DateTime today = DateTime.Today;

        return new ReturnFormViewModel
        {
            RentalId = 501,
            CustomerName = "Alex Chen",
            GearName = "4-Person Cabin Tent (T-118)",
            PickedUpOn = today.AddDays(-4).AddHours(10),
            DueDate = today.AddDays(-1),
            DepositAmount = 30m
        };
    }
}