// Author: Layan
// Purpose: The money rules for loyalty points (UC7): points earned, the discount points give, and how many can be used.

namespace TrailKit.Application.Rules
{
    /// <summary>
    /// Calculates loyalty points and discounts (UC7).
    /// </summary>
    public class LoyaltyCalculator
    {
        /// <summary>Points are used in blocks of 100.</summary>
        public const int PointsPerBlock = 100;

        /// <summary>Each block of points takes $5 off.</summary>
        public const decimal DollarsPerBlock = 5m;

        /// <summary>
        /// Points earned for a rental: 1 point per whole dollar, only for an on-time return.
        /// </summary>
        /// <param name="rentalFees">The rental fees paid.</param>
        /// <param name="returnedOnTime">True if the gear came back on time.</param>
        /// <returns>The points earned (for example $90.75 gives 90 points).</returns>
        public int PointsEarned(decimal rentalFees, bool returnedOnTime)
        {
            if (!returnedOnTime || rentalFees <= 0)
            {
                return 0;
            }

            return (int)Math.Floor(rentalFees);   // $90.75 -> 90 points
        }

        /// <summary>
        /// The dollar discount for a number of points: every 100 points take $5 off.
        /// </summary>
        /// <param name="points">The points to use: 0 or a multiple of 100.</param>
        /// <returns>The discount in dollars (for example 400 points give $20).</returns>
        public decimal DiscountFor(int points)
        {
            if (points < 0 || points % PointsPerBlock != 0)
            {
                throw new ArgumentOutOfRangeException(nameof(points), "Points must be 0 or a multiple of 100.");
            }

            return points / PointsPerBlock * DollarsPerBlock;   // 400 -> 4 blocks -> $20
        }

        /// <summary>
        /// The most points a customer may use on one rental. It is limited by the balance
        /// and by the price, so the price never goes below $0.
        /// </summary>
        /// <param name="balance">The customer's points balance.</param>
        /// <param name="rentalPrice">The rental price before the discount.</param>
        /// <returns>The most points usable, in blocks of 100.</returns>
        public int MaxPointsUsable(int balance, decimal rentalPrice)
        {
            if (balance <= 0 || rentalPrice <= 0)
            {
                return 0;
            }

            int blocksInBalance = balance / PointsPerBlock;                        // 450 points -> 4 blocks
            int blocksInPrice = (int)Math.Floor(rentalPrice / DollarsPerBlock);    // $12 -> 2 blocks

            return Math.Min(blocksInBalance, blocksInPrice) * PointsPerBlock;      // -> 200 points
        }
    }
}
