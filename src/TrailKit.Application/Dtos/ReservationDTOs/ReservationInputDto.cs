// Author: Layan
// Purpose: What the customer enters to reserve gear (UC1).

using System.ComponentModel.DataAnnotations;

namespace TrailKit.Application.Dtos.ReservationDTOs
{
    /// <summary>
    /// The gear and dates the customer chooses on the Reserve page.
    /// </summary>
    public class ReservationInputDto
    {
        /// <summary>The gear to reserve. 0 means nothing was chosen.</summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "please choose a valid gear.")]
        public int GearId { get; set; }

        /// <summary>The pickup day. Starts as tomorrow.</summary>
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Pickup Date")]
        public DateTime PickupDate { get; set; } = DateTime.Today.AddDays(1);

        /// <summary>The return day. Starts as the day after tomorrow.</summary>
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Return Date")]
        public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(2);

        /// <summary>Loyalty points to use as a discount (UC7): 0, or blocks of 100.</summary>
        [Range(0, 1000000, ErrorMessage = "Points can't be negative.")]
        [Display(Name = "Points to use")]
        public int PointsToUse { get; set; }
    }
}
