using Microsoft.EntityFrameworkCore;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Entities.Customers;
using TrailKit.Domain.Entities.GearTypes;
using TrailKit.Domain.Enums;

namespace TrailKit.Infrastructure.Data;

/// <summary>
/// Author: Utsah Tamang
/// Description: EF Core context for the whole application. Holds the DbSets and the Fluent API
/// mapping. Teammates add their own DbSet lines and Fluent API configuration where marked.
/// </summary>
public class TrailKitDbContext : DbContext
{
    /// <summary>Creates the context with options supplied by dependency injection.</summary>
    /// <param name="options">EF Core options (SQL Server connection).</param>
    public TrailKitDbContext(DbContextOptions<TrailKitDbContext> options) : base(options)
    {
    }

    /// <summary>All accounts (customers, staff, managers).</summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>All charges.</summary>
    public DbSet<Charge> Charges => Set<Charge>();

    // ---- Caleb: UC3 Pick Up and Return Gear + UC5 Track Maintenance ----

    /// <summary>All rentals, active and returned.</summary>
    public DbSet<Rental> Rentals => Set<Rental>();

    /// <summary>The deposit held on each rental.</summary>
    public DbSet<DepositHold> DepositHolds => Set<DepositHold>();

    /// <summary>All maintenance work logged on gear.</summary>
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();

    // ---- Layan: UC1 Reserve Gear ----

    /// <summary>All reservations: Pending, Fulfilled and Cancelled.</summary>
    public DbSet<Reservation> Reservations => Set<Reservation>();

    // ---- Layan: UC7 Loyalty Points ----

    /// <summary>One loyalty account per customer: balance, held points and lifetime points.</summary>
    public DbSet<LoyaltyAccount> LoyaltyAccounts => Set<LoyaltyAccount>();

