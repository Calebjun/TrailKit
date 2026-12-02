using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using TrailKit.Application.Rules;
using TrailKit.Application.Services;
using TrailKit.Domain.Entities.Customers;
using TrailKit.Infrastructure.Data;
using TrailKit.Infrastructure.Repositories;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Services;
using TrailKit.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure gear image storage
builder.Services.Configure<GearImageStorageOptions>(options =>
{
    options.StorageDirectory = Path.Combine(
        builder.Environment.ContentRootPath,
        "wwwroot",
        "images",
        "gear");
});

// Register image storage
builder.Services.AddScoped<IGearImageStorage, GearImageStorage>();

// ---- Database (Utsah): SQLite, connection string "TrailKitDb" in appsettings.json ----
// The file name comes from appsettings.json. The code places it in App_Data inside the web project,
// so it works the same in Visual Studio, on a Mac and under IIS.
string dataFolder = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataFolder);

var connection = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("TrailKitDb"));
connection.DataSource = Path.Combine(dataFolder, connection.DataSource);

builder.Services.AddDbContext<TrailKitDbContext>(options =>
    options.UseSqlite(connection.ToString()));

// ---- Utsah: UC4 Manage Customers + UC8 Create Account ----
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IPasswordHasher<Customer>, PasswordHasher<Customer>>();
builder.Services.AddScoped<IStandingEvaluator, StandingEvaluator>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IRentalQueryRepository, EfRentalQueryRepository>();

// ---- Teammates register their services below ----
// Alison: catalog service / repositories
builder.Services.AddScoped<IGearRepository, GearRepository>();
builder.Services.AddScoped<GearCatalogService>();
builder.Services.AddSingleton<GearRateCalculator>();

// Layan:  reservation service / repositories
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IReservationService, ReservationService>();
// Layan: UC1 max rental days rule (Tent 14, Bike 7, Kayak 5) used by ReservationService
builder.Services.AddScoped<RentalPeriodRule>();
// Layan: UC7 loyalty points (repository, money rules and service)
builder.Services.AddScoped<ILoyaltyRepository, LoyaltyRepository>();
builder.Services.AddScoped<LoyaltyCalculator>();
builder.Services.AddScoped<ILoyaltyService, LoyaltyService>();
// Caleb:  rental service / repositories
builder.Services.AddScoped<IRentalRepository, RentalRepository>();
builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
builder.Services.AddScoped<MaintenanceMonitor>();
builder.Services.AddScoped<IMaintenanceService, MaintenanceService>();
builder.Services.AddScoped<RentalChargeCalculator>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<DemoDataSeeder>();

// ---- Cookie login ----
builder.Services.AddAuthentication("Cookies").AddCookie("Cookies", options =>
{
    options.LoginPath = "/Customers/Login";
    options.AccessDeniedPath = "/Customers/AccessDenied";
});

var app = builder.Build();

// Create/upgrade the database and seed the first manager account.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TrailKitDbContext>();
    db.Database.Migrate();

    var accounts = scope.ServiceProvider.GetRequiredService<IAccountService>();
    await accounts.EnsureDefaultManagerAsync("manager@trailkit.com", "Manager123");

    await accounts.EnsureDefaultManagerAsync("manager@trailkit.com", "Manager123");

    // Demo data for development: same gear, accounts and reservations on every computer.
    if (app.Environment.IsDevelopment())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
        await seeder.SeedAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
