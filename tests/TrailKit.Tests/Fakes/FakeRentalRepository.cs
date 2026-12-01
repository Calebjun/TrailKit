// Author: Caleb
// Purpose: An in-memory stand-in for RentalRepository, so RentalService can be tested without a database.

using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities;

namespace TrailKit.Tests.Fakes;

/// <summary>
/// Keeps rentals and deposits in lists, gives them ids like the database would, and counts saves.
/// </summary>
public class FakeRentalRepository : IRentalRepository
{
    /// <summary>The next id to hand out.</summary>
    private int _nextId = 1;

    /// <summary>Every rental, active and returned.</summary>
    public List<Rental> Rentals { get; } = new();

    /// <summary>Every deposit.</summary>
    public List<DepositHold> Deposits { get; } = new();

    /// <summary>How many times anything was saved.</summary>
    public int SaveCount { get; private set; }

    /// <summary>
    /// Adds an existing rental and deposit, as if they had been saved earlier.
    /// </summary>
    /// <param name="rental">The rental.</param>
    /// <param name="depositAmount">Its deposit.</param>
    /// <returns>The rental, now with an id.</returns>
    public Rental Seed(Rental rental, decimal depositAmount)
    {
        EntityIds.WithId(rental, _nextId++);
        Rentals.Add(rental);
        Deposits.Add(EntityIds.WithId(new DepositHold(rental.Id, depositAmount), _nextId++));
        return rental;
    }

    /// <inheritdoc />
    public Task<Rental?> GetByIdAsync(int id) => Task.FromResult(Rentals.FirstOrDefault(r => r.Id == id));

    /// <inheritdoc />
    public Task<DepositHold?> GetDepositAsync(int rentalId) => Task.FromResult(Deposits.FirstOrDefault(d => d.RentalId == rentalId));

    /// <inheritdoc />
    public Task<bool> IsGearOutAsync(int gearId) => Task.FromResult(Rentals.Any(r => r.GearId == gearId && !r.IsReturned));

    /// <inheritdoc />
    public Task<int> CountActiveForCustomerAsync(int customerId) => Task.FromResult(Rentals.Count(r => r.CustomerId == customerId && !r.IsReturned));

    /// <inheritdoc />
    public Task<IReadOnlyList<Rental>> GetActiveAsync()
    {
        IReadOnlyList<Rental> result = Rentals.Where(r => !r.IsReturned).OrderBy(r => r.DueDate).ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<Rental>> GetOverdueAsync(DateTime today)
    {
        IReadOnlyList<Rental> result = Rentals.Where(r => r.IsOverdue(today)).OrderBy(r => r.DueDate).ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<DepositHold> AddWithDepositAsync(Rental rental, decimal depositAmount)
    {
        EntityIds.WithId(rental, _nextId++);
        Rentals.Add(rental);

        DepositHold deposit = EntityIds.WithId(new DepositHold(rental.Id, depositAmount), _nextId++);
        Deposits.Add(deposit);

        SaveCount++;
        return Task.FromResult(deposit);
    }

    /// <inheritdoc />
    public Task SaveChangesAsync()
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}