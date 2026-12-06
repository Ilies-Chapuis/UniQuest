using NUnit.Framework;
using UniQuest.Core;

namespace UniQuest.Tests
{
    public class CharacterTests
    {
        [Test]
        public void Damage_CannotGoBelowZero_AndMakesKO()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            int lost = t.TakeDamage(9999);
            Assert.AreEqual(t.MaxHP, lost);
            Assert.AreEqual(0, t.CurrentHP);
            Assert.IsTrue(t.IsKO);
        }

        [Test]
        public void Heal_CannotExceedMax()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            t.TakeDamage(10);
            Assert.AreEqual(10, t.Heal(500));
            Assert.AreEqual(t.MaxHP, t.CurrentHP);
        }

        [Test]
        public void Heal_DoesNothingOnKO()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            t.TakeDamage(9999);
            Assert.AreEqual(0, t.Heal(50));
            Assert.IsTrue(t.IsKO);
        }

        [Test]
        public void HealthChange_RaisesEvent_ForTheUI()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            int received = -1;
            t.OnHealthChanged += (current, max) => received = current;
            t.TakeDamage(5);
            Assert.AreEqual(t.MaxHP - 5, received);
        }

        [Test]
        public void Weapon_AddsToAttack()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            Assert.AreEqual(t.BaseStats.attack + t.WeaponInstance.AttackBonus, t.Attack);
        }

        [Test]
        public void Boost_IncreasesStat_AndIsCleared()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            int before = t.Defense;
            t.AddBoost(StatKind.Defense, 50);
            Assert.AreEqual(before + before / 2, t.Defense);
            t.ClearBoosts();
            Assert.AreEqual(before, t.Defense);
        }

        [Test]
        public void GainXP_LevelsUp_AndRaisesStats()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            int hpBefore = t.MaxHP;
            var messages = t.GainXP(t.XPToNextLevel);
            Assert.AreEqual(2, t.Level);
            Assert.Greater(t.MaxHP, hpBefore);
            Assert.IsTrue(messages[0].Contains("niveau 2"));
        }

        [Test]
        public void GainXP_CanSkipSeveralLevels_AndUnlocksAttacks()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            var messages = t.GainXP(5000);
            Assert.Greater(t.Level, 3);
            Assert.IsTrue(messages.Exists(m => m.Contains("Charge maladroite")));
        }

        [Test]
        public void KOMember_GainsNoXP()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content());
            t.TakeDamage(9999);
            t.GainXP(5000);
            Assert.AreEqual(1, t.Level);
        }

        [Test]
        public void MagicAttack_NeedsMana_AndSpendsIt()
        {
            var c = TestHelpers.Content();
            var bec = new PlayerCharacter(c.Characters["docteur_bec"], 3);
            var spell = bec.FindAttack("Nuage de rouille");
            Assert.IsTrue(spell.CanBeUsedBy(bec));

            spell.PayCost(bec);
            Assert.AreEqual(bec.MaxMP - spell.ManaCost, bec.CurrentMP);

            bec.SpendMana(bec.CurrentMP);
            Assert.IsFalse(spell.CanBeUsedBy(bec));
        }

        [Test]
        public void LockedAttack_CannotBeUsed()
        {
            var t = TestHelpers.Trochu(TestHelpers.Content(), 1);
            var charge = t.FindAttack("Charge maladroite");
            Assert.IsFalse(charge.CanBeUsedBy(t));
        }

        [Test]
        public void Inheritance_AttackKindsCreateTheRightClass()
        {
            var c = TestHelpers.Content();
            Assert.IsInstanceOf<Attack>(c.Attacks["coup_de_casque"].CreateAttack());
            Assert.IsInstanceOf<MagicAttack>(c.Attacks["eclat_de_lanterne"].CreateAttack());
            Assert.IsInstanceOf<HealingSpell>(c.Attacks["remede_douteux"].CreateAttack());
            Assert.IsInstanceOf<MagicAttack>(c.Attacks["remede_douteux"].CreateAttack());
        }
    }
}
