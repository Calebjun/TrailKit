// Author: Layan
// Purpose: Unit tests for the Reservation entity (UC1).

using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;

namespace TrailKit.Tests
{
    /// <summary>
    /// Checks the rules a reservation enforces: days, overlap, cancel and pickup.
    /// </summary>
    [TestFixture]
    public class ReservationTest
    {
        /// <summary>The reservation under test: Monday Dec 7 to Wednesday Dec 9.</summary>
        private Reservation _reservation = null!;
        /// <summary>Runs before every test, so each test starts fresh.</summary>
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

        /// <summary>A new reservation starts as Pending.</summary>
        [Test]
        public void NewReservation_IsPending()
        {
            Assert.That(_reservation.Status, Is.EqualTo(ReservationStatus.Pending));
        }

        /// <summary>Monday to Wednesday is 2 rental days.</summary>
        [Test]
        public void Days_MondayToWednesday_IsTwo()
        {
            Assert.That(_reservation.Days, Is.EqualTo(2));
        }

        /// <summary>The same dates overlap.</summary>
        [Test]
        public void Overlaps_SameDates_ReturnsTrue()
        {
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 7), new DateTime(2026, 12, 9));
            Assert.That(result, Is.True);
        }

        /// <summary>Starting on the return day still overlaps (no same-day turnover).</summary>
        [Test]
        public void Overlaps_StartsOnReturnDay_ReturnsTrue()
        {
            // The return day is still blocked (no same-day turnover)
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 9), new DateTime(2026, 12, 11));
            Assert.That(result, Is.True);
        }

        /// <summary>Starting the day after the return day does not overlap.</summary>
        [Test]
        public void Overlaps_DayAfterReturn_ReturnsFalse()
        {
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 10), new DateTime(2026, 12, 12));
            Assert.That(result, Is.False);
        }

        /// <summary>A cancelled reservation never blocks dates.</summary>
        [Test]
        public void Overlaps_CancelledReservation_ReturnsFalse()
        {
            _reservation.Cancel();
            bool result = _reservation.Overlaps(new DateTime(2026, 12, 7), new DateTime(2026, 12, 9));
            Assert.That(result, Is.False);
        }

        /// <summary>Cancelling a Pending reservation makes it Cancelled.</summary>
        [Test]
        public void Cancel_Pending_BecomesCancelled()
        {
            _reservation.Cancel();
            Assert.That(_reservation.Status, Is.EqualTo(ReservationStatus.Cancelled));
        }

        /// <summary>A reservation can only be cancelled once.</summary>
        [Test]
        public void Cancel_Twice_Throws()
        {
            _reservation.Cancel();
            Assert.Throws<InvalidOperationException>(() => _reservation.Cancel());
        }

        /// <summary>Picking up a Pending reservation makes it Fulfilled.</summary>
        [Test]
        public void MarkFulfilled_Pending_BecomesFulfilled()
        {
            _reservation.MarkFulfilled();
            Assert.That(_reservation.Status, Is.EqualTo(ReservationStatus.Fulfilled));
        }

        /// <summary>A cancelled reservation cannot be picked up.</summary>
        [Test]
        public void MarkFulfilled_Cancelled_Throws()
        {
            _reservation.Cancel();
            Assert.Throws<InvalidOperationException>(() => _reservation.MarkFulfilled());
        }

        /// <summary>A negative rental price is not allowed.</summary>
        [Test]
        public void RentalPrice_Negative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _reservation.RentalPrice = -5m);
        }

        /// <summary>The pickup date keeps only the date, not the time.</summary>
        [Test]
        public void PickupDate_KeepsDateOnly()
        {
            _reservation.PickupDate = new DateTime(2026, 12, 7, 15, 30, 0);
            Assert.That(_reservation.PickupDate, Is.EqualTo(new DateTime(2026, 12, 7)));
        }
    }
}
