// Author: Caleb
// Purpose: Contract for rental and deposit data access (UC3). Implemented in TrailKit.Infrastructure.

using TrailKit.Domain.Entities;

namespace TrailKit.Application.Interfaces;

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