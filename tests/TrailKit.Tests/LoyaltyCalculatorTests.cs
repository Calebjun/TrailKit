using System;
using System.Collections.Generic;
using System.Text;
using TrailKit.Application.Rules;

// Author: Layan
// Purpose: Unit tests for LoyaltyCalculator: points earned, discount and the most points usable (UC7).

namespace TrailKit.Tests
{
    /// <summary>
    /// Checks the loyalty money rules.
    /// </summary>
    [TestFixture]
    public class LoyaltyCalculatorTests
    {
        private LoyaltyCalculator _calculator = null!;

        [SetUp]
        public void SetUp()
        {
            _calculator = new LoyaltyCalculator();
        }

        // ---- Points earned ----

        [Test]
        public void PointsEarned_OnTime_OnePointPerWholeDollar()
        {
            Assert.That(_calculator.PointsEarned(90.75m, true), Is.EqualTo(90));
        }

        [Test]
        public void PointsEarned_Late_IsZero()
        {
            Assert.That(_calculator.PointsEarned(90m, false), Is.EqualTo(0));
        }

        [Test]
        public void PointsEarned_NoFees_IsZero()
        {
            Assert.That(_calculator.PointsEarned(0m, true), Is.EqualTo(0));
        }

        // ---- Discount ----

        [Test]
        public void DiscountFor_400Points_Is20Dollars()
        {
            Assert.That(_calculator.DiscountFor(400), Is.EqualTo(20m));
        }

        [Test]
        public void DiscountFor_ZeroPoints_IsZero()
        {
            Assert.That(_calculator.DiscountFor(0), Is.EqualTo(0m));
        }

        [Test]
        public void DiscountFor_NotMultipleOf100_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.DiscountFor(150));
        }

        // ---- Most points usable ----

        [Test]
        public void MaxPointsUsable_LimitedByBalance()
        {
            // 250 points = 2 blocks, $100 price = 20 blocks -> 2 blocks
            Assert.That(_calculator.MaxPointsUsable(250, 100m), Is.EqualTo(200));
        }

        [Test]
        public void MaxPointsUsable_LimitedByPrice()
        {
            // 450 points = 4 blocks, $12 price = 2 blocks -> 2 blocks (price never below $0)
            Assert.That(_calculator.MaxPointsUsable(450, 12m), Is.EqualTo(200));
        }

        [Test]
        public void MaxPointsUsable_LessThan100Points_IsZero()
        {
            Assert.That(_calculator.MaxPointsUsable(90, 50m), Is.EqualTo(0));
        }
    }
}