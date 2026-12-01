// Author: Layan
// Purpose: Contract for loyalty account data access (UC7).

using TrailKit.Domain.Entities;

namespace TrailKit.Application.Interfaces
{
    /// <summary>
    /// Repository interface for loyalty accounts.
    /// </summary>
    public interface ILoyaltyRepository
    {
        /// <summary>
        /// Gets the loyalty account of a customer.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <returns>The account, or null if the customer has none yet.</returns>
        LoyaltyAccount? GetAccountForCustomer(int customerId);

        /// <summary>
        /// Adds a new loyalty account.
        /// </summary>
        /// <param name="account">The account to add.</param>
        /// <returns>The saved account with its new ID.</returns>
        LoyaltyAccount AddAccount(LoyaltyAccount account);

        /// <summary>
        /// Saves changes to an existing loyalty account.
        /// </summary>
        /// <param name="account">The account to update.</param>
        /// <returns>The updated account.</returns>
        LoyaltyAccount UpdateAccount(LoyaltyAccount account);
    }
}
