using System.Collections.Generic;
using NUnit.Framework;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Tests
{
    // Les larves en meute
    public class PackTests
    {
        private static Fight PackFight(DefaultContent c, int level, int seed, params string[] ids)
        {
            var group = new List<Enemy>();
            foreach (var id in ids) group.Add(new Enemy(c.Enemies[id]));
            return new Fight(TestHelpers.PartyOf(TestHelpers.Trochu(c, level)), new Inventory(), group, new SeededRandom(seed));
        }

        [Test]
        public void SameNames_GetLetters()
        {
            var c = TestHelpers.Content();
            var fight = PackFight(c, 1, 1, "larve", "larve", "larve_acide");
            Assert.AreEqual("Larve mutante A", fight.Enemies[0].Name);
            Assert.AreEqual("Larve mutante B", fight.Enemies[1].Name);
            Assert.AreEqual("Larve acide", fight.Enemies[2].Name);
        }

        [Test]
        public void Victory_NeedsEveryEnemyKO_AndPaysForAll()
        {
            var c = TestHelpers.Content();
            var fight = PackFight(c, 12, 5, "larve", "larve_rouillee");
            TestHelpers.AutoPlay(fight);
            Assert.IsTrue(fight.Outcome.PlayerWon);
            Assert.IsTrue(fight.AllEnemiesKO);
            Assert.AreEqual(c.Enemies["larve"].xpReward + c.Enemies["larve_rouillee"].xpReward, fight.Outcome.ExperienceGained);
            Assert.AreEqual(c.Enemies["larve"].goldReward + c.Enemies["larve_rouillee"].goldReward, fight.Outcome.GoldGained);
        }

        [Test]
        public void PlayerHitsTheChosenTarget()
        {
            var c = TestHelpers.Content();
            var fight = PackFight(c, 12, 2, "larve", "larve");
            fight.Start();
            var target = fight.Enemies[1];
            var events = fight.PlayRound(PlayerChoice.UseAttack(fight.Active.AttackList[0], target));
            foreach (var e in events)
                if (e.Kind == FightEventKind.Action && e.Action.Actor == fight.Active && !e.Action.IsMiss)
                    Assert.AreEqual(target, e.Action.Target);
            Assert.AreEqual(fight.Enemies[0].MaxHP, fight.Enemies[0].CurrentHP, "l'autre larve n'est pas touchée");
        }

        [Test]
        public void EveryLivingEnemyAttacks()
        {
            var c = TestHelpers.Content();
            var fight = PackFight(c, 12, 9, "larve", "larve", "larve");
            fight.Start();
            var events = fight.PlayRound(PlayerChoice.UseAttack(fight.Active.AttackList[0], fight.Enemies[0]));
            var actors = new HashSet<object>();
            foreach (var e in events)
                if (e.Kind == FightEventKind.Action && e.Action.Actor != fight.Active) actors.Add(e.Action.Actor);
            int alive = 0;
            foreach (var e in fight.Enemies) if (!e.IsKO) alive++;
            Assert.GreaterOrEqual(actors.Count, alive);
        }

        [Test]
        public void Packs_AreDeterministic()
        {
            var c = TestHelpers.Content();
            var a = TestHelpers.Describe(TestHelpers.AutoPlay(PackFight(c, 4, 77, "larve", "larve_acide", "larve")));
            var b = TestHelpers.Describe(TestHelpers.AutoPlay(PackFight(TestHelpers.Content(), 4, 77, "larve", "larve_acide", "larve")));
            Assert.AreEqual(a, b);
        }

        [Test]
        public void Table_PicksGroupsWithinBounds()
        {
            var c = TestHelpers.Content();
            var table = c.Encounters["marais"];
            var rng = new SeededRandom(3);
            for (int i = 0; i < 200; i++)
            {
                var group = table.PickGroup(rng);
                Assert.GreaterOrEqual(group.Count, 1);
                Assert.IsTrue(group.Count <= table.maxGroup);
                foreach (var e in group)
                    if (e.isElite) Assert.AreEqual(1, group.Count, "l'amas arrive seul");
            }
        }
    }
}
