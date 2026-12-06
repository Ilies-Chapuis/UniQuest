using System.Collections.Generic;
using NUnit.Framework;
using UniQuest.Core;

namespace UniQuest.Tests
{
    // Le système de seed
    public class SeedTests
    {
        private static List<int> Draw(IRandom rng, int count)
        {
            var list = new List<int>();
            for (int i = 0; i < count; i++) list.Add(rng.Next(1000));
            return list;
        }

        [Test]
        public void SameSeed_GivesSameSequence()
        {
            CollectionAssert.AreEqual(Draw(new SeededRandom(42), 50), Draw(new SeededRandom(42), 50));
        }

        [Test]
        public void DifferentSeeds_GiveDifferentSequences()
        {
            CollectionAssert.AreNotEqual(Draw(new SeededRandom(1), 50), Draw(new SeededRandom(2), 50));
        }

        [Test]
        public void RestoredState_ContinuesExactlyWhereItStopped()
        {
            var original = new SeededRandom(777);
            Draw(original, 10);
            var restored = new SeededRandom(777, original.State);

            CollectionAssert.AreEqual(Draw(original, 30), Draw(restored, 30));
        }

        [Test]
        public void Range_StaysInBounds()
        {
            var rng = new SeededRandom(5);
            for (int i = 0; i < 1000; i++)
            {
                int v = rng.Range(3, 7);
                Assert.GreaterOrEqual(v, 3);
                Assert.Less(v, 7);
            }
        }

        [Test]
        public void Chance_ZeroAndHundred_AreCertain()
        {
            var rng = new SeededRandom(9);
            for (int i = 0; i < 200; i++)
            {
                Assert.IsFalse(rng.Chance(0));
                Assert.IsTrue(rng.Chance(100));
            }
        }

        [Test]
        public void SameSeed_GivesSameFight()
        {
            var a = TestHelpers.Describe(PlayFight(1234));
            var b = TestHelpers.Describe(PlayFight(1234));
            Assert.AreEqual(a, b);
        }

        [Test]
        public void DifferentSeed_GivesDifferentFight()
        {
            Assert.AreNotEqual(TestHelpers.Describe(PlayFight(1)), TestHelpers.Describe(PlayFight(99999)));
        }

        private static List<FightEvent> PlayFight(int seed)
        {
            var c = TestHelpers.Content();
            var party = TestHelpers.PartyOf(TestHelpers.Trochu(c, 3));
            var fight = new Fight(party, new Inventory(), new Enemy(c.Enemies["larve"]), new SeededRandom(seed));
            return TestHelpers.AutoPlay(fight);
        }
    }
}
