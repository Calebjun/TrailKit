using TrailKit.Application.Dtos;

namespace TrailKit.Application.Interfaces;

/// <summary>
/// Author: Utsah Tamang
/// Description: Read-only rental queries used by UC4 (account page and the late-return count for standing).
/// Caleb or Utsah replaces the placeholder once Rental, DepositHold and Gear are mapped in TrailKitDbContext.
/// </summary>
public interface IRentalQueryRepository
{
    /// <summary>Gets all rentals of a customer, newest first.</summary>
    /// <param name="customerId">The customer id.</param>
    /// <returns>Rental records for the account page.</returns>
    Task<IReadOnlyList<RentalRecord>> GetForCustomerAsync(int customerId);

    /// <summary>
    /// Counts rentals returned after their due date since a given date
    /// (ReturnedOn.Date is later than DueDate.Date).
    /// </summary>
    /// <param name="customerId">The customer id.</param>
    /// <param name="sinceUtc">Start of the window (for example 90 days ago).</param>
    /// <returns>Number of late returns.</returns>
    Task<int> CountLateReturnsSinceAsync(int customerId, DateTime sinceUtc);
}