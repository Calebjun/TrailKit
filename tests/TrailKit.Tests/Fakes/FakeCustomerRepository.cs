// Author: Caleb
// Purpose: An in-memory stand-in for Utsah's CustomerRepository, for RentalService tests.

using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities.Customers;
using TrailKit.Domain.Enums;

namespace TrailKit.Tests.Fakes;

/// <summary>
/// Holds customers in a list. Only the methods RentalService uses do real work.
/// </summary>
public class FakeCustomerRepository : ICustomerRepository
{
    /// <summary>The customers.</summary>
    public List<Customer> Items { get; } = new();

    /// <inheritdoc />
    public Task<Customer?> GetByIdAsync(int id) => Task.FromResult(Items.FirstOrDefault(c => c.Id == id));

    /// <inheritdoc />
    public Task<Customer?> GetWithChargesAsync(int id) => GetByIdAsync(id);

    /// <inheritdoc />
    public Task<Customer?> GetByEmailAsync(string email) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<bool> EmailExistsAsync(string email) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<IReadOnlyList<Customer>> SearchAsync(CustomerStanding? standing, string? search) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<int> CountByRoleAsync(UserRole role) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task AddAsync(Customer customer) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task UpdateAsync(Customer customer) => Task.CompletedTask;
}