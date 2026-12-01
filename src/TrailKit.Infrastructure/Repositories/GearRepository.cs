// Author: Alison
// Purpose: The repository for gear items, which manages the data access for gear items in the application.

using Microsoft.EntityFrameworkCore;
using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;
using TrailKit.Infrastructure.Data;

namespace TrailKit.Infrastructure.Repositories;

public class GearRepository : IGearRepository
{
    private readonly TrailKitDbContext _context;

    public GearRepository(TrailKitDbContext context)
    {
        _context = context;
    }
    
    // <inheritdoc />
    public async Task<IReadOnlyList<Gear>> GetAllGearAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Gear
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    
    // <inheritdoc />
    public async Task<Gear?> GetGearByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Gear
            .FirstOrDefaultAsync(
                g => g.Id == id,
                cancellationToken);
    }
    
    // <inheritdoc />
    public async Task<IReadOnlyList<Gear>> SearchGearAsync(
        GearSearchDto search,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Gear> query = _context.Gear.AsNoTracking();
        
        // Search by term in name or description
        if (!string.IsNullOrWhiteSpace(search.SearchTerm))
        {
            string term = $"%{search.SearchTerm.Trim()}%";
            
            query = query.Where(g =>
                EF.Functions.Like(g.Name, term) ||
                EF.Functions.Like(g.Description, term));
        }
        
        // Filter by gear type
        if (!string.IsNullOrWhiteSpace(search.GearType))
        {
            switch (search.GearType.Trim().ToLowerInvariant())
            {
                case "kayak":
                    query = query.OfType<Kayak>();
                    break;
                case "tent":
                    query = query.OfType<Tent>();
                    break;
                case "bike":
                    query = query.OfType<Bike>();
                    break;
                default:
                    return Array.Empty<Gear>();
            }
        }
        
        // Filter by a specific gear subtype (e.g. Mountain Bike, Backpacking Tent, etc.)
        if (!string.IsNullOrWhiteSpace(search.GearSpecificType))
        {
            string specificType = search.GearSpecificType.Trim();

            switch (search.GearType.Trim().ToLowerInvariant())
            {
                case "kayak":
                    query = query.OfType<Kayak>().Where(k => k.KayakType.ToString() == specificType);
                    break;
                case "tent":
                    query = query.OfType<Tent>().Where(t => t.TentType.ToString() == specificType);
                    break;
                case "bike":
                    query = query.OfType<Bike>().Where(b => b.BikeType.ToString() == specificType);
                    break;
                default:
                    return Array.Empty<Gear>();
            }
        }

        // Filter by minimum daily rate
        if (search.MinDailyRate.HasValue)
        {
            query = query.Where(g => 
                g.DailyRate >= search.MinDailyRate.Value);
        }
        
        // Filter by maximum daily rate
        if (search.MaxDailyRate.HasValue)
        {
            query = query.Where(g => 
                g.DailyRate <= search.MaxDailyRate.Value);
        }
        
        return await query.ToListAsync(cancellationToken);
    }
    
    // <inheritdoc />
    public async Task<IReadOnlyList<Gear>> GetAvailableGearAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Gear
            .AsNoTracking()
            .Where(g => g.Status == GearStatus.Available)
            .ToListAsync(cancellationToken);
    }
    
    // <inheritdoc />
    public async Task<bool> GearSerialNumberExistsAsync(
        string serialNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Gear
            .AnyAsync(
                g => g.SerialNumber == serialNumber,
                cancellationToken);
    }
    
    // <inheritdoc />
    public async Task AddGearAsync(
        Gear gear,
        CancellationToken cancellationToken = default)
    {
        await _context.Gear.AddAsync(gear, cancellationToken);
    }
    
    // <inheritdoc />
    public Task DeleteGearAsync(
        Gear gear,
        CancellationToken cancellationToken = default)
    {
        _context.Gear.Remove(gear);
        return Task.CompletedTask;
    }
    
    // <inheritdoc />
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}