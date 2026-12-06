using NUnit.Framework;
using UniQuest.Contracts;
using UniQuest.Core;

namespace UniQuest.Tests
{
    public class DamageTests
    {
        [Test]
        public void Formula_MatchesHandCalculation()
        {
            Assert.AreEqual(32, DamageCalculator.Compute(40, 18, 8, 1f, false, 1f));
        }

        [Test]
        public void Critical_Multiplies_ByOneAndAHalf()
        {
            int normal = DamageCalculator.Compute(40, 20, 10, 1f, false, 1f);
            int crit = DamageCalculator.Compute(40, 20, 10, 1f, true, 1f);
            Assert.AreEqual(System.Math.Round(normal * 1.5), crit, 1);
        }

        [Test]
        public void Damage_IsNeverBelowOne()
        {
            Assert.AreEqual(1, DamageCalculator.Compute(1, 1, 999, 0.6f, false, 0.85f));
        }

        [Test]
        public void ZeroDefense_DoesNotDivideByZero()
        {
            Assert.Greater(DamageCalculator.Compute(40, 10, 0, 1f, false, 1f), 0);
        }

        [Test]
        public void TypeCycle_IsRespected()
        {
            Assert.AreEqual(Effectiveness.SuperEffective, TypeChart.GetEffectiveness(ElementType.Lumiere, ElementType.Chair));
            Assert.AreEqual(Effectiveness.SuperEffective, TypeChart.GetEffectiveness(ElementType.Chair, ElementType.Alchimie));
            Assert.AreEqual(Effectiveness.SuperEffective, TypeChart.GetEffectiveness(ElementType.Alchimie, ElementType.Fer));
            Assert.AreEqual(Effectiveness.SuperEffective, TypeChart.GetEffectiveness(ElementType.Fer, ElementType.Lumiere));

            Assert.AreEqual(Effectiveness.NotVeryEffective, TypeChart.GetEffectiveness(ElementType.Chair, ElementType.Lumiere));
            Assert.AreEqual(Effectiveness.Normal, TypeChart.GetEffectiveness(ElementType.Lumiere, ElementType.Alchimie));
            Assert.AreEqual(Effectiveness.Normal, TypeChart.GetEffectiveness(ElementType.Neutre, ElementType.Fer));
        }

        [Test]
        public void SuperEffective_HitsHarder()
        {
            int normal = DamageCalculator.Compute(50, 20, 10, 1f, false, 1f);
            int super = DamageCalculator.Compute(50, 20, 10, TypeChart.SuperEffectiveMultiplier, false, 1f);
            Assert.Greater(super, normal);
        }

        [Test]
        public void Roll_LowDice_HitsAndCrits()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c);
            var larve = new Enemy(c.Enemies["larve"]);
            var roll = DamageCalculator.Roll(trochu, larve, trochu.AttackList[0], new FixedRandom(0));
            Assert.IsTrue(roll.Hit);
            Assert.IsTrue(roll.Critical);
        }

        [Test]
        public void Roll_HighDice_Misses()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c);
            var larve = new Enemy(c.Enemies["larve"]);
            var roll = DamageCalculator.Roll(trochu, larve, trochu.AttackList[0], new FixedRandom(99));
            Assert.IsFalse(roll.Hit);
            Assert.AreEqual(0, roll.Damage);
        }

        [Test]
        public void HitChance_IsClampedBetween5And100()
        {
            var c = TestHelpers.Content();
            var trochu = TestHelpers.Trochu(c);
            var sure = new Attack("Sûr", ElementType.Neutre, 10, 500, 0);
            var hopeless = new Attack("Perdu", ElementType.Neutre, 10, 0, 0);
            Assert.AreEqual(100, DamageCalculator.HitChance(trochu, sure));
            Assert.AreEqual(DamageCalculator.MinHitChance, DamageCalculator.HitChance(trochu, hopeless));
        }
    }
}
