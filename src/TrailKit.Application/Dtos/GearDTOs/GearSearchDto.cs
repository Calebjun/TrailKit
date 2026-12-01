// Author: Alison
// Purpose: The DTO for searching gear items in the catalog.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

/// <summary>
/// The DTO for searching gear items in the catalog.
/// </summary>
public class GearSearchDto
{
    /// <summary>The term to search for in gear items.</summary>
    public string? SearchTerm { get; set; }
    
    /// <summary>The type of gear to search by. i.e. Kayak, Bike, or Tent.</summary>
    public string? GearType { get; set; }
    
    /// <summary>The specific type of gear to search by. i.e. Mountain Bike, Backpacking Tent, etc.</summary>
    public string? GearSpecificType { get; set; }
    
    /// <summary>The status of the gear item to search by.</summary>
    public GearStatus? Status { get; set; }
    
    /// <summary>The minimum daily rate of the gear item to search by.</summary>
    public decimal? MinDailyRate { get; set; }
    
    /// <summary>The maximum daily rate of the gear item to search by.</summary>
    public decimal? MaxDailyRate { get; set; }
}