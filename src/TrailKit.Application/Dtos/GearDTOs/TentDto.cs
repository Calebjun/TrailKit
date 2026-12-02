// Author: Alison
// Purpose: The DTO for tent details, as seen in the catalog by customers.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

public record TentDto
(
    int Id,
    string SerialNumber,
    string Name,
    string? Description,
    string? ImagePath,
    decimal DailyRate,
    GearStatus Status,
    string GearType,
    string TentType,
    int SleepingCapacity,
    decimal Weight
    ): GearDto(
    Id,
    SerialNumber,
    Name,
    Description,
    ImagePath,
    DailyRate,
    Status,
    GearType
);