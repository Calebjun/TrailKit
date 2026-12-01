// Author: Layan
// Purpose: One reservation as shown to the customer on My Reservations (UC1).

namespace TrailKit.Application.Dtos.ReservationDTOs
{
    /// <summary>
    /// One row on the My Reservations page.
    /// </summary>
    public class ReservationDto
    {
        /// <summary>The reservation ID.</summary>
        public int Id { get; set; }

        /// <summary>The name of the reserved gear.</summary>
        public string GearName { get; set; } = string.Empty;

        /// <summary>The pickup day.</summary>
        public DateTime PickupDate { get; set; }

        /// <summary>The return day.</summary>
        public DateTime ReturnDate { get; set; }

        /// <summary>The number of rental days.</summary>
        public int Days { get; set; }

        /// <summary>The rental price for all the days.</summary>
        public decimal RentalPrice { get; set; }

        /// <summary>The deposit paid at pickup.</summary>
        public decimal DepositAmount { get; set; }

        /// <summary>Loyalty points used on this reservation (UC7).</summary>
        public int PointsUsed { get; set; }

        /// <summary>The discount the points gave, in dollars (UC7).</summary>
        public decimal Discount { get; set; }

        /// <summary>The status as text: Pending, Fulfilled or Cancelled.</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>True if the customer can still cancel (only Pending reservations).</summary>
        public bool CanCancel { get; set; }
    }
}
