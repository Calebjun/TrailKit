// Author: Layan
// Purpose: What the customer sees on the Rewards page (UC7).

namespace TrailKit.Application.Dtos.LoyaltyDTOs
{
    /// <summary>
    /// A customer's points, tier and what the points are worth.
    /// </summary>
    public class RewardsDto
    {
        /// <summary>Points the customer can spend now.</summary>
        public int Balance { get; set; }

        /// <summary>Points on hold for a reservation that is not picked up yet.</summary>
        public int HeldPoints { get; set; }

        /// <summary>Every point ever earned.</summary>
        public int LifetimePoints { get; set; }

        /// <summary>The tier as text: Bronze, Silver or Gold.</summary>
        public string Tier { get; set; } = string.Empty;

        /// <summary>Lifetime points still needed for the next tier (0 for Gold).</summary>
        public int PointsToNextTier { get; set; }

        /// <summary>The discount the balance is worth right now ($5 per 100 points).</summary>
        public decimal BalanceValue { get; set; }
    }
}
