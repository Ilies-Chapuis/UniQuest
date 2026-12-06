using NUnit.Framework;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Tests
{
    // L'or, le marchand et le recrutement des PNJ
    public class GoldShopRecruitTests
    {
        [Test]
        public void Gold_AddAndSpend()
        {
            var inv = new Inventory();
            inv.AddGold(50);
            Assert.AreEqual(50, inv.Gold);
            Assert.IsFalse(inv.SpendGold(80), "pas assez d'or : rien n'est payé");
            Assert.AreEqual(50, inv.Gold);
            Assert.IsTrue(inv.SpendGold(30));
            Assert.AreEqual(20, inv.Gold);
        }

        [Test]
        public void Victory_GivesTheEnemyGold()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            var fight = new Fight(TestHelpers.PartyOf(TestHelpers.Trochu(c, 10)), inv, new Enemy(c.Enemies["larve"]), new SeededRandom(3));
            TestHelpers.AutoPlay(fight);
            Assert.IsTrue(fight.Outcome.PlayerWon);
            Assert.AreEqual(c.Enemies["larve"].goldReward, fight.Outcome.GoldGained);
            Assert.AreEqual(c.Enemies["larve"].goldReward, inv.Gold);
        }

        [Test]
        public void Gold_IsSavedAndLoaded()
        {
            var c = TestHelpers.Content();
            var state = GameState.NewGame(c.Database, 7);
            state.Inventory.AddGold(123);
            var loaded = GameState.FromSaveData(c.Database, state.ToSaveData());
            Assert.AreEqual(123, loaded.Inventory.Gold);
        }

        [Test]
        public void Shop_BuysWhenEnoughGold()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            var shop = new Shop("Fernand", new[] { c.Items["potion"], c.Items["cle_rouillee"] }, inv);
            Assert.AreEqual(1, shop.Offers.Count, "la clé n'a pas de prix : elle n'est pas en vente");

            var potion = shop.Offers[0];
            Assert.IsFalse(shop.Buy(potion), "sans or, on n'achète rien");
            Assert.AreEqual(0, inv.Count("potion"));

            inv.AddGold(potion.Price + 5);
            Assert.IsTrue(shop.Buy(potion));
            Assert.AreEqual(1, inv.Count("potion"));
            Assert.AreEqual(1, potion.Owned);
            Assert.AreEqual(5, inv.Gold);
        }

        [Test]
        public void Recruits_JoinUntilThePartyIsFull()
        {
            var c = TestHelpers.Content();
            var state = GameState.NewGame(c.Database, 1);
            foreach (var id in new[] { "docteur_bec", "gaspard", "gerard" })
                Assert.IsTrue(state.Recruit(c.Characters[id]), id);
            Assert.AreEqual(Party.MaxSize, state.Party.Members.Count);
            Assert.IsFalse(state.Recruit(c.Characters["gerard"]), "déjà dans l'équipe");
        }

        [Test]
        public void Recruits_AreSavedAndLoaded()
        {
            var c = TestHelpers.Content();
            var state = GameState.NewGame(c.Database, 1);
            state.Recruit(c.Characters["gerard"]);
            var loaded = GameState.FromSaveData(c.Database, state.ToSaveData());
            Assert.IsTrue(loaded.Party.Contains("gerard"));
        }
    }
}
