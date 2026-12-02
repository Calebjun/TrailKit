// Author: Alison
// Purpose: The view model for creating a new Bike.

using System.ComponentModel.DataAnnotations;

namespace TrailKit.Web.Models.GearViewModels;

public class CreateBikeViewModel
{
    [Required]
    public string SerialNumber { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public IFormFile? Image { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal PurchasePrice { get; set; }
    
    [Required]
    [Range(1, 100)]
    public int Lifespan { get; set; }
    
    [Required]
    [StringLength(100)]
    public string BikeType { get; set; }
    
    [Required]
    [StringLength(100)]
    public string AgeGroup { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Size { get; set; }
}