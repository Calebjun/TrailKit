using System;
using System.Collections.Generic;
using System.Text;
//Author: Layan
// Purpose:The result of checking a reservation: price and deposit, or why it is blocked (UC1).
namespace TrailKit.Application.Dtos.ReservationDTOs
{
    /// <summary>
    /// The answer to "can I reserve this?": price and deposit, or why not plus suggestions.
    /// </summary>
    public class ReservationCheckDto
    {
        public bool IsAllowed { get; set; }
        public string? Message { get; set; }

        public string GearName { get; set; } = string.Empty;
        public int Days { get; set; }
        public decimal RentalPrice { get; set; }
        public decimal DepositAmount { get; set; }

        //next free dates for the same item
        public DateTime? NextFreePickup { get; set; }
        public DateTime? NextFreeReturn { get; set; }

        //a free item of the same type
        public int? OtherGearId { get; set; }
        public string? OtherGearName { get; set; }
    }
}
