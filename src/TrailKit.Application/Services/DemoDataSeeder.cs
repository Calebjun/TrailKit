// Author: Caleb
// Purpose: Fills an empty development database with the same demo gear, accounts and reservations on every computer.

using TrailKit.Application.Dtos;
using TrailKit.Application.Dtos.ReservationDTOs;
using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities.Customers;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;
using TrailKit.Domain.Services;

namespace TrailKit.Application.Services;

/// <summary>
/// Creates demo data the first time the app starts with an empty database.
/// Each teammate's SQLite file is local and not in git, so this is how everyone gets the same data.
/// Everything goes through the team's real services, so the demo data obeys the same rules as data typed into the app.
/// </summary>
public class DemoDataSeeder
{
    /// <summary>The password every demo account uses.</summary>
    public const string DemoPassword = "Password123";

    /// <summary>Gear data access (Alison).</summary>
    private readonly IGearRepository _gear;

    /// <summary>Customer data access (Utsah).</summary>
    private readonly ICustomerRepository _customers;

    /// <summary>Account creation with password hashing (Utsah).</summary>
    private readonly IAccountService _accounts;

    /// <summary>Reservation creation with all of its rules (Layan).</summary>
    private readonly IReservationService _reservations;

    /// <summary>Creates the seeder.</summary>
    /// <param name="gear">Gear data access.</param>
    /// <param name="customers">Customer data access.</param>
    /// <param name="accounts">Account creation.</param>
    /// <param name="reservations">Reservation creation.</param>
    public DemoDataSeeder(IGearRepository gear, ICustomerRepository customers, IAccountService accounts,
        IReservationService reservations)
    {
        _gear = gear;
        _customers = customers;
        _accounts = accounts;
        _reservations = reservations;
    }

    /// <summary>
    /// Adds the demo data, but only when there is no gear yet, so it never duplicates or overwrites anything.
    /// </summary>
    public async Task SeedAsync()
    {
        if ((await _gear.GetAllGearAsync()).Count > 0)
        {
            return;
        }

        // 1. Gear. Use counts are set so the Maintenance dashboard shows every alert level.
        var calculator = new GearRateCalculator();

        Tent domeTent = new("T-201", "2-Person Dome Tent", "Light backpacking tent.", 300m, 5, "Backpacking", 2, 4.5m);
        Tent cabinTent = new("T-202", "6-Person Cabin Tent", "Roomy family tent.", 550m, 6, "Cabin", 6, 11m);
        Kayak sitOnTop = new("K-101", "Sit-On-Top Kayak", "Stable recreational kayak.", 900m, 8, "Recreational", "Sit-on-top", 1, 300, 10m);
        Kayak touring = new("K-102", "Touring Kayak", "Fast kayak for longer trips.", 1400m, 10, "Touring", "Sit-inside", 1, 275, 14m);
        Bike trailBike = new("B-301", "Trail Mountain Bike", "Front-suspension trail bike.", 1200m, 6, "Mountain", "Adult", "M");
        Bike kidsBike = new("B-302", "Kids' Bike", "24-inch bike for ages 8 to 12.", 350m, 4, "Mountain", "Youth", "S");

        AddUses(sitOnTop, 8);     // 8 of 10: Approaching
        AddUses(trailBike, 8);    // 8 of 8: Due, so pickup is blocked

        foreach (Gear item in new Gear[] { domeTent, cabinTent, sitOnTop, touring, trailBike, kidsBike })
        {
            item.UpdateImagePath(ImageFor(item));
            item.RecalculateDailyRate(calculator);
            await _gear.AddGearAsync(item);
        }
        await _gear.SaveChangesAsync();

        // 2. Accounts. Standard customers, one staff member.
        Customer? sam = await EnsureAccountAsync("Sam Rivera", "sam@trailkit.com", UserRole.Customer);
        Customer? alex = await EnsureAccountAsync("Alex Chen", "alex@trailkit.com", UserRole.Customer);
        Customer? jordan = await EnsureAccountAsync("Jordan Lee", "jordan@trailkit.com", UserRole.Customer);
        await EnsureAccountAsync("Casey Staff", "staff@trailkit.com", UserRole.CounterStaff);

        // 3. Reservations for today, so the Pickup Desk has work on it.
        if (sam != null)
        {
            await ReserveAsync(sam.Id, domeTent.Id, 3);     // normal pickup and return
            await ReserveAsync(sam.Id, sitOnTop.Id, 2);     // shows the "approaching" badge
        }

        if (alex != null)
        {
            await ReserveAsync(alex.Id, trailBike.Id, 2);   // maintenance due: pickup blocked
        }

        if (jordan != null)
        {
            await ReserveAsync(jordan.Id, cabinTent.Id, 2);

            // Suspend Jordan after booking, so the desk shows a suspended customer's reservation.
            jordan.ApplyStanding(CustomerStanding.Suspended, "Unpaid charges from a previous rental");
            await _customers.UpdateAsync(jordan);
        }
    }

    /// <summary>
    /// Creates an account, or finds it when the email is already registered.
    /// </summary>
    /// <param name="name">Full name.</param>
    /// <param name="email">Login email.</param>
    /// <param name="role">Customer or staff role.</param>
    /// <returns>The account, or null when it could not be created.</returns>
    private async Task<Customer?> EnsureAccountAsync(string name, string email, UserRole role)
    {
        Customer? existing = await _customers.GetByEmailAsync(email);
        if (existing != null)
        {
            return existing;
        }

        var request = new RegistrationRequest
        {
            Name = name,
            Email = email,
            Phone = "905-555-0100",
            BirthDate = new DateTime(1998, 6, 15),
            Password = DemoPassword
        };

        ServiceResult<Customer> result = role == UserRole.Customer
            ? await _accounts.RegisterAsync(request)
            : await _accounts.CreateStaffAsync(request, role);

        return result.Success ? result.Value : null;
    }

    /// <summary>
    /// Books gear from today for the given number of days, through Layan's reservation rules.
    /// </summary>
    /// <param name="customerId">The customer booking.</param>
    /// <param name="gearId">The gear item.</param>
    /// <param name="days">How many days to book.</param>
    private async Task ReserveAsync(int customerId, int gearId, int days)
    {
        await _reservations.ReserveAsync(customerId, new ReservationInputDto
        {
            GearId = gearId,
            PickupDate = DateTime.Today,
            ReturnDate = DateTime.Today.AddDays(days)
        });
    }

    /// <summary>
    /// Picks the picture in wwwroot/images/gear for a gear item's type.
    /// </summary>
    /// <param name="gear">The gear item.</param>
    /// <returns>The image's web path, the same form GearImageStorage saves.</returns>
    private static string ImageFor(Gear gear) => $"/images/gear/{gear.SerialNumber.ToLowerInvariant()}.jpg";
    

    /// <summary>
    /// Adds uses to a gear item, as if it had been rented that many times.
    /// </summary>
    /// <param name="gear">The gear item.</param>
    /// <param name="uses">How many uses to add.</param>
    private static void AddUses(Gear gear, int uses)
    {
        for (int i = 0; i < uses; i++)
        {
            gear.IncrementUseCount();
        }
    }
}