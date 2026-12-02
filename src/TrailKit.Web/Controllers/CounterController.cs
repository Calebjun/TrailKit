// Author: Caleb
// Purpose: The counter pages for UC3: the Pickup Desk and the Return form.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos;
using TrailKit.Application.Services;
using TrailKit.Web.Models.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace TrailKit.Web.Controllers;

/// <summary>
/// Pages counter staff use to hand gear out and take it back.
/// All business rules live in RentalService; this controller only moves data between it and the views.
/// </summary>
[Authorize(Roles = "CounterStaff,Manager")]
public class CounterController : Controller
{
    /// <summary>UC3 business logic.</summary>
    private readonly IRentalService _rentalService;

    /// <summary>Tells the controller whether the app is running in Development or Production.</summary>
    private readonly IWebHostEnvironment _environment;

    /// <summary>Creates the controller.</summary>
    /// <param name="rentalService">UC3 business logic, injected by Program.cs.</param>
    /// <param name="environment">The hosting environment, supplied by ASP.NET Core.</param>
    public CounterController(IRentalService rentalService, IWebHostEnvironment environment)
    {
        _rentalService = rentalService;
        _environment = environment;
    }

    /// <summary>
    /// Shows the Pickup Desk: today's reservations, optionally filtered by a search,
    /// and the rentals that are out.
    /// </summary>
    /// <param name="search">A customer name or reservation number to filter by.</param>
    /// <returns>The Pickup Desk page.</returns>
    [HttpGet]
    public async Task<IActionResult> Pickup(string? search)
    {
        IReadOnlyList<PickupItemDto> items = await _rentalService.GetPickupDeskAsync(DateTime.Today, search);

        var model = new PickupDeskViewModel
        {
            Search = search,
            Reservations = items.Select(ToRow).ToList(),
            ActiveRentals = await _rentalService.GetActiveRentalsAsync(),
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
    public async Task<IActionResult> PickUp(int reservationId)
    {
        ServiceResult<int> result = await _rentalService.PickUpAsync(reservationId, DateTime.Now);

        if (result.Success)
        {
            TempData["Message"] = $"Reservation #{reservationId} picked up. Rental #{result.Value} is now out.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Pickup));
    }

    /// <summary>
    /// Shows the Return form for an active rental.
    /// </summary>
    /// <param name="id">The rental number.</param>
    /// <returns>The Return form, or a redirect with an error when the rental is not out.</returns>
    [HttpGet]
    public async Task<IActionResult> Return(int id)
    {
        ServiceResult<ActiveRentalDto> rental = await _rentalService.GetActiveRentalAsync(id);

        if (!rental.Success)
        {
            TempData["Error"] = rental.Error;
            return RedirectToAction(nameof(Pickup));
        }

        var model = new ReturnFormViewModel { RentalId = id };
        FillRentalDetails(model, rental.Value!);
        return View(model);
    }

    /// <summary>
    /// Records a return after staff inspect the item.
    /// </summary>
    /// <param name="model">The details staff entered on the Return form.</param>
    /// <returns>The form again with errors, or a redirect to the Pickup Desk with the charges.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(ReturnFormViewModel model)
    {
        ServiceResult<ActiveRentalDto> rental = await _rentalService.GetActiveRentalAsync(model.RentalId);

        if (!rental.Success)
        {
            TempData["Error"] = rental.Error;
            return RedirectToAction(nameof(Pickup));
        }

        // Display-only fields are not posted back, so fill them in again in case the form is shown again.
        FillRentalDetails(model, rental.Value!);


        // A real return cannot happen in the future. While developing and testing, future dates are allowed
        // so staff can record a late return without waiting days for the due date to pass.
        if (!_environment.IsDevelopment() && model.ReturnedOn > DateTime.Now.AddMinutes(5))
        {
            ModelState.AddModelError(nameof(model.ReturnedOn), "The return date cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        ServiceResult<ReturnResultDto> result = await _rentalService.ReturnAsync(
            model.RentalId, model.ReturnedOn, model.Condition!.Value, model.NeedsCleaning, model.DamageCharge);

        if (!result.Success)
        {
            // A rule the form could not check, such as a charge Utsah's service refused.
            ModelState.AddModelError(string.Empty, result.Error ?? "The return could not be recorded.");
            return View(model);
        }

        TempData["Message"] = Receipt(model.GearName, result.Value!);
        return RedirectToAction(nameof(Pickup));
    }

    /// <summary>
    /// Copies a service result into a Pickup Desk row.
    /// </summary>
    /// <param name="item">The reservation from RentalService.</param>
    /// <returns>The row the view shows.</returns>
    private static PickupRowViewModel ToRow(PickupItemDto item) => new()
    {
        ReservationId = item.ReservationId,
        CustomerName = item.CustomerName,
        GearName = item.GearName,
        GearSerial = item.GearSerial,
        PickupDate = item.PickupDate,
        ReturnDate = item.ReturnDate,
        DepositAmount = item.DepositAmount,
        MaintenanceAlert = item.MaintenanceAlert,
        UsesUntilDue = item.UsesUntilDue
    };

    /// <summary>
    /// Fills the display-only fields of the Return form from the active rental.
    /// </summary>
    /// <param name="model">The form to fill.</param>
    /// <param name="rental">The active rental from RentalService.</param>
    private static void FillRentalDetails(ReturnFormViewModel model, ActiveRentalDto rental)
    {
        model.CustomerName = rental.CustomerName;
        model.GearName = $"{rental.GearName} ({rental.GearSerial})";
        model.PickedUpOn = rental.PickedUpOn;
        model.DueDate = rental.DueDate;
        model.DepositAmount = rental.DepositAmount;
    }

    /// <summary>
    /// Builds the confirmation staff read to the customer after a return.
    /// </summary>
    /// <param name="gearName">The gear's name and serial.</param>
    /// <param name="r">The return's money breakdown.</param>
    /// <returns>A one-paragraph receipt.</returns>
    private static string Receipt(string gearName, ReturnResultDto r)
    {
        if (r.TotalCharges == 0)
        {
            return $"{gearName} returned. No charges. Refund the full ${r.Refund:0.00} deposit. Gear status: {r.GearStatus}.";
        }

        string text = $"{gearName} returned. Charges ${r.TotalCharges:0.00} " +
                      $"(late ${r.LateFee:0.00}, cleaning ${r.CleaningFee:0.00}, damage ${r.DamageCharge:0.00}). " +
                      $"Paid from deposit ${r.PaidFromDeposit:0.00}. Refund ${r.Refund:0.00}.";

        if (r.ChargedToAccount > 0)
        {
            text += $" ${r.ChargedToAccount:0.00} added to the customer's account.";
        }

        return text + $" Gear status: {r.GearStatus}.";
    }
}