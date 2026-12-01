// Author: Layan
// Purpose: EF Core repository for loyalty accounts (UC7).

using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities;
using TrailKit.Infrastructure.Data;

namespace TrailKit.Infrastructure.Repositories
{
    /// <summary>
    /// EF Core repository for loyalty accounts.
    /// </summary>
    public class LoyaltyRepository : ILoyaltyRepository
    {
        /// <summary>
        /// The EF Core database context.
        /// </summary>
        private readonly TrailKitDbContext _context;

        /// <summary>
        /// Creates the repository.
        /// </summary>
        /// <param name="context">The EF Core database context.</param>
        public LoyaltyRepository(TrailKitDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets the loyalty account of a customer.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <returns>The account, or null if the customer has none yet.</returns>
        public LoyaltyAccount? GetAccountForCustomer(int customerId)
        {
            return _context.LoyaltyAccounts.FirstOrDefault(a => a.CustomerId == customerId);
        }

        /// <summary>
        /// Saves a new loyalty account to the database.
        /// </summary>
        /// <param name="account">The account to add.</param>
        /// <returns>The saved account with its new ID.</returns>
        public LoyaltyAccount AddAccount(LoyaltyAccount account)
        {
            _context.LoyaltyAccounts.Add(account);
            _context.SaveChanges();
            return account;
        }

        /// <summary>
        /// Saves changes to an existing loyalty account.
        /// </summary>
        /// <param name="account">The account to update.</param>
        /// <returns>The updated account.</returns>
        public LoyaltyAccount UpdateAccount(LoyaltyAccount account)
        {
            _context.LoyaltyAccounts.Update(account);
            _context.SaveChanges();
            return account;
        }
    }
}
