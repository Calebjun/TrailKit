// Author: Alison
// Purpose: The DTO for managing a Bike, including policy information.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

public record BikeManagementDto(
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
    
    // Bike specific details
    string BikeType,
    string AgeGroup,
    string Size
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
    "Bike",
    DepositAmount,
    TargetProfitMargin,
    MaintenanceThreshold,
    EstimatedAnnualMaintenanceCosts
);
