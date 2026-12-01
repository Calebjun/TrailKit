// Author: Caleb
// Purpose: A stand-in for Utsah's CustomerService that records the charges RentalService posts.

using TrailKit.Application.Dtos;
using TrailKit.Application.Services;
using TrailKit.Domain.Enums;

namespace TrailKit.Tests.Fakes;

/// <summary>
/// Records charges and standing checks so tests can see what RentalService asked for.
/// </summary>
public class FakeCustomerService : ICustomerService
{
    /// <summary>Every charge posted: customer id, amount, reason and rental id.</summary>
    public List<(int CustomerId, decimal Amount, string Reason, int? RentalId)> Charges { get; } = new();

    /// <summary>The customers whose standing was re-checked.</summary>
    public List<int> StandingChecks { get; } = new();

    /// <inheritdoc />
    public Task<ServiceResult> AddChargeAsync(int customerId, decimal amount, string reason, int? rentalId)
    {
        Charges.Add((customerId, amount, reason, rentalId));
        return Task.FromResult(ServiceResult.Ok());
    }

    /// <inheritdoc />
    public Task<ServiceResult> ReevaluateStandingAsync(int customerId)
    {
        StandingChecks.Add(customerId);
        return Task.FromResult(ServiceResult.Ok());
    }

    /// <inheritdoc />
    public Task<ServiceResult<AccountSummaryDto>> GetAccountSummaryAsync(int customerId) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<IReadOnlyList<CustomerListItemDto>> GetCustomersAsync(CustomerStanding? standing, string? search) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<IReadOnlyList<ChargeDto>> GetChargesAsync(int customerId) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<ServiceResult<CustomerListItemDto>> RecordPaymentAsync(int customerId, int chargeId) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<ServiceResult<CustomerListItemDto>> WaiveChargeAsync(int customerId, int chargeId, string reason) => throw new NotImplementedException();

    /// <inheritdoc />
    public Task<ServiceResult> CanReserveAsync(int customerId) => throw new NotImplementedException();
}