// Author: Caleb
// Purpose: Database access for rentals and their deposits (UC3).

using Microsoft.EntityFrameworkCore;
using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Data;
using TrailKit.Application.Interfaces;

namespace TrailKit.Infrastructure.Repositories;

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