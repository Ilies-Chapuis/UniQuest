using System.Collections.Generic;
using NUnit.Framework;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Tests
{
    // L'IA des ennemis, la montée de niveau et la revente chez le marchand
    public class AIAndProgressTests
    {
        [Test]
        public void Larve_FinishesAWeakTarget_AndSaysWhy()
        {
            var c = TestHelpers.Content();
            var larve = new Enemy(c.Enemies["larve"]);
            var trochu = TestHelpers.Trochu(c);
            trochu.TakeDamage(trochu.CurrentHP - 1);
            var d = larve.Brain.Decide(larve, trochu, new FixedRandom(0));
            Assert.IsNotNull(d.Attack);
            StringAssert.Contains("faiblit", d.Reason);
        }

        [Test]
        public void Boss_GetsFurious_OnceUnderHalfHP()
        {
            var c = TestHelpers.Content();
            var boss = new Enemy(c.Enemies["chevalier_englouti"]);
            var trochu = TestHelpers.Trochu(c, 5);
            int attackBefore = boss.Attack;
            boss.TakeDamage(boss.MaxHP / 2 + 1);

            var first = boss.Brain.Decide(boss, trochu, new FixedRandom(99));
            StringAssert.Contains("furie", first.Reason);
            Assert.Greater(boss.Attack, attackBefore);

            var second = boss.Brain.Decide(boss, trochu, new FixedRandom(99));
            Assert.IsTrue(second.Reason == null || !second.Reason.Contains("furie"));
        }

        [Test]
        public void Boss_HealsWhenBadlyHurt()
        {
            var c = TestHelpers.Content();
            var boss = new Enemy(c.Enemies["mere_larve"]);
            var trochu = TestHelpers.Trochu(c, 5);
            boss.TakeDamage(boss.MaxHP * 3 / 4);
            var d = boss.Brain.Decide(boss, trochu, new FixedRandom(0));
            Assert.IsTrue(d.Attack is HealingSpell);
        }

        [Test]
        public void Victory_PutsLevelUpsInTheOutcome()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c);
            var party = TestHelpers.PartyOf(trochu);
            var fight = new Fight(party, new Inventory(), new Enemy(c.Enemies["amas"]), new FixedRandom(0));
            fight.Start();
            var boss = fight.Enemy as Enemy;
            boss.TakeDamage(boss.CurrentHP - 1);
            TestHelpers.AutoPlay(fight);

            Assert.IsTrue(fight.Outcome.PlayerWon);
            Assert.IsNotNull(fight.Outcome.LevelUps);
            Assert.IsTrue(fight.Outcome.LevelUps.Exists(m => m.Contains("passe au niveau")));
            Assert.IsTrue(fight.Outcome.LevelUps.Exists(m => m.StartsWith("PV +")));
            Assert.Greater(trochu.Level, 1);
        }

        [Test]
        public void Shop_BuysBackAtHalfPrice()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            var potion = c.Items["potion"];
            inv.Add(potion, 2);
            var shop = new Shop("Fernand", new List<ItemData> { potion }, inv);

            Assert.AreEqual(1, shop.SellOffers.Count);
            Assert.IsTrue(shop.Sell(shop.SellOffers[0]));
            Assert.AreEqual(1, inv.Count("potion"));
            Assert.AreEqual(Shop.SellPrice(potion), inv.Gold);
        }

        [Test]
        public void Cheat_MaxLevel_AndInvulnerable()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c);
            trochu.CheatMaxLevel();
            Assert.AreEqual(PlayerCharacter.MaxLevel, trochu.Level);
            Assert.AreEqual(trochu.MaxHP, trochu.CurrentHP);

            Cheats.Invulnerable = true;
            try
            {
                Assert.AreEqual(0, trochu.TakeDamage(50));
                Assert.AreEqual(trochu.MaxHP, trochu.CurrentHP);
            }
            finally
            {
                Cheats.Invulnerable = false;
            }
            Assert.Greater(trochu.TakeDamage(5), 0);
        }
    }
}
