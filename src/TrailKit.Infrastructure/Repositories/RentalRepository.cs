// Author: Caleb
// Purpose: Database access for rentals and their deposits (UC3).

using Microsoft.EntityFrameworkCore;
using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Data;

namespace TrailKit.Infrastructure.Repositories;

/// <summary>
/// Contract for the rental and deposit queries UC3 needs.
/// </summary>
public interface IRentalRepository
{
    /// <summary>Gets one rental by key.</summary>
    /// <param name="id">The rental id.</param>
    /// <returns>The rental, or null when it does not exist.</returns>
    Task<Rental?> GetByIdAsync(int id);

    /// <summary>Gets the deposit held on a rental.</summary>
    /// <param name="rentalId">The rental id.</param>
    /// <returns>The deposit, or null when the rental has none.</returns>
    Task<DepositHold?> GetDepositAsync(int rentalId);

    /// <summary>Checks whether a gear item is out on a rental that has not come back.</summary>
    /// <param name="gearId">The gear item id.</param>
    /// <returns>True when the item is out.</returns>
    Task<bool> IsGearOutAsync(int gearId);

    /// <summary>Counts a customer's active rentals, to enforce their MaxActiveRentals limit.</summary>
    /// <param name="customerId">The customer id.</param>
    /// <returns>The number of rentals not yet returned.</returns>
    Task<int> CountActiveForCustomerAsync(int customerId);

    /// <summary>Lists every active rental, due soonest first. Used by the Return desk.</summary>
    /// <returns>The active rentals.</returns>
    Task<IReadOnlyList<Rental>> GetActiveAsync();

    /// <summary>Lists active rentals past their due date, most overdue first.</summary>
    /// <param name="today">The date to compare against.</param>
    /// <returns>The overdue rentals.</returns>
    Task<IReadOnlyList<Rental>> GetOverdueAsync(DateTime today);

    /// <summary>
    /// Saves a new rental and takes its deposit in one step. Both are saved, or neither is.
    /// Any other pending changes, such as the gear's new status, are saved with them.
    /// </summary>
    /// <param name="rental">The new rental.</param>
    /// <param name="depositAmount">The deposit for the gear type.</param>
    /// <returns>The deposit that was taken.</returns>
    Task<DepositHold> AddWithDepositAsync(Rental rental, decimal depositAmount);

    /// <summary>Saves changes to rentals and deposits loaded through this repository.</summary>
    Task SaveChangesAsync();
}

/// <summary>
/// EF Core repository for rentals and deposits.
/// </summary>
public class RentalRepository : IRentalRepository
{
    /// <summary>The shared EF Core context.</summary>
    private readonly TrailKitDbContext _context;

    /// <summary>Creates the repository.</summary>
    /// <param name="context">The shared EF Core context, supplied by dependency injection.</param>
    public RentalRepository(TrailKitDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Rental?> GetByIdAsync(int id)
    {
        return await _context.Rentals.FindAsync(id);
    }

    /// <inheritdoc />
    public async Task<DepositHold?> GetDepositAsync(int rentalId)
    {
        return await _context.DepositHolds.FirstOrDefaultAsync(d => d.RentalId == rentalId);
    }

    /// <inheritdoc />
    public async Task<bool> IsGearOutAsync(int gearId)
    {
        return await _context.Rentals.AnyAsync(r => r.GearId == gearId && r.ReturnedOn == null);
    }

    /// <inheritdoc />
    public async Task<int> CountActiveForCustomerAsync(int customerId)
    {
        return await _context.Rentals.CountAsync(r => r.CustomerId == customerId && r.ReturnedOn == null);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Rental>> GetActiveAsync()
    {
        return await _context.Rentals
            .Where(r => r.ReturnedOn == null)
            .OrderBy(r => r.DueDate)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Rental>> GetOverdueAsync(DateTime today)
    {
        DateTime todayDate = today.Date;

        return await _context.Rentals
            .Where(r => r.ReturnedOn == null && r.DueDate < todayDate)
            .OrderBy(r => r.DueDate)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<DepositHold> AddWithDepositAsync(Rental rental, decimal depositAmount)
    {
        // A transaction makes the two saves act as one: if the second fails, the first is undone.
        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();   // SQLite assigns rental.Id here.

        var deposit = new DepositHold(rental.Id, depositAmount);
        _context.DepositHolds.Add(deposit);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
        return deposit;
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}