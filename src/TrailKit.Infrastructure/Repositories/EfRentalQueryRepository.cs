// Author: Caleb
// Purpose: Real rental queries for UC4's My Account page and standing rule, replacing the placeholder.

using Microsoft.EntityFrameworkCore;
using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Data;
using TrailKit.Application.Dtos;
using TrailKit.Application.Interfaces;

namespace TrailKit.Infrastructure.Repositories;

/// <summary>
/// Reads rentals, deposits and gear names from the database for Utsah's CustomerService.
/// Implements his IRentalQueryRepository, so his code works unchanged.
/// </summary>
public class EfRentalQueryRepository : IRentalQueryRepository
{
    /// <summary>The shared EF Core context.</summary>
    private readonly TrailKitDbContext _context;

    /// <summary>Creates the repository.</summary>
    /// <param name="context">The shared EF Core context, supplied by dependency injection.</param>
    public EfRentalQueryRepository(TrailKitDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RentalRecord>> GetForCustomerAsync(int customerId)
    {
        List<Rental> rentals = await _context.Rentals
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.PickedUpOn)
            .ToListAsync();

        // Load all of this customer's deposits in one query, keyed by rental id for quick lookup.
        List<int> rentalIds = rentals.Select(r => r.Id).ToList();
        Dictionary<int, DepositHold> deposits = await _context.DepositHolds
            .Where(d => rentalIds.Contains(d.RentalId))
            .ToDictionaryAsync(d => d.RentalId);

        // Load the names of every gear item this customer rented in one query, keyed by gear id.
        List<int> gearIds = rentals.Select(r => r.GearId).Distinct().ToList();
        Dictionary<int, string> gearNames = await _context.Gear
            .Where(g => gearIds.Contains(g.Id))
            .ToDictionaryAsync(g => g.Id, g => g.Name + " (" + g.SerialNumber + ")");

        var records = new List<RentalRecord>();

        foreach (Rental rental in rentals)
        {
            deposits.TryGetValue(rental.Id, out DepositHold? deposit);

            records.Add(new RentalRecord
            {
                // The foreign key means the gear always exists; the fallback only guards against odd test data.
                GearName = gearNames.TryGetValue(rental.GearId, out string? name) ? name : $"Gear #{rental.GearId}",
                PickedUpOn = rental.PickedUpOn,
                DueDate = rental.DueDate,
                ReturnedOn = rental.ReturnedOn,
                DepositAmount = deposit?.Amount ?? 0m,
                DepositState = deposit?.State.ToString() ?? "None"
            });
        }

        return records;
    }

    /// <inheritdoc />
    public async Task<int> CountLateReturnsSinceAsync(int customerId, DateTime sinceUtc)
    {
        // Rentals are stored in local time, so convert the start of the window to match.
        DateTime since = sinceUtc.ToLocalTime();

        List<Rental> returned = await _context.Rentals
            .Where(r => r.CustomerId == customerId && r.ReturnedOn != null && r.ReturnedOn >= since)
            .ToListAsync();

        // Late means it came back on a later day than its due date. Counted in C# for clarity.
        return returned.Count(r => r.ReturnedOn!.Value.Date > r.DueDate.Date);
    }
}