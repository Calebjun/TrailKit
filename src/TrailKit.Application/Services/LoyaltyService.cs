// Author: Layan
// Purpose: UC7 Earn and Redeem Loyalty Points business logic: rewards summary, earn points on return,
//          hold points as a discount when reserving, redeem them at pickup, release them on cancel.

using TrailKit.Application.Dtos;
using TrailKit.Application.Dtos.LoyaltyDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Application.Rules;
using TrailKit.Domain.Entities;

namespace TrailKit.Application.Services
{
    /// <summary>
    /// Contract for UC7 Earn and Redeem Loyalty Points.
    /// </summary>
    public interface ILoyaltyService
    {
        /// <summary>
        /// Gets a customer's points, tier and what the points are worth.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <returns>The rewards summary.</returns>
        RewardsDto GetRewards(int customerId);

        /// <summary>
        /// Gets the most points a customer may use on one rental.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="rentalPrice">The rental price before the discount.</param>
        /// <returns>The most points usable, in blocks of 100.</returns>
        int GetMaxPointsUsable(int customerId, decimal rentalPrice);

        /// <summary>
        /// Puts points on hold for a reservation and works out the discount.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="points">The points to use (a multiple of 100).</param>
        /// <param name="rentalPrice">The rental price before the discount.</param>
        /// <returns>The discount in dollars, or the reason it failed.</returns>
        ServiceResult<decimal> HoldPoints(int customerId, int points, decimal rentalPrice);

        /// <summary>
        /// Gives held points back when a reservation is cancelled.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="points">The points to give back.</param>
        /// <returns>Success, or the reason it failed.</returns>
        ServiceResult ReleasePoints(int customerId, int points);

        /// <summary>
        /// Spends held points for good when the gear is picked up.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="points">The points to spend.</param>
        /// <returns>Success, or the reason it failed.</returns>
        ServiceResult RedeemPoints(int customerId, int points);

        /// <summary>
        /// Adds points for a returned rental: 1 point per whole dollar, only if returned on time.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="rentalFees">The rental fees paid.</param>
        /// <param name="returnedOnTime">True if the gear came back on time.</param>
        /// <returns>The points earned (0 for a late return).</returns>
        ServiceResult<int> EarnPoints(int customerId, decimal rentalFees, bool returnedOnTime);
    }

    /// <summary>
    /// Business logic for UC7 Earn and Redeem Loyalty Points.
    /// </summary>
    public class LoyaltyService : ILoyaltyService
    {
        /// <summary>Loyalty account data access.</summary>
        private readonly ILoyaltyRepository _loyaltyRepository;

        /// <summary>The loyalty money rules.</summary>
        private readonly LoyaltyCalculator _calculator;

        /// <summary>
        /// Creates the service. ASP.NET Core passes in every dependency (dependency injection).
        /// </summary>
        /// <param name="loyaltyRepository">Loyalty account data access.</param>
        /// <param name="calculator">The loyalty money rules.</param>
        public LoyaltyService(ILoyaltyRepository loyaltyRepository, LoyaltyCalculator calculator)
        {
            _loyaltyRepository = loyaltyRepository;
            _calculator = calculator;
        }

        /// <summary>
        /// Gets a customer's points, tier and what the points are worth.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <returns>The rewards summary.</returns>
        public RewardsDto GetRewards(int customerId)
        {
            LoyaltyAccount account = GetOrCreateAccount(customerId);

            // Only whole blocks of 100 points can be spent
            int usableBalance = account.Balance / LoyaltyCalculator.PointsPerBlock * LoyaltyCalculator.PointsPerBlock;

            return new RewardsDto
            {
                Balance = account.Balance,
                HeldPoints = account.HeldPoints,
                LifetimePoints = account.LifetimePoints,
                Tier = account.Tier.ToString(),
                PointsToNextTier = account.PointsToNextTier,
                BalanceValue = _calculator.DiscountFor(usableBalance)
            };
        }

        /// <summary>
        /// Gets the most points a customer may use on one rental.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="rentalPrice">The rental price before the discount.</param>
        /// <returns>The most points usable, in blocks of 100.</returns>
        public int GetMaxPointsUsable(int customerId, decimal rentalPrice)
        {
            LoyaltyAccount account = GetOrCreateAccount(customerId);
            return _calculator.MaxPointsUsable(account.Balance, rentalPrice);
        }

        /// <summary>
        /// Puts points on hold for a reservation and works out the discount.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="points">The points to use (a multiple of 100).</param>
        /// <param name="rentalPrice">The rental price before the discount.</param>
        /// <returns>The discount in dollars, or the reason it failed.</returns>
        public ServiceResult<decimal> HoldPoints(int customerId, int points, decimal rentalPrice)
        {
            if (points <= 0 || points % LoyaltyCalculator.PointsPerBlock != 0)
            {
                return ServiceResult<decimal>.Fail("Points must be used in blocks of 100.");
            }

            LoyaltyAccount account = GetOrCreateAccount(customerId);

            if (points > _calculator.MaxPointsUsable(account.Balance, rentalPrice))
            {
                return ServiceResult<decimal>.Fail("You can't use that many points on this rental.");
            }

            account.HoldPoints(points);
            _loyaltyRepository.UpdateAccount(account);

            return ServiceResult<decimal>.Ok(_calculator.DiscountFor(points));
        }

        /// <summary>
        /// Gives held points back when a reservation is cancelled.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="points">The points to give back.</param>
        /// <returns>Success, or the reason it failed.</returns>
        public ServiceResult ReleasePoints(int customerId, int points)
        {
            LoyaltyAccount account = GetOrCreateAccount(customerId);

            if (points <= 0 || points > account.HeldPoints)
            {
                return ServiceResult.Fail("Those points are not on hold.");
            }

            account.ReleaseHeldPoints(points);
            _loyaltyRepository.UpdateAccount(account);
            return ServiceResult.Ok();
        }

        /// <summary>
        /// Spends held points for good when the gear is picked up.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="points">The points to spend.</param>
        /// <returns>Success, or the reason it failed.</returns>
        public ServiceResult RedeemPoints(int customerId, int points)
        {
            LoyaltyAccount account = GetOrCreateAccount(customerId);

            if (points <= 0 || points > account.HeldPoints)
            {
                return ServiceResult.Fail("Those points are not on hold.");
            }

            account.Redeem(points);
            _loyaltyRepository.UpdateAccount(account);
            return ServiceResult.Ok();
        }

        /// <summary>
        /// Adds points for a returned rental: 1 point per whole dollar, only if returned on time.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="rentalFees">The rental fees paid.</param>
        /// <param name="returnedOnTime">True if the gear came back on time.</param>
        /// <returns>The points earned (0 for a late return).</returns>
        public ServiceResult<int> EarnPoints(int customerId, decimal rentalFees, bool returnedOnTime)
        {
            int points = _calculator.PointsEarned(rentalFees, returnedOnTime);

            if (points > 0)
            {
                LoyaltyAccount account = GetOrCreateAccount(customerId);
                account.Earn(points);
                _loyaltyRepository.UpdateAccount(account);
            }

            return ServiceResult<int>.Ok(points);
        }

        /// <summary>
        /// Gets the customer's account, or creates an empty one the first time.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <returns>The customer's loyalty account.</returns>
        private LoyaltyAccount GetOrCreateAccount(int customerId)
        {
            LoyaltyAccount? account = _loyaltyRepository.GetAccountForCustomer(customerId);

            if (account == null)
            {
                account = _loyaltyRepository.AddAccount(new LoyaltyAccount { CustomerId = customerId });
            }

            return account;
        }
    }
}
