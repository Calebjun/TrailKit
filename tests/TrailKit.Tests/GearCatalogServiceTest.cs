// Author: Alison
// Purpose: Tests for GearCatalogService using a real in-memory database and temporary image storage.

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TrailKit.Application.Dtos.GearDTOs;
using TrailKit.Application.Services;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Services;
using TrailKit.Infrastructure.Data;
using TrailKit.Infrastructure.Repositories;
using TrailKit.Infrastructure.Storage;

namespace TrailKit.Tests;

[TestFixture]
public class GearCatalogServiceTest
{
    private SqliteConnection _connection = null!;
    private TrailKitDbContext _context = null!;
    private string _tempImageDirectory = null!;
    private GearCatalogService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TrailKitDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new TrailKitDbContext(options);
        _context.Database.EnsureCreated();

        _tempImageDirectory = Path.Combine(Path.GetTempPath(), $"trailkit-gear-tests-{Guid.NewGuid():N}");

        var repo = new GearRepository(_context);
        var imageStorage = new GearImageStorage(Options.Create(new GearImageStorageOptions
        {
            StorageDirectory = _tempImageDirectory
        }));

        _service = new GearCatalogService(repo, new GearRateCalculator(), imageStorage);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Dispose();

        if (Directory.Exists(_tempImageDirectory))
        {
            Directory.Delete(_tempImageDirectory, recursive: true);
        }
    }

    [Test]
    public async Task AddBikeAsync_UsingRealRepository_PersistsBike()
    {
        int id = await _service.AddBikeAsync(CreateBikeDto("BIKE-REAL-001"));

        Gear? saved = await _context.Gear.SingleOrDefaultAsync(g => g.Id == id);

        Assert.That(id, Is.GreaterThan(0));
        Assert.That(saved, Is.Not.Null);
        Assert.That(saved!.SerialNumber, Is.EqualTo("BIKE-REAL-001"));
    }

    [Test]
    public async Task SearchGearAsync_UsingRealRepository_FiltersByType()
    {
        await _service.AddBikeAsync(CreateBikeDto("BIKE-REAL-002"));
        await _service.AddTentAsync(CreateTentDto("TENT-REAL-001"));

        IReadOnlyList<GearDto> bikes = await _service.SearchGearAsync(new GearSearchDto
        {
            GearType = "Bike"
        });

        Assert.That(bikes.Count, Is.EqualTo(1));
        Assert.That(bikes.Single(), Is.TypeOf<BikeDto>());
    }

    [Test]
    public async Task UpdateGearAsync_UsingRealRepository_UpdatesValues()
    {
        int id = await _service.AddBikeAsync(CreateBikeDto("BIKE-REAL-003"));

        bool updated = await _service.UpdateGearAsync(id, new UpdateGearDto
        {
            Name = "Updated Real Bike",
            Description = "Updated description",
            PurchasePrice = 1200m,
            Lifespan = 6
        });

        var persisted = await _context.Gear.SingleAsync(g => g.Id == id);

        Assert.That(updated, Is.True);
        Assert.That(persisted.Name, Is.EqualTo("Updated Real Bike"));
        Assert.That(persisted.Description, Is.EqualTo("Updated description"));
    }

    [Test]
    public async Task DeleteGearAsync_UsingRealRepository_RemovesRecordAndImageFile()
    {
        await using var uploadStream = new MemoryStream([1, 2, 3, 4]);
        int id = await _service.AddTentAsync(
            CreateTentDto("TENT-REAL-002"),
            new GearImageUploadDto(uploadStream, ".png"));

        string imagePath = (await _context.Gear.SingleAsync(g => g.Id == id)).ImagePath!;
        string imageFile = Path.Combine(_tempImageDirectory, Path.GetFileName(imagePath));
        Assert.That(File.Exists(imageFile), Is.True);

        bool deleted = await _service.DeleteGearAsync(id);

        Assert.That(deleted, Is.True);
        Assert.That(await _context.Gear.AnyAsync(g => g.Id == id), Is.False);
        Assert.That(File.Exists(imageFile), Is.False);
    }

    private static CreateBikeDto CreateBikeDto(string serialNumber)
    {
        return new CreateBikeDto
        {
            SerialNumber = serialNumber,
            Name = "Real Repo Bike",
            Description = "Bike for test",
            PurchasePrice = 900m,
            Lifespan = 5,
            BikeType = "Mountain",
            AgeGroup = "Adult",
            Size = "M"
        };
    }

    private static CreateTentDto CreateTentDto(string serialNumber)
    {
        return new CreateTentDto
        {
            SerialNumber = serialNumber,
            Name = "Real Repo Tent",
            Description = "Tent for test",
            PurchasePrice = 600m,
            Lifespan = 5,
            TentType = "Backpacking",
            SleepingCapacity = 2,
            Weight = 4.8m
        };
    }
}


