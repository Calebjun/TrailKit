// Author: Alison
// Purpose: The interface for the GearRepository, which manages gear items in the application.

using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Application.Dtos.GearDTOs;

namespace TrailKit.Application.Interfaces;

/// <summary>
/// The interface for the GearRepository, which manages gear items in the application.
/// To be implemented in the Infrastructure layer.
/// </summary>
public interface IGearRepository
{
    /// <summary>
    /// Retrieves all gear items from the repository.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A read-only list of all gear items.</returns>
    Task<IReadOnlyList<Gear>> GetAllGearAsync(
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Retrieves a gear item by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the gear item.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>The gear item if found; otherwise, null.</returns>
    Task<Gear?> GetGearByIdAsync(
        int id,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Searches for gear items based on the provided search criteria.
    /// </summary>
    /// <param name="search">The search criteria to filter gear items.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A read-only list of gear items matching the search criteria.</returns>
    Task<IReadOnlyList<Gear>> SearchGearAsync(
        GearSearchDto search,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Retrieves all available gear items from the repository.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A read-only list of available gear items.</returns>
    Task<IReadOnlyList<Gear>> GetAvailableGearAsync(
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Checks if a gear item with the specified serial number exists in the repository.
    /// </summary>
    /// <param name="serialNumber">The serial number of the gear item.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if a gear item with the specified serial number exists; otherwise, false.</returns>
    Task<bool> GearSerialNumberExistsAsync(
        string serialNumber,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Adds a new gear item to the repository.
    /// </summary>
    /// <param name="gear">The gear item to add.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddGearAsync(
        Gear gear,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Updates an existing gear item in the repository.
    /// </summary>
    /// <param name="gear">The gear item to update.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateGearAsync(
        Gear gear,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Deletes a gear item from the repository.
    /// </summary>
    /// <param name="gear">The gear item to delete.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteGearAsync(
        Gear gear,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Saves any changes made to the repository.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}