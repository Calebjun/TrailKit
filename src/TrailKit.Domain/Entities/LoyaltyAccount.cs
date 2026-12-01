// Author: Layan
// Purpose: A customer's loyalty points (UC7): points to spend, points on hold, and the lifetime total.

using System.ComponentModel.DataAnnotations;
using TrailKit.Domain.Enums;

namespace TrailKit.Domain.Entities
{
    /// <summary>
    /// Represents a customer's loyalty account, tracking points and the current tier.
    /// </summary>
    public class LoyaltyAccount
    {
        /// <summary>Lifetime points needed for the Silver tier.</summary>
        public const int SilverPoints = 500;

        /// <summary>Lifetime points needed for the Gold tier.</summary>
        public const int GoldPoints = 1500;

        /// <summary>Points the customer can spend now.</summary>
        private int _balance;

        /// <summary>Points set aside for a reservation that is not picked up yet.</summary>
        private int _heldPoints;

        /// <summary>Every point ever earned. Spending does not lower it.</summary>
        private int _lifetimePoints;

        /// <summary>The primary key of the account.</summary>
        [Key]
        public int Id { get; set; }

        /// <summary>The customer who owns the account.</summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Points the customer can spend now. It can't be negative.
        /// </summary>
        public int Balance
        {
            get { return _balance; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Balance cannot be negative.");
                }
                _balance = value;
            }
        }

        /// <summary>
        /// Points on hold for a reservation. It can't be negative.
        /// </summary>
        public int HeldPoints
        {
            get { return _heldPoints; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Held points cannot be negative.");
                }
                _heldPoints = value;
            }
        }

        /// <summary>
        /// Every point ever earned, used for the tier. It can't be negative.
        /// </summary>
        public int LifetimePoints
        {
            get { return _lifetimePoints; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Lifetime points cannot be negative.");
                }
                _lifetimePoints = value;
            }
        }

        /// <summary>
        /// The tier, worked out from the lifetime points: Bronze, Silver or Gold.
        /// </summary>
        public LoyaltyTier Tier
        {
            get
            {
                if (LifetimePoints >= GoldPoints)
                {
                    return LoyaltyTier.Gold;
                }
                else if (LifetimePoints >= SilverPoints)
                {
                    return LoyaltyTier.Silver;
                }
                else
                {
                    return LoyaltyTier.Bronze;
                }
            }
        }

        /// <summary>
        /// How many more lifetime points are needed for the next tier (0 for Gold).
        /// </summary>
        public int PointsToNextTier
        {
            get
            {
                switch (Tier)
                {
                    case LoyaltyTier.Bronze:
                        return SilverPoints - LifetimePoints;
                    case LoyaltyTier.Silver:
                        return GoldPoints - LifetimePoints;
                    case LoyaltyTier.Gold:
                        return 0;
                    default:
                        throw new InvalidOperationException("Unknown loyalty tier.");
                }
            }
        }

        /// <summary>
        /// Adds earned points to the balance and to the lifetime total.
        /// </summary>
        /// <param name="points">The points earned.</param>
        public void Earn(int points)
        {
            if (points < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(points), "Points to earn cannot be negative.");
            }
            Balance += points;
            LifetimePoints += points;
        }

        /// <summary>
        /// Moves points from the balance to on hold, when the customer uses them on a reservation.
        /// </summary>
        /// <param name="points">The points to hold.</param>
        public void HoldPoints(int points)
        {
            if (points <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(points), "Points to hold must be more than zero.");
            }
            if (points > Balance)
            {
                throw new InvalidOperationException("Not enough points to hold.");
            }
            Balance -= points;
            HeldPoints += points;
        }

        /// <summary>
        /// Gives held points back to the balance, when the reservation is cancelled.
        /// </summary>
        /// <param name="points">The points to give back.</param>
        public void ReleaseHeldPoints(int points)
        {
            if (points <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(points), "Points to release must be more than zero.");
            }
            if (points > HeldPoints)
            {
                throw new InvalidOperationException("Not enough held points to release.");
            }
            HeldPoints -= points;
            Balance += points;
        }

        /// <summary>
        /// Spends held points for good, when the gear is picked up.
        /// </summary>
        /// <param name="points">The points to spend.</param>
        public void Redeem(int points)
        {
            if (points <= 0 || points > HeldPoints)
            {
                throw new InvalidOperationException("Those points are not on hold.");
            }
            HeldPoints -= points;
        }
    }
}
