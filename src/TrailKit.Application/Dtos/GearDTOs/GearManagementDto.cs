// Author: Alison
// Purpose: The DTO for gear items, as seen in the catalog by management, including policies.

using TrailKit.Domain.Enums;

namespace TrailKit.Application.Dtos.GearDTOs;

public record GearManagementDto
(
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
    decimal EstimatedAnnualMaintenanceCosts
);