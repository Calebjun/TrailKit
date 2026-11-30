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
        private RentalPeriodRule _rule = null!;
        private Tent _tent = null!;
        private Bike _bike = null!;
        private Kayak _kayak = null!;

        [SetUp]
        public void SetUp()
        {
            _rule = new RentalPeriodRule();
            _tent = new Tent("T-1", "Dome Tent", null, 300m, 5, "Backpacking", 2, 4m);
            _bike = new Bike("B-1", "Trail Bike", null, 900m, 5, "Mountain", "Adult", "Medium");
            _kayak = new Kayak("K-1", "Sit-On-Top Kayak", null, 800m, 8, "Recreational", "Sit-on-top", 1, 250, 10m);
        }

        [Test]
        public void MaxRentalDays_Tent_Is14()
        {
            Assert.That(_rule.MaxRentalDays(_tent), Is.EqualTo(14));
        }

        [Test]
        public void MaxRentalDays_Bike_Is7()
        {
            Assert.That(_rule.MaxRentalDays(_bike), Is.EqualTo(7));
        }

        [Test]
        public void MaxRentalDays_Kayak_Is5()
        {
            Assert.That(_rule.MaxRentalDays(_kayak), Is.EqualTo(5));
        }

        [Test]
        public void IsWithinLimit_BikeSevenDays_ReturnsTrue()
        {
            Assert.That(_rule.IsWithinLimit(_bike, 7), Is.True);
        }

        [Test]
        public void IsWithinLimit_BikeEightDays_ReturnsFalse()
        {
            Assert.That(_rule.IsWithinLimit(_bike, 8), Is.False);
        }

        [Test]
        public void IsWithinLimit_ZeroDays_ReturnsFalse()
        {
            Assert.That(_rule.IsWithinLimit(_tent, 0), Is.False);
        }

        [Test]
        public void MaxRentalDays_NullGear_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _rule.MaxRentalDays(null!));
        }
    }
}
