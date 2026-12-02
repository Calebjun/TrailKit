// Author: Alison
// Purpose: The DTO for creating a new Bike.

namespace TrailKit.Application.Dtos.GearDTOs;

/// <summary>
/// The DTO for creating a new Bike.
/// </summary>
public class CreateBikeDto
{
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImagePath { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public int Lifespan { get; set; }
    public string BikeType { get; set; } = string.Empty;
    public string AgeGroup { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
}