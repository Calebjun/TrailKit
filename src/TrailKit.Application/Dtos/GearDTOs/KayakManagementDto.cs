// Author: Alison
// Purpose: The DTO for kayak items, as seen in the catalog by management, including policies

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

public record KayakManagementDto(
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
    
    // Kayak specific details
    string KayakType,
    string SeatingStyle,
    int NumSeats,
    int WeightCapacity,
    decimal Length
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
        "Kayak",
        DepositAmount,
        TargetProfitMargin,
        MaintenanceThreshold,
        EstimatedAnnualMaintenanceCosts
    );