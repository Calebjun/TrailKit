// Author: Layan
// Purpose: The money rules for loyalty points (UC7): points earned, the discount points give, and how many can be used.

namespace TrailKit.Application.Rules
{
    /// <summary>
    /// Calculates loyalty points and discounts (UC7).
    /// </summary>
    public class LoyaltyCalculator
    {
        public const int PointsPerBlock = 100;       // points are used in blocks of 100
        public const decimal DollarsPerBlock = 5m;   // each block takes $5 off

        // UC7 step 1 + alternate flow 1a: 1 point per whole dollar, only for an on-time return
        public int PointsEarned(decimal rentalFees, bool returnedOnTime)
        {
            if (!returnedOnTime || rentalFees <= 0)
            {
                return 0;
            }

            return (int)Math.Floor(rentalFees);   // $90.75 -> 90 points
        }

        // UC7 step 5: every 100 points take $5 off
        public decimal DiscountFor(int points)
        {
            if (points < 0 || points % PointsPerBlock != 0)
            {
                throw new ArgumentOutOfRangeException(nameof(points), "Points must be 0 or a multiple of 100.");
            }

            return points / PointsPerBlock * DollarsPerBlock;   // 400 -> 4 blocks -> $20
        }

        // UC7 step 6: the most points a customer may use on one rental.
        // Limited by the balance AND by the price, so the price never goes below $0.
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
