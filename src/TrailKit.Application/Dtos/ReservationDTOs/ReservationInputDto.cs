using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
// Author: Layan
// Purpose: What the customer enters to reserve gear (UC1).
namespace TrailKit.Application.Dtos.ReservationDTOs
{


    public class ReservationInputDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "please choose a valid gear.")]
        public int GearId { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Pickup Date")]
        public DateTime PickupDate { get; set; }= DateTime.Today.AddDays(1);
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Return Date")]
        public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(2);
    }
}
