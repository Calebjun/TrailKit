// Author: Layan
// Purpose: Unit tests for RentalPeriodRule, the max rental days check (UC1 step 6).

using TrailKit.Application.Rules;
using TrailKit.Domain.Entities.GearTypes;

namespace TrailKit.Tests
{
    /// <summary>
    /// Checks the max rental days for each gear type.
    /// </summary>
    [TestFixture]
    public class RentalPeriodRuleTests
    {
        /// <summary>The rule under test.</summary>
        private RentalPeriodRule _rule = null!;
        /// <summary>A sample tent.</summary>
        private Tent _tent = null!;
        /// <summary>A sample bike.</summary>
        private Bike _bike = null!;
        /// <summary>A sample kayak.</summary>
        private Kayak _kayak = null!;

        /// <summary>Runs before every test, so each test starts fresh.</summary>
        [SetUp]
        public void SetUp()
        {
            _rule = new RentalPeriodRule();
            _tent = new Tent("T-1", "Dome Tent", null, 300m, 5, "Backpacking", 2, 4m);
            _bike = new Bike("B-1", "Trail Bike", null, 900m, 5, "Mountain", "Adult", "Medium");
            _kayak = new Kayak("K-1", "Sit-On-Top Kayak", null, 800m, 8, "Recreational", "Sit-on-top", 1, 250, 10m);
        }

        /// <summary>A tent can be rented for at most 14 days.</summary>
        [Test]
        public void MaxRentalDays_Tent_Is14()
        {
            Assert.That(_rule.MaxRentalDays(_tent), Is.EqualTo(14));
        }

        /// <summary>A bike can be rented for at most 7 days.</summary>
        [Test]
        public void MaxRentalDays_Bike_Is7()
        {
            Assert.That(_rule.MaxRentalDays(_bike), Is.EqualTo(7));
        }

        /// <summary>A kayak can be rented for at most 5 days.</summary>
        [Test]
        public void MaxRentalDays_Kayak_Is5()
        {
            Assert.That(_rule.MaxRentalDays(_kayak), Is.EqualTo(5));
        }

        /// <summary>7 days on a bike is allowed.</summary>
        [Test]
        public void IsWithinLimit_BikeSevenDays_ReturnsTrue()
        {
            Assert.That(_rule.IsWithinLimit(_bike, 7), Is.True);
        }

        /// <summary>8 days on a bike is too long.</summary>
        [Test]
        public void IsWithinLimit_BikeEightDays_ReturnsFalse()
        {
            Assert.That(_rule.IsWithinLimit(_bike, 8), Is.False);
        }

        /// <summary>0 days is never allowed.</summary>
        [Test]
        public void IsWithinLimit_ZeroDays_ReturnsFalse()
        {
            Assert.That(_rule.IsWithinLimit(_tent, 0), Is.False);
        }

        /// <summary>No gear (null) throws an error.</summary>
        [Test]
        public void MaxRentalDays_NullGear_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _rule.MaxRentalDays(null!));
        }
    }
}
