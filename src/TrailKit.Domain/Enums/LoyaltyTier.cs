// Author: Layan
// Purpose: The loyalty tiers a customer reaches with lifetime points (UC7).

namespace TrailKit.Domain.Enums
{
    /// <summary>
    /// The loyalty tier, based on lifetime points.
    /// </summary>
    public enum LoyaltyTier
    {
        /// <summary>Below 500 lifetime points.</summary>
        Bronze,

        /// <summary>500 lifetime points or more.</summary>
        Silver,

        /// <summary>1,500 lifetime points or more.</summary>
        Gold
    }
}
