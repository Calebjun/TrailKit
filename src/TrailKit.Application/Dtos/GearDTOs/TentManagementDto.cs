// Author: Alison
// Purpose: The DTO for gear items, as seen in the catalog by management, including policies and tent-specific details.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

public record TentManagementDto(
    int Id,
    string SerialNumber,
    string Name,
    string? Description,
    string? ImagePath,
    decimal PurchasePrice,
    int Lifespan,
    int UseCount,
    decimal DailyRate,
    GearStatus Status,
    string GearType,

    // Policy information
    decimal DepositAmount,
    decimal TargetProfitMargin,
    int MaintenanceThreshold,
    decimal EstimatedAnnualMaintenanceCosts,
    
    // Tent specific details
    string TentType,
    int SleepingCapacity,
    decimal Weight
) : GearManagementDto(
    Id,
    SerialNumber,
    Name,
    Description,
    ImagePath,
    PurchasePrice,
    Lifespan,
    UseCount,
    DailyRate,
    Status,
    "Tent",
    DepositAmount,
    TargetProfitMargin,
    MaintenanceThreshold,
    EstimatedAnnualMaintenanceCosts
);
