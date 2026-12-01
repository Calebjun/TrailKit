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
        /// <summary>The calculator under test.</summary>
        private LoyaltyCalculator _calculator = null!;

        /// <summary>Runs before every test, so each test starts fresh.</summary>
        [SetUp]
        public void SetUp()
        {
            _calculator = new LoyaltyCalculator();
        }

        // ---- Points earned ----

        /// <summary>An on-time return earns 1 point per whole dollar.</summary>
        [Test]
        public void PointsEarned_OnTime_OnePointPerWholeDollar()
        {
            Assert.That(_calculator.PointsEarned(90.75m, true), Is.EqualTo(90));
        }

        /// <summary>A late return earns no points.</summary>
        [Test]
        public void PointsEarned_Late_IsZero()
        {
            Assert.That(_calculator.PointsEarned(90m, false), Is.EqualTo(0));
        }

        /// <summary>No fees earn no points.</summary>
        [Test]
        public void PointsEarned_NoFees_IsZero()
        {
            Assert.That(_calculator.PointsEarned(0m, true), Is.EqualTo(0));
        }

        // ---- Discount ----

        /// <summary>400 points take $20 off.</summary>
        [Test]
        public void DiscountFor_400Points_Is20Dollars()
        {
            Assert.That(_calculator.DiscountFor(400), Is.EqualTo(20m));
        }

        /// <summary>0 points give no discount.</summary>
        [Test]
        public void DiscountFor_ZeroPoints_IsZero()
        {
            Assert.That(_calculator.DiscountFor(0), Is.EqualTo(0m));
        }

        /// <summary>Points must be used in blocks of 100.</summary>
        [Test]
        public void DiscountFor_NotMultipleOf100_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.DiscountFor(150));
        }

        // ---- Most points usable ----

        /// <summary>The points used are limited by the balance.</summary>
        [Test]
        public void MaxPointsUsable_LimitedByBalance()
        {
            // 250 points = 2 blocks, $100 price = 20 blocks -> 2 blocks
            Assert.That(_calculator.MaxPointsUsable(250, 100m), Is.EqualTo(200));
        }

        /// <summary>The points used are limited by the price, so it never goes below $0.</summary>
        [Test]
        public void MaxPointsUsable_LimitedByPrice()
        {
            // 450 points = 4 blocks, $12 price = 2 blocks -> 2 blocks (price never below $0)
            Assert.That(_calculator.MaxPointsUsable(450, 12m), Is.EqualTo(200));
        }

        /// <summary>Less than 100 points cannot be used.</summary>
        [Test]
        public void MaxPointsUsable_LessThan100Points_IsZero()
        {
            Assert.That(_calculator.MaxPointsUsable(90, 50m), Is.EqualTo(0));
        }
    }
}