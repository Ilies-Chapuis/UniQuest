using NUnit.Framework;
using UniQuest.Core;

namespace UniQuest.Tests
{
    public class FightTests
    {
        [Test]
        public void StrongParty_WinsAgainstLarva_AndGetsRewards()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c, 8);
            var inv = new Inventory();
            var fight = new Fight(TestHelpers.PartyOf(trochu), inv, new Enemy(c.Enemies["larve"]), new SeededRandom(3));

            var log = TestHelpers.AutoPlay(fight);

            Assert.IsTrue(fight.IsOver);
            Assert.IsTrue(fight.Outcome.PlayerWon);
            Assert.AreEqual(c.Enemies["larve"].xpReward, fight.Outcome.ExperienceGained);
            Assert.AreEqual(FightEventKind.Ended, log.Find(e => e.Kind == FightEventKind.Ended).Kind);
        }

        [Test]
        public void WeakParty_LosesAgainstBoss()
        {
            var c = TestHelpers.Content();
            var fight = new Fight(TestHelpers.PartyOf(TestHelpers.Trochu(c, 1)), new Inventory(),
                                  new Enemy(c.Enemies["mere_larve"]), new SeededRandom(3));
            TestHelpers.AutoPlay(fight);
            Assert.IsTrue(fight.IsOver);
            Assert.IsFalse(fight.Outcome.PlayerWon);
            Assert.IsFalse(fight.Outcome.PlayerFled);
        }

        [Test]
        public void KO_WithReserve_AsksForReplacement()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c);
            var bec = new PlayerCharacter(c.Characters["docteur_bec"]);
            trochu.TakeDamage(trochu.MaxHP - 1);

            var fight = new Fight(TestHelpers.PartyOf(trochu, bec), new Inventory(),
                                  new Enemy(c.Enemies["amas"]), new FixedRandom(0));
            fight.Start();
            var events = fight.PlayRound(PlayerChoice.UseAttack(trochu.AttackList[0]));

            Assert.IsTrue(trochu.IsKO);
            Assert.IsTrue(fight.AwaitingReplacement);
            Assert.AreEqual(FightEventKind.SwitchRequired, events[events.Count - 1].Kind);

            var swap = fight.ReplaceKO(bec);
            Assert.AreEqual(bec, fight.Active);
            Assert.AreEqual(FightEventKind.ActiveChanged, swap[0].Kind);
            Assert.IsFalse(fight.AwaitingReplacement);
        }

        [Test]
        public void CannotFlee_FromBoss()
        {
            var c = TestHelpers.Content();
            var fight = new Fight(TestHelpers.PartyOf(TestHelpers.Trochu(c, 20)), new Inventory(),
                                  new Enemy(c.Enemies["chevalier_englouti"]), new FixedRandom(0));
            fight.Start();
            fight.PlayRound(PlayerChoice.Flee());
            Assert.IsFalse(fight.CanFlee);
            Assert.IsFalse(fight.Outcome.PlayerFled);
        }

        [Test]
        public void CanFlee_FromLarva_WithLuckyDice()
        {
            var c = TestHelpers.Content();
            var fight = new Fight(TestHelpers.PartyOf(TestHelpers.Trochu(c)), new Inventory(),
                                  new Enemy(c.Enemies["larve"]), new FixedRandom(0));
            fight.Start();
            fight.PlayRound(PlayerChoice.Flee());
            Assert.IsTrue(fight.IsOver);
            Assert.IsTrue(fight.Outcome.PlayerFled);
        }

        [Test]
        public void Faster_ActsFirst()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c, 1);
            var fight = new Fight(TestHelpers.PartyOf(trochu), new Inventory(),
                                  new Enemy(c.Enemies["larve_acide"]), new SeededRandom(1));
            fight.Start();
            var events = fight.PlayRound(PlayerChoice.UseAttack(trochu.AttackList[0]));
            var first = events.Find(e => e.Kind == FightEventKind.Action);
            Assert.AreEqual("Larve acide", first.Action.Actor.Name);
        }

        [Test]
        public void Larva_EvolvesIntoAmas_AfterThreeRounds()
        {
            var c = TestHelpers.Content();
            var tank = TestHelpers.Trochu(c, 25);
            var larva = new Enemy(c.Enemies["larve"]);
            var fight = new Fight(TestHelpers.PartyOf(tank), new Inventory(), larva, new SeededRandom(8));
            fight.Start();

            for (int i = 0; i < 3; i++) fight.PlayRound(PlayerChoice.SwitchTo(null));

            Assert.AreEqual("Amas évolué", larva.Name);
            Assert.IsTrue(larva.IsElite);
            Assert.AreEqual(larva.MaxHP, larva.CurrentHP);
        }

        [Test]
        public void ManaRegenerates_EachRound()
        {
            var c = TestHelpers.Content();
            var bec = new PlayerCharacter(c.Characters["docteur_bec"], 25);
            bec.SpendMana(10);
            int before = bec.CurrentMP;
            var fight = new Fight(TestHelpers.PartyOf(bec), new Inventory(), new Enemy(c.Enemies["larve"]), new SeededRandom(2));
            fight.Start();
            fight.PlayRound(PlayerChoice.SwitchTo(null));
            Assert.AreEqual(before + Fight.ManaRegenPerRound, bec.CurrentMP);
        }

        [Test]
        public void HealingSpell_HealsTheCaster()
        {
            var c = TestHelpers.Content();
            var bec = new PlayerCharacter(c.Characters["docteur_bec"], 25);
            bec.TakeDamage(60);
            int before = bec.CurrentHP;
            var fight = new Fight(TestHelpers.PartyOf(bec), new Inventory(), new Enemy(c.Enemies["larve"]), new FixedRandom(99));
            fight.Start();
            var heal = bec.FindAttack<HealingSpell>();
            var events = fight.PlayRound(PlayerChoice.UseAttack(heal));
            var action = events.Find(e => e.Kind == FightEventKind.Action && e.Action.Actor == bec).Action;
            Assert.Less(action.Damage, 0);
            Assert.AreEqual(bec, action.Target);
            Assert.Greater(bec.CurrentHP, before - 1);
        }

        [Test]
        public void Victory_AddsDropsToInventory()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            var fight = new Fight(TestHelpers.PartyOf(TestHelpers.Trochu(c, 15)), inv,
                                  new Enemy(c.Enemies["amas"]), new SeededRandom(4));
            TestHelpers.AutoPlay(fight);
            Assert.IsTrue(fight.Outcome.PlayerWon);
            Assert.Greater(inv.Count("oeil"), 0);
        }

        [Test]
        public void Boosts_AreCleared_AfterFight()
        {
            var c = TestHelpers.Content();
            var t = TestHelpers.Trochu(c, 15);
            t.AddBoost(StatKind.Attack, 30);
            var fight = new Fight(TestHelpers.PartyOf(t), new Inventory(), new Enemy(c.Enemies["larve"]), new SeededRandom(4));
            TestHelpers.AutoPlay(fight);
            Assert.AreEqual(0, t.GetBoost(StatKind.Attack));
        }
    }
}
