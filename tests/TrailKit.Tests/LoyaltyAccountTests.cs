using System;
using System.Collections.Generic;
using System.Text;
using TrailKit.Domain.Entities;
using TrailKit.Domain.Enums;

// Author: Layan
// Purpose: Unit tests for LoyaltyAccount: earning, tiers, holding, releasing and redeeming points (UC7).
namespace TrailKit.Tests
{
    /// <summary>
    /// Checks the loyalty account rules.
    /// </summary>
    [TestFixture]
    public class LoyaltyAccountTests
    {
        private LoyaltyAccount _account = null!;

        [SetUp]
        public void SetUp()
        {
            _account = new LoyaltyAccount { CustomerId = 1 };
        }

        // ---- Earning ----

        [Test]
        public void Earn_AddsToBalanceAndLifetime()
        {
            _account.Earn(90);

            Assert.That(_account.Balance, Is.EqualTo(90));
            Assert.That(_account.LifetimePoints, Is.EqualTo(90));
        }

        [Test]
        public void Earn_NegativePoints_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _account.Earn(-10));
        }

        // ---- Tiers ----

        [Test]
        public void Tier_NewAccount_IsBronze()
        {
            Assert.That(_account.Tier, Is.EqualTo(LoyaltyTier.Bronze));
            Assert.That(_account.PointsToNextTier, Is.EqualTo(500));
        }

        [Test]
        public void Tier_At500Points_IsSilver()
        {
            _account.Earn(500);

            Assert.That(_account.Tier, Is.EqualTo(LoyaltyTier.Silver));
            Assert.That(_account.PointsToNextTier, Is.EqualTo(1000));
        }

        [Test]
        public void Tier_At1500Points_IsGold()
        {
            _account.Earn(1500);

            Assert.That(_account.Tier, Is.EqualTo(LoyaltyTier.Gold));
            Assert.That(_account.PointsToNextTier, Is.EqualTo(0));
        }

        [Test]
        public void Tier_StaysAfterSpending()
        {
            // Spending points lowers the balance, not the lifetime total
            _account.Earn(600);
            _account.HoldPoints(500);
            _account.Redeem(500);

            Assert.That(_account.Balance, Is.EqualTo(100));
            Assert.That(_account.Tier, Is.EqualTo(LoyaltyTier.Silver));
        }

        // ---- Hold and release ----

        [Test]
        public void HoldPoints_MovesPointsFromBalanceToHeld()
        {
            _account.Earn(300);
            _account.HoldPoints(200);

            Assert.That(_account.Balance, Is.EqualTo(100));
            Assert.That(_account.HeldPoints, Is.EqualTo(200));
        }

        [Test]
        public void HoldPoints_MoreThanBalance_Throws()
        {
            _account.Earn(100);

            Assert.Throws<InvalidOperationException>(() => _account.HoldPoints(200));
        }

        [Test]
        public void ReleaseHeldPoints_GivesPointsBack()
        {
            // A cancelled reservation gives the held points back
            _account.Earn(300);
            _account.HoldPoints(200);
            _account.ReleaseHeldPoints(200);

            Assert.That(_account.Balance, Is.EqualTo(300));
            Assert.That(_account.HeldPoints, Is.EqualTo(0));
        }

        // ---- Redeem ----

        [Test]
        public void Redeem_RemovesHeldPoints()
        {
            _account.Earn(300);
            _account.HoldPoints(200);
            _account.Redeem(200);

            Assert.That(_account.HeldPoints, Is.EqualTo(0));
            Assert.That(_account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Redeem_PointsNotOnHold_Throws()
        {
            _account.Earn(300);

            Assert.Throws<InvalidOperationException>(() => _account.Redeem(100));
        }
    }
}
