using TrailKit.Domain.Entities.Customers;
using TrailKit.Domain.Enums;

namespace TrailKit.Application.Interfaces;

/// <summary>
/// Author: Utsah Tamang
/// Description: Contract for the customer queries UC4 and UC8 need.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>Gets one customer by key, without charges.</summary>
    Task<Customer?> GetByIdAsync(int id);

    /// <summary>Finds a customer by email (case-insensitive).</summary>
    Task<Customer?> GetByEmailAsync(string email);

    /// <summary>Checks whether an email is already registered.</summary>
    Task<bool> EmailExistsAsync(string email);

    /// <summary>Loads a customer together with all charges.</summary>
    Task<Customer?> GetWithChargesAsync(int id);

    /// <summary>Lists customers, optionally filtered by standing and a name/email search.</summary>
    Task<IReadOnlyList<Customer>> SearchAsync(CustomerStanding? standing, string? search);

    /// <summary>Counts how many accounts hold a role (used to seed the first manager).</summary>
    Task<int> CountByRoleAsync(UserRole role);

    /// <summary>Adds a new customer and saves.</summary>
    Task AddAsync(Customer customer);

    /// <summary>Saves changes to a customer (and any new or changed charges).</summary>
    Task UpdateAsync(Customer customer);
}