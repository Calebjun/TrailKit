// Author: Alison
// Purpose: To represent an abstract gear item available for rent.

using TrailKit.Domain.Enums;
using TrailKit.Domain.Policies.GearPolicies;
using TrailKit.Domain.Services;

namespace TrailKit.Domain.Entities.GearTypes;

/// <summary>
/// A single gear item available for rent in the catalog.
/// </summary>
public abstract class Gear
{
    #region Fields
    /// <summary>The database key set by SQL.</summary>
    private int _id;
    
    /// <summary>Internal serial number set by manufacturer.</summary>
    private string _serialNumber;
    
    /// <summary>The name of the gear item in the catalog.</summary>
    private string _name;
    
    /// <summary>Optional description of the gear item.</summary>
    private string? _description;
    
    /// <summary>Optional relative path to the image of the gear item.</summary>
    private string? _imagePath;
    
    /// <summary>The initial cost to purchase the gear item (for internal use) in Canadian dollars.</summary>
    private decimal _purchasePrice;

    /// <summary>The expected lifespan of the gear item in years (for internal use).</summary>
    private int _lifespan;

    /// <summary>The daily rental rate of the gear item in Canadian dollars.</summary>
    private decimal _dailyRate;
    
    /// <summary>The current status of the gear item. Defaults to "Available" when added to the catalog.</summary>
    private GearStatus _status;
    
    /// <summary>The amount of times this gear item has been rented out since its last maintenance.</summary>
    private int _useCount;
    #endregion
    
    #region Properties
    /// <summary>Gets/sets the database key.</summary>
    public int Id { get  => _id; private set => _id = value; }
    
    /// <summary>Gets/sets the internal serial number.</summary>
    public string SerialNumber { get => _serialNumber; private set => _serialNumber = value; }

    /// <summary>Gets/sets the optional relative path to the image of the gear item.</summary>
    public string? ImagePath { get => _imagePath; private set => _imagePath = value; }
    
    /// <summary>Gets/sets the name of the gear item in the catalog.</summary>
    public string Name { get => _name; private set => _name = value; }
    
    /// <summary>Gets/sets the optional description of the gear item.</summary>
    public string? Description { get => _description; private set => _description = value; }
    
    /// <summary>Gets/sets the initial purchase price of the gear item in Canadian dollars.</summary>
    public decimal PurchasePrice { get => _purchasePrice; private set => _purchasePrice = value; }
    
    /// <summary>Gets/sets the expected lifespan of the gear in years.</summary>
    public int Lifespan { get => _lifespan; private set => _lifespan = value; }
    
    /// <summary>Gets/sets the daily rental rate of the gear item in Canadian dollars.</summary>
    public decimal DailyRate { get => _dailyRate; private set => _dailyRate = value; }
    
    /// <summary>Gets/sets the current status of the gear item.</summary>
    public GearStatus Status { get => _status; private set => _status = value; }
    
    /// <summary>Gets/sets the amount of times the gear item has been rented out since its last maintenance.</summary>
    public int UseCount { get => _useCount; private set => _useCount = value; }
    #endregion
    
    
    #region Constructors
    /// <summary>
    /// Parent constructor to create a new gear item.
    /// </summary>
    /// <param name="serialNumber">Internal serial number.</param>
    /// <param name="name">Name of gear item.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="purchasePrice">Purchase price of gear in $CAD.</param>
    /// <param name="lifespan">Expected lifespan of gear in years.</param>
    protected Gear(string serialNumber, string name, string? description,
        decimal purchasePrice, int lifespan)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new ArgumentException("Serial number is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Gear name is required.");

        if (purchasePrice <= 0)
            throw new ArgumentException("Purchase price must be greater than 0.");

        if (lifespan <= 0)
            throw new ArgumentException("Lifespan must be greater than 0.");
        
        SerialNumber = serialNumber;
        Name = name;
        Description = description;
        PurchasePrice = purchasePrice;
        Lifespan = lifespan;

        Status = GearStatus.Available;
        UseCount = 0;
    }
    #endregion
    
    #region Methods
    /// <summary>
    /// Gets the charge and maintenance rules for the gear type.
    /// Used for calculating daily rate or gear maintenance.
    /// </summary>
    /// <returns>The Gear Policy containing target profit margin, deposit amount, maintenance threshold,
    /// and estimated annual maintenance costs.</returns>
    public abstract IGearPolicy GetGearPolicy();

    /// <summary>
    /// Calculates the daily rental rate of the gear item in Canadian dollars using the provided calculator.
    /// </summary>
    /// <param name="calculator">The gear rate calculator to use for calculating the daily rate.</param>
    public void RecalculateDailyRate(GearRateCalculator calculator)
    {
        DailyRate = calculator.CalculateDailyRate(this);
    }
    
    /// <summary>
    /// Updates the details of the gear item, including name, description, purchase price, and lifespan.
    /// </summary>
    /// <param name="name">The name of the gear item.</param>
    /// <param name="description">The description of the gear item.</param>
    /// <param name="purchasePrice">The purchase price of the gear item.</param>
    /// <param name="lifespan">The expected lifespan of the gear item in years.</param>
    public void UpdateDetails(string name, string? description, decimal purchasePrice, int lifespan)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Gear name is required.");
        
        if (purchasePrice <= 0)
            throw new ArgumentException("Purchase price must be greater than 0.");
        
        if (lifespan <= 0)
            throw new ArgumentException("Lifespan must be greater than 0.");
        
        Name = name;
        Description = description;
        PurchasePrice = purchasePrice;
        Lifespan = lifespan;
    }

    /// <summary>
    /// Changes the status of a gear item.
    /// </summary>
    /// <param name="status">The new status. Can be Available, Unavailable, UnderRepair, NeedsCleaning, or Retired.</param>
    public void UpdateStatus(GearStatus status)
    {
        if (!Enum.IsDefined(typeof(GearStatus), status))
            throw new ArgumentException("Invalid gear status.");
        
        Status = status;
    }
    
    /// <summary>
    /// Increments the use count of the gear item since its last maintenance by 1.
    /// </summary>
    public void IncrementUseCount()
    {
        UseCount++;
    }
    
    /// <summary>
    /// Resets the use count of the gear item to 0. To be used when maintenance is completed.
    /// </summary>
    public void ResetUseCount()
    {
        UseCount = 0;
    }
    
    /// <summary>
    /// Updates the relative path to the image of the gear item.
    /// </summary>
    public void UpdateImagePath(string? imagePath)
    {
        ImagePath = imagePath;
    }

    #endregion
}