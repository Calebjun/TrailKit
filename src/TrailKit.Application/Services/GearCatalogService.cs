// Author: Alison
// Purpose: The service for managing the gear catalog, including adding, updating, deleting, and searching for gear items.

using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;
using TrailKit.Domain.Services;

namespace TrailKit.Application.Services;

/// <summary>
/// The service for managing the gear catalog.
/// </summary>
public class GearCatalogService
{
    private readonly IGearRepository _gearRepository;
    private readonly GearRateCalculator _gearRateCalculator;
    private readonly IGearImageStorage _gearImageStorage;
    
    /// <summary>
    /// Dependency injection constructor for the GearCatalogService.
    /// </summary>
    public GearCatalogService(IGearRepository gearRepository, GearRateCalculator gearRateCalculator, IGearImageStorage gearImageStorage)
    {
        _gearRepository = gearRepository;
        _gearRateCalculator = gearRateCalculator;
        _gearImageStorage = gearImageStorage;
    }

    #region Customer Operations

    /// <summary>
    /// Get all gear items from the catalog.
    /// </summary>
    public async Task<IReadOnlyList<GearDto>> GetAllGearAsync(
        CancellationToken cancellationToken = default)
    {
        var gearItems = await _gearRepository.GetAllGearAsync(
            cancellationToken);
        
        return gearItems.Select(MapToDto).ToList();
    }
    
    /// <summary>
    /// Get a gear item by its ID.
    /// </summary>
    public async Task<GearDto> GetGearByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var gearItem = await _gearRepository.GetGearByIdAsync(
            id, cancellationToken);
        
        if (gearItem == null)
        {
            throw new KeyNotFoundException($"Gear item with ID {id} not found.");
        }
        
