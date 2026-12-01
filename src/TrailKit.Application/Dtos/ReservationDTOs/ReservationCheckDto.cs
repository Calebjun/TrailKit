// Author: Layan
// Purpose: The result of checking a reservation: price and deposit, or why it is blocked (UC1).

namespace TrailKit.Application.Dtos.ReservationDTOs
{
    /// <summary>
    /// The answer to "can I reserve this?": price and deposit, or why not plus suggestions.
    /// </summary>
    public class ReservationCheckDto
    {
        /// <summary>True if the reservation passed every check.</summary>
        public bool IsAllowed { get; set; }

        /// <summary>Why the reservation is blocked, or null when it is allowed.</summary>
        public string? Message { get; set; }

        /// <summary>The name of the chosen gear.</summary>
        public string GearName { get; set; } = string.Empty;

        /// <summary>The number of rental days.</summary>
        public int Days { get; set; }

        /// <summary>The rental price: daily rate times days.</summary>
        public decimal RentalPrice { get; set; }

        /// <summary>The deposit for this gear type.</summary>
        public decimal DepositAmount { get; set; }

        /// <summary>The customer's loyalty points balance (UC7).</summary>
        public int PointsBalance { get; set; }

        /// <summary>The most points the customer may use on this rental (UC7).</summary>
        public int MaxPointsUsable { get; set; }

        /// <summary>The points used on this rental (UC7).</summary>
        public int PointsUsed { get; set; }

        /// <summary>The discount the points give, in dollars (UC7).</summary>
        public decimal Discount { get; set; }

        /// <summary>The rental price after the discount.</summary>
        public decimal TotalPrice { get; set; }

        /// <summary>Suggestion: the next free pickup day for the same gear.</summary>
        public DateTime? NextFreePickup { get; set; }

        /// <summary>Suggestion: the return day that goes with NextFreePickup.</summary>
        public DateTime? NextFreeReturn { get; set; }

        /// <summary>Suggestion: the ID of a free gear item of the same type.</summary>
        public int? OtherGearId { get; set; }

        /// <summary>Suggestion: the name of that free gear item.</summary>
        public string? OtherGearName { get; set; }
    }
}
