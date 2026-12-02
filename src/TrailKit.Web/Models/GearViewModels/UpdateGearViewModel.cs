// Author: Alison
// Purpose: The view model for updating gear items in the customer catalog.

using System.ComponentModel.DataAnnotations;

namespace TrailKit.Web.Models.GearViewModels;

public class UpdateGearViewModel
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public IFormFile? Image { get; set; }
    
    public decimal PurchasePrice { get; set; }
    
    public int Lifespan { get; set; }
}