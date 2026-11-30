// Author: Layan
// Purpose: The longest each type of gear can be reserved, and the check for UC1 step 6.

using TrailKit.Domain.Entities.GearTypes;

namespace TrailKit.Application.Rules
{
    /// <summary>
    /// Decides the maximum number of rental days for a gear item, based on its type.
    /// </summary>
    public class RentalPeriodRule
    {
        public const int TentMaxDays = 14;
        public const int BikeMaxDays = 7;
        public const int KayakMaxDays = 5;
        public const int DefaultMaxDays = 7;

        public int MaxRentalDays(Gear gear)
        {
            if (gear == null)
            {
                throw new ArgumentNullException(nameof(gear));
            }

            if (gear is Tent)
            {
                return TentMaxDays;
            }
            else if (gear is Bike)
            {
                return BikeMaxDays;
            }
            else if (gear is Kayak)
            {
                return KayakMaxDays;
            }

            return DefaultMaxDays;
        }

        public bool IsWithinLimit(Gear gear, int days)
        {
            return days >= 1 && days <= MaxRentalDays(gear);
        }
    }
}