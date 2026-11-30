using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;

namespace TrailKit.Application.Services;

public class GearCatalogService
{
    private readonly IGearRepository _gearRepository;
    
    /// <summary>
    /// Dependency injection constructor for the GearCatalogService.
    /// </summary>
    public GearCatalogService(IGearRepository gearRepository)
    {
        _gearRepository = gearRepository;
    }
}