    /// <summary>Stores decimals as SQLite REAL so queries can sum, sort and compare money.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HaveConversion<double>();
    }
    
    /// ---- Alison: UC2 Gear Catalog ----
    
    /// <summary>All gear items, including kayaks, tents, and bikes.</summary>
    public DbSet<Gear> Gear => Set<Gear>();

    /// <summary>Configures tables, keys, indexes and relationships.</summary>
    /// <param name="modelBuilder">The EF Core model builder.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(c => c.Id);

            // One table for all customer types, told apart by a discriminator column.
            entity.HasDiscriminator<string>("CustomerType")
                  .HasValue<StandardCustomer>("Standard")
                  .HasValue<MemberCustomer>("Member");

            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(c => c.Email).IsUnique();
            entity.Property(c => c.Phone).HasMaxLength(30);
            entity.Property(c => c.PasswordHash).IsRequired();
            entity.Property(c => c.Role).HasConversion<string>().HasMaxLength(20);
            entity.Property(c => c.Standing).HasConversion<string>().HasMaxLength(20);
            entity.Property(c => c.SuspensionReason).HasMaxLength(200);

            entity.HasMany(c => c.Charges)
                  .WithOne(ch => ch.Customer)
                  .HasForeignKey(ch => ch.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Charge>(entity =>
        {
            entity.ToTable("Charges");
            entity.HasKey(ch => ch.Id);
            entity.Property(ch => ch.Amount).HasPrecision(18, 2);
            entity.Property(ch => ch.Reason).IsRequired().HasMaxLength(200);
            entity.Property(ch => ch.WaivedReason).HasMaxLength(200);
        });

        // ---- Caleb: UC3 Pick Up and Return Gear + UC5 Track Maintenance ----

        modelBuilder.Entity<Rental>(entity =>
        {
            entity.ToTable("Rentals");
            entity.HasKey(r => r.Id);

            // Store the condition as text ("Good", "Worn", "Damaged") so the table is readable.
            entity.Property(r => r.Condition).HasConversion<string>().HasMaxLength(20);

            // Every rental belongs to one customer. Restrict stops a customer with rental history from being deleted.
            entity.HasOne<Customer>()
                  .WithMany()
                  .HasForeignKey(r => r.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Speeds up "is this item out right now?" lookups at pickup.
            entity.HasIndex(r => new { r.GearId, r.ReturnedOn });
            entity.HasOne<Gear>().WithMany().HasForeignKey(r => r.GearId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DepositHold>(entity =>
        {
            entity.ToTable("DepositHolds");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.State).HasConversion<string>().HasMaxLength(20);

            // One deposit per rental. Deleting a rental deletes its deposit.
            entity.HasOne<Rental>()
                  .WithOne()
                  .HasForeignKey<DepositHold>(d => d.RentalId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.ToTable("MaintenanceRecords");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.WorkDone).IsRequired().HasMaxLength(500);
            entity.HasIndex(m => m.GearId);
            entity.HasOne<Gear>().WithMany().HasForeignKey(m => m.GearId).OnDelete(DeleteBehavior.Restrict);
        });

        // Charges raised at return point back to the rental that caused them.
        // SetNull keeps the charge if the rental is ever removed.
        modelBuilder.Entity<Charge>()
                    .HasOne<Rental>()
                    .WithMany()
                    .HasForeignKey(ch => ch.RentalId)
                    .OnDelete(DeleteBehavior.SetNull);

        // ---- Layan: UC1 Reserve Gear ----

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservations");
            entity.HasKey(r => r.Id);

            // Store the status as text ("Pending") so the table is easy to read.
            entity.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            // Every reservation belongs to one customer. Restrict stops a customer with reservations from being deleted.
            entity.HasOne<Customer>()
                  .WithMany()
                  .HasForeignKey(r => r.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Speeds up the calendar and the overlap check.
            entity.HasIndex(r => new { r.GearId, r.Status });
        });

        // A rental made at pickup points back to the reservation it fulfills.
        modelBuilder.Entity<Rental>()
                    .HasOne<Reservation>()
                    .WithMany()
                    .HasForeignKey(r => r.ReservationId)
                    .OnDelete(DeleteBehavior.SetNull);

        // ---- Layan: UC7 Loyalty Points ----

        modelBuilder.Entity<LoyaltyAccount>(entity =>
        {
            entity.ToTable("LoyaltyAccounts");
            entity.HasKey(a => a.Id);

            // One account per customer
            entity.HasIndex(a => a.CustomerId).IsUnique();

            // Every account belongs to one customer
            entity.HasOne<Customer>()
                  .WithMany()
                  .HasForeignKey(a => a.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Tier and PointsToNextTier are calculated, not stored
            entity.Ignore(a => a.Tier);
            entity.Ignore(a => a.PointsToNextTier);
        });
        
        // ---- Alison: UC2 Gear Catalog ----
        
        // Gear configuration
        modelBuilder.Entity<Gear>(entity =>
        {
            entity.ToTable("Gear");
            entity.HasKey(g => g.Id);

            // One table for all gear types, told apart by a discriminator column
            entity.HasDiscriminator<string>("GearType")
                  .HasValue<Kayak>("Kayak")
                  .HasValue<Tent>("Tent")
                  .HasValue<Bike>("Bike");
            
            entity.Property(g=> g.SerialNumber).IsRequired().HasMaxLength(50);
            entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
            entity.Property(g => g.Description).HasMaxLength(500);
            entity.Property(g => g.ImagePath).HasMaxLength(200);
            entity.Property(g => g.PurchasePrice).IsRequired().HasPrecision(18, 2);
            entity.Property(g=> g.Lifespan).IsRequired();
            entity.Property(g => g.DailyRate).IsRequired().HasPrecision(18, 2);
            entity.Property(g => g.Status).IsRequired().HasConversion<string>();
            entity.Property(g=> g.UseCount).IsRequired();
        });
        
        // Kayak configuration
        modelBuilder.Entity<Kayak>(entity =>
        {
            entity.Property(k => k.KayakType).IsRequired().HasMaxLength(50);
            entity.Property(k => k.SeatingStyle).IsRequired().HasMaxLength(50);
            entity.Property(k => k.NumSeats).IsRequired();
            entity.Property(k => k.WeightCapacity).IsRequired();
            entity.Property(k => k.Length).IsRequired().HasPrecision(18, 2);
        });
        
        // Tent configuration
        modelBuilder.Entity<Tent>(entity =>
        {
            entity.Property(t => t.TentType).IsRequired().HasMaxLength(50);
            entity.Property(t => t.SleepingCapacity).IsRequired();
            entity.Property(t => t.Weight).IsRequired().HasPrecision(18, 2);
        });
        
        // Bike configuration
        modelBuilder.Entity<Bike>(entity =>
        {
            entity.Property(b => b.BikeType).IsRequired().HasMaxLength(50);
            entity.Property(b => b.AgeGroup).IsRequired().HasMaxLength(50);
            entity.Property(b => b.Size).IsRequired().HasMaxLength(50);
        });

    }
}
