// Author: Layan
// Purpose: One reservation as shown to the customer on My Reservations (UC1).

namespace TrailKit.Application.Dtos.ReservationDTOs
{
    /// <summary>
    /// One row on the My Reservations page.
    /// </summary>
    public class ReservationDto
    {
        public int Id { get; set; }
        public string GearName { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int Days { get; set; }
        public decimal RentalPrice { get; set; }
        public decimal DepositAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool CanCancel { get; set; }
    }
}
