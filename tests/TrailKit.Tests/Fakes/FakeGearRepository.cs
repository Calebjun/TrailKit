// Author: Caleb
// Purpose: An in-memory stand-in for Alison's GearRepository, for RentalService tests.

using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities.GearTypes;

namespace TrailKit.Tests.Fakes;

/// <summary>
/// Holds gear in a list. Only the methods RentalService uses do real work.
/// </summary>
public class FakeGearRepository : IGearRepository
{
    /// <summary>The gear items.</summary>
    public List<Gear> Items { get; } = new();

    /// <inheritdoc />
    public Task<Gear?> GetGearByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Items.FirstOrDefault(g => g.Id == id));

    /// <inheritdoc />
    public Task<IReadOnlyList<Gear>> GetAllGearAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Gear>>(Items.ToList());

    /// <inheritdoc />
    public Task<IReadOnlyList<Gear>> GetAvailableGearAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<IReadOnlyList<Gear>> SearchGearAsync(GearSearchDto search, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<bool> GearSerialNumberExistsAsync(string serialNumber, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    /// <inheritdoc />
    public Task AddGearAsync(Gear gear, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    /// <inheritdoc />
    public Task DeleteGearAsync(Gear gear, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}