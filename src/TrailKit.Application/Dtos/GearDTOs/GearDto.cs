// Author: Alison
// Purpose: The DTO for gear items, as seen in the catalog by customers or management

namespace TrailKit.Application.Dtos.GearDTOs;

/// <summary>
/// The DTO for gear items, as seen in the catalog by customers or management.
/// </summary>
/// <param name="Id">Database ID</param>
/// <param name="SerialNumber">The serial number of the gear item</param>
/// <param name="Name">The name of the gear item</param>
/// <param name="Description">A description of the gear item</param>
/// <param name="DailyRate">The daily rental rate for the gear item</param>
/// <param name="Status">The current status of the gear item</param>
/// <param name="GearType">The type of gear</param>
/// <param name="GearSpecificType">The specific type of gear</param>
public record GearDto(
    int Id,
    string SerialNumber,
    string Name,
    string? Description,
    decimal DailyRate,
    string Status,
    string GearType,
    string GearSpecificType
    );
    