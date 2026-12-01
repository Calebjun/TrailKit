// Author: Layan
// Purpose: The longest each type of gear can be reserved, and the check that a reservation is not too long (UC1).

using TrailKit.Domain.Entities.GearTypes;

namespace TrailKit.Application.Rules
{
    /// <summary>
    /// Decides the maximum number of rental days for a gear item, based on its type.
    /// </summary>
    public class RentalPeriodRule
    {
        /// <summary>The longest a tent can be rented, in days.</summary>
        public const int TentMaxDays = 14;

        /// <summary>The longest a bike can be rented, in days.</summary>
        public const int BikeMaxDays = 7;

        /// <summary>The longest a kayak can be rented, in days.</summary>
        public const int KayakMaxDays = 5;

        /// <summary>The longest any other gear can be rented, in days.</summary>
        public const int DefaultMaxDays = 7;

        /// <summary>
        /// Gets the maximum rental days for a gear item.
        /// </summary>
        /// <param name="gear">The gear item.</param>
        /// <returns>The maximum number of days for its type.</returns>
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

        /// <summary>
        /// Checks that the number of days is at least 1 and not more than the maximum for the gear.
        /// </summary>
        /// <param name="gear">The gear item.</param>
        /// <param name="days">The number of rental days.</param>
        /// <returns>True if the days are allowed.</returns>
        public bool IsWithinLimit(Gear gear, int days)
        {
            return days >= 1 && days <= MaxRentalDays(gear);
        }
    }
}
