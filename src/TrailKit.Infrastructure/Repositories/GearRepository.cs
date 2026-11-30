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
    
    /// <summary>
    /// Retrieves all gear items from the repository.
    /// </summary>
    public async Task<IReadOnlyList<Gear>> GetAllGearAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Gear
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// Gets gear item by ID.
    /// </summary>
    public async Task<Gear?> GetGearByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Gear
            .FirstOrDefaultAsync(
                g => g.Id == id,
                cancellationToken);
    }
    
    /// <summary>
    /// Searches for gear items based on the provided search criteria.
    /// </summary>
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
        
        // Filter by status
        if (search.Status.HasValue)
        {
            query = query.Where(g => 
                g.Status == search.Status.Value);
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
}