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
        public const int SilverPoints = 500;
        public const int GoldPoints = 1500;

        private int _balance;
        private int _heldPoints;
        private int _lifetimePoints;

        [Key]
        public int Id { get; set; }

        public int CustomerId { get; set; }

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

        public void Earn(int points)
        {
            if (points < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(points), "Points to earn cannot be negative.");
            }
            Balance += points;
            LifetimePoints += points;
        }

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
