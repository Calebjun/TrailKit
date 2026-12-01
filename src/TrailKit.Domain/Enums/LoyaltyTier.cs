using System;
using System.Collections.Generic;
using System.Text;
// Author: Layan
// Purpose: The loyalty tiers a customer reaches with lifetime points (UC7).

namespace TrailKit.Domain.Enums
{
    public enum LoyaltyTier
    {
        Bronze,  // below 500 lifetime points
        Silver,  // 500 lifetime points or more
        Gold     // 1,500 lifetime points or more
    }
}
