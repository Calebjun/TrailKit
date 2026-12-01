// Author: Alison
// Purpose: Gear search model containing search criteria and catalog items results.

using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Domain.Enums;

namespace TrailKit.Web.Models.GearViewModels;

/// <summary>
/// Model that contains gear search criteria and resulting catalog items.
/// </summary>
public class GearSearchViewModel
{
    public string? SearchTerm { get; set; }
    public string? GearType { get; set; }
    public string? GearSpecificType { get; set; }
    public GearStatus? Status { get; set; }
    public decimal? MinDailyRate { get; set; }
    public decimal? MaxDailyRate { get; set; }
    public IReadOnlyList<GearDto> Results { get; set; } = new List<GearDto>();
}