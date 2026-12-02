// Author: Alison
// Purpose: The DTO for bike details, as seen in the catalog by customers.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

public record BikeDto(
    int Id,
    string SerialNumber,
    string Name,
    string? Description,
    string? ImagePath,
    decimal DailyRate,
    GearStatus Status,
    string GearType,
    string BikeType,
    string AgeGroup,
    string Size
    ) : GearDto(
    Id,
    SerialNumber,
    Name,
    Description,
    ImagePath,
    DailyRate,
    Status,
    GearType
);