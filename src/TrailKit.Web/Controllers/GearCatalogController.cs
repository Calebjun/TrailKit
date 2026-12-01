// Author: Alison
// Purpose: The controller to expose read operations for the gear catalog seen by customers.

using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Services;
using TrailKit.Web.Models.GearViewModels;

namespace TrailKit.Web.Controllers;

/// <summary>
/// The controller to expose read operations for the gear catalog seen by customers.
/// </summary>
public class GearCatalogController : Controller
{
    private readonly GearCatalogService _gearCatalogService;
    
    public GearCatalogController(GearCatalogService gearCatalogService)
    {
        _gearCatalogService = gearCatalogService;
    }
    
    /// <summary>
    /// Displays the gear catalog with optional search filters.
    /// i.e. GET: /GearCatalog
    /// </summary>
    /// <param name="search">The search criteria for filtering the gear catalog.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The view displaying the filtered gear catalog.</returns>
    public async Task<IActionResult> Index(
        GearSearchViewModel search,
        CancellationToken cancellationToken)
    {
        var searchDto = new GearSearchDto
        {
            SearchTerm = search.SearchTerm,
            GearType = search.GearType,
            GearSpecificType = search.GearSpecificType,
            Status = search.Status,
            MinDailyRate = search.MinDailyRate,
            MaxDailyRate = search.MaxDailyRate
        };

        var gear = await _gearCatalogService.SearchGearAsync(
            searchDto, cancellationToken);

        search.Results = gear;
        
        return View(search);
    }
    
    /// <summary>
    /// Displays the details of a specific gear item.
    /// i.e. GET: /GearCatalog/Details/[id]
    /// </summary>
    /// <param name="id">The ID of the gear item.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The view displaying the gear item details.</returns>
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var gear = await _gearCatalogService.GetGearByIdAsync(
            id, cancellationToken);
        
        if (gear is null)
        {
            return NotFound();
        }

        return View(gear);
    }
}