        return MapToDto(gearItem);
    }
    
    /// <summary>
    /// Searches for gear items based on the provided search criteria.
    /// </summary>
    public async Task<IReadOnlyList<GearDto>> SearchGearAsync(
        GearSearchDto search,
        CancellationToken cancellationToken = default)
    {
       if (search.MinDailyRate < 0 || search.MaxDailyRate < 0)
       {
           throw new ArgumentException("Daily rates cannot be negative.");
       }
       
       if (search.MinDailyRate.HasValue &&
           search.MaxDailyRate.HasValue &&
           search.MinDailyRate > search.MaxDailyRate)
       {
           throw new ArgumentException("MinDailyRate cannot be greater than MaxDailyRate.");
       }
       
       var gearItems = await _gearRepository.SearchGearAsync(
           search, cancellationToken);
       
       return gearItems.Select(MapToDto).ToList();
    }
    
    /// <summary>
    /// Retrieves all available gear items from the catalog.
    /// </summary>
    public async Task<IReadOnlyList<GearDto>> GetAvailableGearAsync(
        CancellationToken cancellationToken = default)
    {
        var gearItems = await _gearRepository.GetAvailableGearAsync(cancellationToken);
        return gearItems.Select(MapToDto).ToList();
    }

    #endregion

    #region Management Operations

    /// <summary>
    /// Gets gear item by id for management.
    /// </summary>
    public async Task<GearManagementDto?> GetGearForManagementByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var gear = await _gearRepository.GetGearByIdAsync(id, cancellationToken);
        
        if (gear == null)
        {
            return null;
        }

        return MapToManagementDto(gear);

    }
    
    /// <summary>
    /// Adds a new kayak to the gear catalog.
    /// </summary>
    public async Task<int> AddKayakAsync(
        CreateKayakDto dto,
        GearImageUploadDto? image = null,
        CancellationToken cancellationToken = default)
    {
        var kayak = new Kayak(
            dto.SerialNumber,
            dto.Name,
            dto.Description,
            dto.PurchasePrice,
            dto.Lifespan,
            dto.KayakType,
            dto.SeatingStyle,
            dto.NumSeats,
            dto.WeightCapacity,
            dto.Length);
        
        kayak.RecalculateDailyRate(_gearRateCalculator);
        
        return await SaveNewGearAsync(kayak, image, cancellationToken);
    }
    
    /// <summary>
    /// Adds a new tent to the gear catalog.
    /// </summary>
    public async Task<int> AddTentAsync(
        CreateTentDto dto,
        GearImageUploadDto? image = null,
        CancellationToken cancellationToken = default)
    {
        var tent = new Tent(
            dto.SerialNumber,
            dto.Name,
            dto.Description,
            dto.PurchasePrice,
            dto.Lifespan,
            dto.TentType,
            dto.SleepingCapacity,
            dto.Weight);
        
        tent.RecalculateDailyRate(_gearRateCalculator);
        
        return await SaveNewGearAsync(tent, image, cancellationToken);
    }
    
    /// <summary>
    /// Adds a new bike to the gear catalog.
    /// </summary>
    public async Task<int> AddBikeAsync(
        CreateBikeDto dto,
        GearImageUploadDto? image = null,
        CancellationToken cancellationToken = default)
    {
        var bike = new Bike(
            dto.SerialNumber,
            dto.Name,
            dto.Description,
            dto.PurchasePrice,
            dto.Lifespan,
            dto.BikeType,
            dto.AgeGroup,
            dto.Size);
        
        bike.RecalculateDailyRate(_gearRateCalculator);
        
        return await SaveNewGearAsync(bike, image, cancellationToken);
    }
    
    /// <summary>
    /// Saves a new gear item to the repository after checking for duplicate serial numbers.
    /// </summary>
    private async Task<int> SaveNewGearAsync(
        Gear gear,
        GearImageUploadDto? image,
        CancellationToken cancellationToken = default)
    {
        string? imagePath = null;
        
        bool exists = await _gearRepository.GearSerialNumberExistsAsync(
            gear.SerialNumber, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException(
                $"A gear item with serial number '{gear.SerialNumber}' already exists.");
        }

        if (image != null)
        {
            imagePath = await _gearImageStorage.SaveAsync(
                image.Content,
                image.Extension,
                cancellationToken);
            
            gear.UpdateImagePath(imagePath);
        }

        try
        {
            await _gearRepository.AddGearAsync(gear, cancellationToken);
            await _gearRepository.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            if (imagePath != null)
            {
                await _gearImageStorage.DeleteAsync(imagePath, CancellationToken.None);
            }
            throw;
        }
        
        
        return gear.Id;
    }
    
    /// <summary>
    /// Updates an existing gear item in the catalog.
    /// </summary>
    public async Task<bool> UpdateGearAsync(
        int id,
        UpdateGearDto dto,
        GearImageUploadDto? image = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        
        var gear = await _gearRepository.GetGearByIdAsync(id, cancellationToken);
        
        if (gear == null)
        {
           return false;
        }
        
        string? oldImagePath = gear.ImagePath;
        string? newImagePath = null;
        
        if (image != null)
        {
            newImagePath = await _gearImageStorage.SaveAsync(
                image.Content,
                image.Extension,
                cancellationToken);
        }

        try
        {
            gear.UpdateDetails(
                dto.Name,
                dto.Description,
                dto.PurchasePrice,
                dto.Lifespan);

            gear.RecalculateDailyRate(_gearRateCalculator);

            if (newImagePath != null)
            {
                gear.UpdateImagePath(newImagePath);
            }

            await _gearRepository.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            if (newImagePath != null)
            {
                await _gearImageStorage.DeleteAsync(newImagePath, CancellationToken.None);
            }
            throw;
        }
        
        if (newImagePath != null && oldImagePath != null)
        {
            await _gearImageStorage.DeleteAsync(oldImagePath, CancellationToken.None);
        }
        
        return true;
    }
    
    /// <summary>
    /// Deletes a gear item from the catalog by its ID.
    /// </summary>
    public async Task<bool> DeleteGearAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var gear = await _gearRepository.GetGearByIdAsync(id, cancellationToken);
        
        if (gear == null)
        {
            return false;
        }
        
        string? imagePath = gear.ImagePath;
        
        await _gearRepository.DeleteGearAsync(gear, cancellationToken);
        await _gearRepository.SaveChangesAsync(cancellationToken);

        if (imagePath != null)
        {
            await _gearImageStorage.DeleteAsync(imagePath, cancellationToken);
        }
        
        return true;
    }

    #endregion
    
    #region Helper Methods
    /// <summary>
    /// Maps a Gear entity to a GearDto for data transfer.
    /// </summary>
    private static GearDto MapToDto(Gear gear)
    {
        return gear switch
        {
            Kayak kayak => new KayakDto(
                kayak.Id,
                kayak.SerialNumber,
                kayak.Name,
                kayak.Description,
                kayak.ImagePath,
                kayak.DailyRate,
                kayak.Status,
                "Kayak",
                kayak.KayakType,
                kayak.SeatingStyle,
                kayak.NumSeats,
                kayak.WeightCapacity,
                kayak.Length),

            Tent tent => new TentDto(
                tent.Id,
                tent.SerialNumber,
                tent.Name,
                tent.Description,
                tent.ImagePath,
                tent.DailyRate,
                tent.Status,
                "Tent",
                tent.TentType,
                tent.SleepingCapacity,
                tent.Weight),

            Bike bike => new BikeDto(
                bike.Id,
                bike.SerialNumber,
                bike.Name,
                bike.Description,
                bike.ImagePath,
                bike.DailyRate,
                bike.Status,
                "Bike",
                bike.BikeType,
                bike.AgeGroup,
                bike.Size),

            _ => throw new InvalidOperationException(
                $"Unknown gear type: {gear.GetType().Name}")
        };
    }
    
    /// <summary>
    /// Maps a Gear entity to a GearManagementDto for data transfer.
    /// </summary>
    private static GearManagementDto MapToManagementDto(Gear gear)
    {
        var policy = gear.GetGearPolicy();
        
        return gear switch
        {
            Kayak kayak => new KayakManagementDto(
                kayak.Id,
                kayak.SerialNumber,
                kayak.Name,
                kayak.Description,
                kayak.ImagePath,
                kayak.PurchasePrice,
                kayak.Lifespan,
                kayak.UseCount,
                kayak.DailyRate,
                kayak.Status,
                "Kayak",
                policy.DepositAmount,
                policy.TargetProfitMargin,
                policy.MaintenanceThreshold,
                policy.EstimatedAnnualMaintenanceCosts,
                kayak.KayakType,
                kayak.SeatingStyle,
                kayak.NumSeats,
                kayak.WeightCapacity,
                kayak.Length),

            Tent tent => new TentManagementDto(
                tent.Id,
                tent.SerialNumber,
                tent.Name,
                tent.Description,
                tent.ImagePath,
                tent.PurchasePrice,
                tent.Lifespan,
                tent.UseCount,
                tent.DailyRate,
                tent.Status,
                "Tent",
                policy.DepositAmount,
                policy.TargetProfitMargin,
                policy.MaintenanceThreshold,
                policy.EstimatedAnnualMaintenanceCosts,
                tent.TentType,
                tent.SleepingCapacity,
                tent.Weight),

            Bike bike => new BikeManagementDto(
                bike.Id,
                bike.SerialNumber,
                bike.Name,
                bike.Description,
                bike.ImagePath,
                bike.PurchasePrice,
                bike.Lifespan,
                bike.UseCount,
                bike.DailyRate,
                bike.Status,
                "Bike",
                policy.DepositAmount,
                policy.TargetProfitMargin,
                policy.MaintenanceThreshold,
                policy.EstimatedAnnualMaintenanceCosts,
                bike.BikeType,
                bike.AgeGroup,
                bike.Size),

            _ => throw new InvalidOperationException(
                    $"Unknown gear type: {gear.GetType().Name}")
        };
    }
    
    #endregion
}