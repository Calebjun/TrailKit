// Author: Caleb
// Purpose: An in-memory stand-in for Layan's ReservationRepository, for RentalService tests.

using TrailKit.Application.Interfaces;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;

namespace TrailKit.Tests.Fakes;

/// <summary>
/// Holds reservations in a list. Only the methods RentalService uses do real work.
/// </summary>
public class FakeReservationRepository : IReservationRepository
{
    /// <summary>The reservations.</summary>
    public List<Reservation> Items { get; } = new();

    /// <inheritdoc />
    public Reservation? GetReservation(int id) => Items.FirstOrDefault(r => r.Id == id);

    /// <inheritdoc />
    public IEnumerable<Reservation> GetReservationsForPickup(DateTime day)
        => Items.Where(r => r.Status == ReservationStatus.Pending && r.PickupDate <= day.Date).OrderBy(r => r.PickupDate).ToList();

    /// <inheritdoc />
    public IEnumerable<Reservation> GetReservationsForCustomer(int customerId) => throw new NotImplementedException();

    /// <inheritdoc />
    public IEnumerable<Reservation> GetPendingReservationsForGear(int gearId) => throw new NotImplementedException();

    /// <inheritdoc />
    public IEnumerable<Rental> GetActiveRentalsForGear(int gearId) => throw new NotImplementedException();

    /// <inheritdoc />
    public Reservation AddReservation(Reservation reservation) => throw new NotImplementedException();

    /// <inheritdoc />
    public Reservation UpdateReservation(Reservation reservation) => throw new NotImplementedException();
}