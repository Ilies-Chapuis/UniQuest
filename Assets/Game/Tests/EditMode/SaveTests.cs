using System.Collections.Generic;
using NUnit.Framework;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Tests
{
    public class SaveTests
    {
        [Test]
        public void NewGame_StartsWithTrochuAndItems()
        {
            var c = TestHelpers.Content();
            var state = GameState.NewGame(c.Database, 42);
            Assert.AreEqual(1, state.Party.Members.Count);
            Assert.AreEqual("Trochu", state.Party.Members[0].Name);
            Assert.AreEqual(3, state.Inventory.Count("potion"));
            Assert.AreEqual(42, state.Seed);
        }

        [Test]
        public void SaveThenLoad_RestoresEverything()
        {
            var c = TestHelpers.Content();
            var state = GameState.NewGame(c.Database, 42);
            state.Recruit(c.Characters["gaspard"]);
            var trochu = (PlayerCharacter)state.Party.Members[0];
            trochu.GainXP(500);
            trochu.TakeDamage(7);
            state.Inventory.Add(c.Items["oeil"], 2);
            state.Inventory.Add(c.Items["queue"], 1);
            state.Inventory.UpgradeWeapon(trochu);
            state.MarkChestOpened("coffre_foret");
            state.SetFlag("bec_recrute");
            state.PlayerX = 12;
            state.PlayerY = 7;
            state.ZoneName = "Forêt des larves";

            var loaded = GameState.FromSaveData(c.Database, state.ToSaveData());

            var t2 = (PlayerCharacter)loaded.Party.Members[0];
            Assert.AreEqual(2, loaded.Party.Members.Count);
            Assert.AreEqual(trochu.Level, t2.Level);
            Assert.AreEqual(trochu.CurrentXP, t2.CurrentXP);
            Assert.AreEqual(trochu.CurrentHP, t2.CurrentHP);
            Assert.AreEqual(1, t2.WeaponInstance.UpgradeLevel);
            Assert.AreEqual(state.Inventory.Count("potion"), loaded.Inventory.Count("potion"));
            Assert.IsTrue(loaded.IsChestOpened("coffre_foret"));
            Assert.IsTrue(loaded.HasFlag("bec_recrute"));
            Assert.AreEqual(12, loaded.PlayerX);
            Assert.AreEqual("Forêt des larves", loaded.ZoneName);
        }

        [Test]
        public void SaveThenLoad_RandomContinuesIdentically()
        {
            var c = TestHelpers.Content();
            var state = GameState.NewGame(c.Database, 2024);
            state.Rng.Next(100);
            state.Rng.Next(100);

            var loaded = GameState.FromSaveData(c.Database, state.ToSaveData());

            var a = new List<int>();
            var b = new List<int>();
            for (int i = 0; i < 20; i++) { a.Add(state.Rng.Next(1000)); b.Add(loaded.Rng.Next(1000)); }
            CollectionAssert.AreEqual(a, b);
        }

        [Test]
        public void UnknownIds_AreIgnored()
        {
            var c = TestHelpers.Content();
            var save = GameState.NewGame(c.Database, 1).ToSaveData();
            save.party.Add(new MemberSave { id = "perso_supprime", level = 3 });
            save.inventory.Add(new ItemSave { id = "objet_supprime", quantity = 1 });

            var loaded = GameState.FromSaveData(c.Database, save);
            Assert.AreEqual(1, loaded.Party.Members.Count);
        }

        [Test]
        public void PartySummary_UsesDisplayNames()
        {
            var c = TestHelpers.Content();
            var state = GameState.NewGame(c.Database, 1);
            state.Recruit(c.Characters["docteur_bec"]);
            Assert.AreEqual("Trochu Niv. 1 · Docteur Bec Niv. 1", GameState.PartySummary(state.ToSaveData()));
        }

        [Test]
        public void EncounterTable_IsDeterministic_AndRespectsWeights()
        {
            var c = TestHelpers.Content();
            var table = c.Encounters["foret"];
            var counts = new Dictionary<string, int>();
            var rng = new SeededRandom(11);
            for (int i = 0; i < 2000; i++)
            {
                var e = table.Pick(rng);
                int n;
                counts.TryGetValue(e.id, out n);
                counts[e.id] = n + 1;
            }
            Assert.Greater(counts["larve"], counts["larve_rouillee"]);
            Assert.Greater(counts["larve_rouillee"], counts["larve_acide"]);

            Assert.AreEqual(table.Pick(new SeededRandom(5)), table.Pick(new SeededRandom(5)));
        }

        [Test]
        public void MapLayout_FirstLineIsTop()
        {
            var map = MapLayout.Parse("AB\nCD");
            Assert.AreEqual(2, map.Width);
            Assert.AreEqual(2, map.Height);
            Assert.AreEqual('A', map.Get(0, 1));
            Assert.AreEqual('D', map.Get(1, 0));
            Assert.AreEqual(MapLayout.Void, map.Get(5, 5));
        }

        [Test]
        public void Database_FindsById()
        {
            var c = TestHelpers.Content();
            Assert.AreEqual(c.Characters["gaspard"], c.Database.FindCharacter("gaspard"));
            Assert.IsNull(c.Database.FindItem("n_existe_pas"));
        }
    }
}
