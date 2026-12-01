namespace TrailKit.Application.Dtos.GearDTOs;

/// <summary>
/// The DTO for updating an existing gear item.
/// </summary>
public class UpdateGearDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PurchasePrice { get; set; }
    public int Lifespan { get; set; }
}