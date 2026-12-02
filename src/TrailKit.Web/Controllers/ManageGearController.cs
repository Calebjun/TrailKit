// Author: Alison
// Purpose: The controller to manage gear items used by management.

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Services;
using TrailKit.Web.Models.GearViewModels;

namespace TrailKit.Web.Controllers;

/// <summary>
/// The controller to manage gear items used by management.
/// </summary>
[Authorize(Roles = "Manager")]
public class ManageGearController : Controller
{
    private readonly GearCatalogService _gearCatalogService;
    private const long MaxImageSize = 5 * 1024 * 1024; // 5 MB
    
    public ManageGearController(GearCatalogService gearCatalogService)
    {
        _gearCatalogService = gearCatalogService;
    }
    
    /// <summary>
    /// GET: /ManageGear
    /// Displays the gear catalog for management with optional search filters.
    /// </summary>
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
    
    
    #region Create Gear Type Selection

    /// <summary>
    /// GET: /ManageGear/Create
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// POST: /ManageGear/Create
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateGearViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        return model.GearType switch
        {
            "Kayak" => RedirectToAction(nameof(CreateKayak)),
            "Tent" => RedirectToAction(nameof(CreateTent)),
            "Bike" => RedirectToAction(nameof(CreateBike)),
            _ => BadRequest("Invalid gear type selected.")
        };
    }
    
    #endregion
    
    #region Create Kayak
    /// <summary>
    /// GET: /ManageGear/CreateKayak
    /// </summary>
    [HttpGet]
    public IActionResult CreateKayak()
    {
        return View();
    }
    
    /// <summary>
    /// POST: /ManageGear/CreateKayak
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateKayak(
        CreateKayakViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        GearImageUploadDto? image = null;
        
        if (model.Image != null && model.Image.Length > 0)
        {
            if (model.Image.Length > MaxImageSize)
            {
                ModelState.AddModelError(string.Empty, "The image size exceeds the maximum allowed size of 5 MB.");
                return View(model);
            }

            image = new GearImageUploadDto(
                model.Image.OpenReadStream(),
                Path.GetExtension(model.Image.FileName));
        }

        var dto = new CreateKayakDto
        {
            SerialNumber = model.SerialNumber,
            Name = model.Name,
            Description = model.Description,
            PurchasePrice = model.PurchasePrice,
            Lifespan = model.Lifespan,
            KayakType = model.KayakType,
            SeatingStyle = model.SeatingStyle,
            NumSeats = model.NumSeats,
            WeightCapacity = model.WeightCapacity,
            Length = model.Length
        };

        try
        {
            await _gearCatalogService.AddKayakAsync(
                dto, image, cancellationToken);
            
            TempData["SuccessMessage"] = "Kayak added successfully!";
            
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            image?.Content.Dispose();
            return View(model);
        }
    }
    #endregion
    
    #region Create Tent
    
    /// <summary>
    /// GET: /ManageGear/CreateTent
    /// </summary>
    [HttpGet]
    public IActionResult CreateTent()
    {
        return View();
    }

    /// <summary>
    /// POST: /ManageGear/CreateTent
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTent(
        CreateTentViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        GearImageUploadDto? image = null;
        
        if (model.Image != null && model.Image.Length > 0)
        {
            if (model.Image.Length > MaxImageSize)
            {
                ModelState.AddModelError(string.Empty, "The image size exceeds the maximum allowed size of 5 MB.");
                return View(model);
            }

            image = new GearImageUploadDto(
                model.Image.OpenReadStream(),
                Path.GetExtension(model.Image.FileName));
        }
        
        var dto = new CreateTentDto
        {
            SerialNumber = model.SerialNumber,
            Name = model.Name,
            Description = model.Description,
            PurchasePrice = model.PurchasePrice,
            Lifespan = model.Lifespan,
            TentType = model.TentType,
            SleepingCapacity = model.SleepingCapacity,
            Weight = model.Weight
        };

        try
        {
            await _gearCatalogService.AddTentAsync(
                dto, image, cancellationToken);
            
            TempData["SuccessMessage"] = "Tent added successfully!";
            
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            image?.Content.Dispose();
            return View(model);
        }
    }
    #endregion
    
    #region Create Bike

    /// <summary>
    /// GET: /ManageGear/CreateBike
    /// </summary>
    [HttpGet]
    public IActionResult CreateBike()
    {
        return View();
    }
    
    /// <summary>
    /// POST: /ManageGear/CreateBike
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBike(
        CreateBikeViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        GearImageUploadDto? image = null;
        
        if (model.Image != null && model.Image.Length > 0)
        {
            if (model.Image.Length > MaxImageSize)
            {
                ModelState.AddModelError(string.Empty, "The image size exceeds the maximum allowed size of 5 MB.");
                return View(model);
            }

            image = new GearImageUploadDto(
                model.Image.OpenReadStream(),
                Path.GetExtension(model.Image.FileName));
        }

        var dto = new CreateBikeDto
        {
            SerialNumber = model.SerialNumber,
            Name = model.Name,
            Description = model.Description,
            PurchasePrice = model.PurchasePrice,
            Lifespan = model.Lifespan,
            BikeType = model.BikeType,
            AgeGroup = model.AgeGroup,
            Size = model.Size
        };

        try
        {
            await _gearCatalogService.AddBikeAsync(
                dto, image, cancellationToken);
            
            TempData["SuccessMessage"] = "Bike added successfully!";
            
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            image?.Content.Dispose();
            return View(model);
        }
    }
    #endregion
    
    #region Gear Details for Management
    
    /// <summary>
    /// GET: /ManageGear/Details/[id]
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(
        int id, CancellationToken cancellationToken)
    {
        var gear = await _gearCatalogService.GetGearForManagementByIdAsync(
            id, cancellationToken);

        if (gear is null)
        {
            return NotFound();
        }
        
        return View(gear);
    }
    
    #endregion
    
    #region Edit Gear
    
    /// <summary>
    /// GET: /ManageGear/Edit/[id]
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(
        int id, CancellationToken cancellationToken)
    {
        var gear = await _gearCatalogService.GetGearForManagementByIdAsync(
            id, cancellationToken);
        
        if (gear == null)
        {
            return NotFound();
        }
        
        var model = new UpdateGearViewModel
        {
            Id = gear.Id,
            Name = gear.Name,
            Description = gear.Description,
            PurchasePrice = gear.PurchasePrice,
            Lifespan = gear.Lifespan
        };
        
        return View(model);
    }

    /// <summary>
    /// POST: /ManageGear/Edit/[id]
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdateGearViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        GearImageUploadDto? image = null;
        
        if (model.Image != null && model.Image.Length > 0)
        {
            if (model.Image.Length > MaxImageSize)
            {
                ModelState.AddModelError(string.Empty, "The image size exceeds the maximum allowed size of 5 MB.");
                return View(model);
            }
            image = new GearImageUploadDto(
                model.Image.OpenReadStream(),
                Path.GetExtension(model.Image.FileName));
        }

        var dto = new UpdateGearDto
        {
            Name = model.Name,
            Description = model.Description,
            PurchasePrice = model.PurchasePrice,
            Lifespan = model.Lifespan
        };

        try
        {
            bool updated = await _gearCatalogService.UpdateGearAsync(
                id, dto, image, cancellationToken);

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Gear updated successfully!";

            return RedirectToAction(nameof(Index));
        }
        finally
        {
            image?.Content.Dispose();
        }
    }
    #endregion
    
    #region Delete Gear
    
    /// <summary>
    /// GET: /ManageGear/Delete/[id]
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Delete(
        int id, CancellationToken cancellationToken)
    {
        var gear = await _gearCatalogService.GetGearForManagementByIdAsync(
            id, cancellationToken);
        
        if (gear == null)
        {
            return NotFound();
        }
        
        return View(gear);
    }
    
    /// <summary>
    /// POST: /ManageGear/Delete/[id]
    /// </summary>
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id, CancellationToken cancellationToken)
    {
        bool deleted = await _gearCatalogService.DeleteGearAsync(
            id, cancellationToken);
        
        if (!deleted)
        {
            return NotFound();
        }
        
        TempData["SuccessMessage"] = "Gear deleted successfully!";
        
        return RedirectToAction(nameof(Index));
    }
    
    #endregion
}