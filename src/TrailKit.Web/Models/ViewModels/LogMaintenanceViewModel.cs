// Author: Caleb
// Purpose: The Log Maintenance form: the item's details and history, plus what staff enter.

using System.ComponentModel.DataAnnotations;
using TrailKit.Application.Dtos;

namespace TrailKit.Web.Models.ViewModels;

/// <summary>
/// Shows a gear item's maintenance status and history, and collects a new maintenance job.
/// </summary>
public class LogMaintenanceViewModel
{
    /// <summary>The gear item being serviced. Sent back in a hidden field.</summary>
    public int GearId { get; set; }

    /// <summary>The gear item's name and serial. Display only.</summary>
    [Display(Name = "Gear")]
    public string GearName { get; set; } = string.Empty;

    /// <summary>Rentals since the last service. Display only.</summary>
    [Display(Name = "Uses since service")]
    public int UseCount { get; set; }

    /// <summary>Rentals allowed between services. Display only.</summary>
    [Display(Name = "Service every")]
    public int Threshold { get; set; }

    /// <summary>The date the work was done. Defaults to today.</summary>
    [Required]
    [Display(Name = "Serviced on")]
    [DataType(DataType.Date)]
    public DateTime ServicedOn { get; set; } = DateTime.Today;

    /// <summary>A short description of the work.</summary>
    [Required(ErrorMessage = "Describe the work that was done.")]
    [Display(Name = "Work done")]
    [StringLength(500)]
    public string WorkDone { get; set; } = string.Empty;

    /// <summary>What the work cost. Zero is allowed for a free inspection.</summary>
    [Required(ErrorMessage = "Enter the cost, or 0 for a free inspection.")]
    [Display(Name = "Cost")]
    [Range(0, 10000, ErrorMessage = "Enter a cost between $0 and $10,000.")]
    public decimal? Cost { get; set; }

    /// <summary>The item's earlier maintenance jobs, newest first. Display only.</summary>
    public List<MaintenanceRecordDto> History { get; set; } = new();

    /// <summary>The total spent on this item so far. Display only.</summary>
    public decimal TotalCost { get; set; }
}