// Author: Alison
// Purpose: The view model to select the type of gear to create.

using System.ComponentModel.DataAnnotations;

namespace TrailKit.Web.Models.GearViewModels;

public class CreateGearViewModel
{
    [Required(ErrorMessage = "Please select a gear type.")]
    public string? GearType { get; set; }
}