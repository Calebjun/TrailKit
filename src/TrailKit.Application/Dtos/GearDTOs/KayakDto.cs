// Author: Alison
// Purpose: The DTO for kayak details, as seen in the catalog by customers.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

public record KayakDto(
    int Id,
    string SerialNumber,
    string Name,
    string? Description,
    string? ImagePath,
    decimal DailyRate,
    GearStatus Status,
    string GearType,
    string KayakType,
    string SeatingStyle,
    int NumSeats,
    int WeightCapacity,
    decimal Length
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