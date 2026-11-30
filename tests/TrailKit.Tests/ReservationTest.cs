using System;
using System.Collections.Generic;
using System.Text;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;
// Author: Layan
// Purpose: Unit tests for the Reservation Entity(UC1).
namespace TrailKit.Tests
{
    /// <summary>
    /// cks the rules a reservation enforces: days, overlap, cancel and pickup.
    public class ReservationTest
    {
        private Reservation _reservation = null!;
        // Runs before EVERY test, so each test starts with a fresh reservation
        [SetUp]
        public void SetUp()
        {
            _reservation = new Reservation
            {
                GearId = 1,
                CustomerId = 1,
                PickupDate = new DateTime(2026, 12, 7),   // Monday
                ReturnDate = new DateTime(2026, 12, 9)    // Wednesday
            };
        }

        [Test]
        public void NewReservation_IsPending()
        {
            Assert.That(_reservation.Status, Is.EqualTo(ReservationStatus.Pending));
        }

        [Test]
        public void Days_MondayToWednesday_IsTwo()
        {
            Assert.That(_reservation.Days, Is.EqualTo(2));
        }

        [Test]
        public void Overlaps_SameDates_ReturnsTrue()
        {
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 7), new DateTime(2026, 12, 9));
            Assert.That(result, Is.True);
        }

        [Test]
        public void Overlaps_StartsOnReturnDay_ReturnsTrue()
        {
            // The return day is still blocked (no same-day turnover)
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 9), new DateTime(2026, 12, 11));
            Assert.That(result, Is.True);
        }

        [Test]
        public void Overlaps_DayAfterReturn_ReturnsFalse()
        {
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 10), new DateTime(2026, 12, 12));
            Assert.That(result, Is.False);
        }

        [Test]
        public void Overlaps_CancelledReservation_ReturnsFalse()
        {
            _reservation.Cancel();
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 7), new DateTime(2026, 12, 9));
            Assert.That(result, Is.False);
        }

        [Test]
        public void Cancel_Pending_BecomesCancelled()
        {
            _reservation.Cancel();
            Assert.That(_reservation.Status, Is.EqualTo(ReservationStatus.Cancelled));
        }

        [Test]
        public void Cancel_Twice_Throws()
        {
            _reservation.Cancel();
            Assert.Throws<InvalidOperationException>(() => _reservation.Cancel());
        }

        [Test]
        public void MarkFulfilled_Pending_BecomesFulfilled()
        {
            _reservation.MarkFulfilled();
            Assert.That(_reservation.Status, Is.EqualTo(ReservationStatus.Fulfilled));
        }

        [Test]
        public void MarkFulfilled_Cancelled_Throws()
        {
            _reservation.Cancel();
            Assert.Throws<InvalidOperationException>(() => _reservation.MarkFulfilled());
        }

        [Test]
        public void RentalPrice_Negative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _reservation.RentalPrice = -5m);
        }

        [Test]
        public void PickupDate_KeepsDateOnly()
        {
            _reservation.PickupDate = new DateTime(2026, 12, 7, 15, 30, 0);
            Assert.That(_reservation.PickupDate, Is.EqualTo(new DateTime(2026, 12, 7)));
        }
    }
}
