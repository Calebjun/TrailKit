// Author: Alison
// Purpose: The DTO for creating a new Kayak.

namespace TrailKit.Application.Dtos.GearDTOs;

/// <summary>
/// The DTO for creating a new Kayak.
/// </summary>
public class CreateKayakDto
{
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImagePath { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public int Lifespan { get; set; }
    public string KayakType { get; set; } = string.Empty;
    public string SeatingStyle { get; set; } = string.Empty;
    public int NumSeats { get; set; }
    public int WeightCapacity { get; set; }
    public decimal Length { get; set; }
}