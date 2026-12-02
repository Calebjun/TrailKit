// Author: Alison
// Purpose: The DTO for creating a new Tent.

namespace TrailKit.Application.Dtos.GearDTOs;

/// <summary>
/// The DTO for creating a new Tent.
/// </summary>
public class CreateTentDto
{
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImagePath { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public int Lifespan { get; set; }
    public string TentType { get; set; } = string.Empty;
    public int SleepingCapacity { get; set; }
    public decimal Weight { get; set; }
}