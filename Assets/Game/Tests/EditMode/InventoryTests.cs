using NUnit.Framework;
using UniQuest.Core;

namespace UniQuest.Tests
{
    public class InventoryTests
    {
        [Test]
        public void Add_StacksSameItem()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            inv.Add(c.Items["potion"], 2);
            inv.Add(c.Items["potion"], 3);
            Assert.AreEqual(1, inv.Items.Count);
            Assert.AreEqual(5, inv.Count("potion"));
        }

        [Test]
        public void Potion_Heals_AndIsConsumed()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            inv.Add(c.Items["potion"], 2);
            var t = TestHelpers.Trochu(c);
            t.TakeDamage(40);

            var result = inv.UseOn(inv.Find("potion"), t, inFight: false);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(35, result.HPGained);
            Assert.AreEqual(1, inv.Count("potion"));
        }

        [Test]
        public void Potion_OnFullHP_IsNotWasted()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            inv.Add(c.Items["potion"], 1);
            var result = inv.UseOn(inv.Find("potion"), TestHelpers.Trochu(c), inFight: false);
            Assert.IsFalse(result.Success);
            Assert.AreEqual(1, inv.Count("potion"));
        }

        [Test]
        public void LastPotion_RemovesTheSlot()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            inv.Add(c.Items["potion"], 1);
            var t = TestHelpers.Trochu(c);
            t.TakeDamage(20);
            inv.UseOn(inv.Find("potion"), t, false);
            Assert.AreEqual(0, inv.Items.Count);
        }

        [Test]
        public void Boost_OnlyWorksInFight()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            inv.Add(c.Items["rage"], 1);
            var t = TestHelpers.Trochu(c);

            Assert.IsFalse(inv.UseOn(inv.Find("rage"), t, inFight: false).Success);
            int before = t.Attack;
            Assert.IsTrue(inv.UseOn(inv.Find("rage"), t, inFight: true).Success);
            Assert.Greater(t.Attack, before);
        }

        [Test]
        public void Key_CannotBeDiscarded()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            inv.Add(c.Items["cle_rouillee"], 1);
            inv.Discard(inv.Find("cle_rouillee"));
            Assert.AreEqual(1, inv.Count("cle_rouillee"));
        }

        [Test]
        public void WeaponUpgrade_ConsumesMaterials_AndAddsAttack()
        {
            var c = TestHelpers.Content();
            var inv = new Inventory();
            var t = TestHelpers.Trochu(c);
            Assert.IsFalse(inv.CanUpgradeWeapon(t));

            inv.Add(c.Items["oeil"], 2);
            inv.Add(c.Items["queue"], 1);
            int before = t.Attack;

            Assert.IsTrue(inv.UpgradeWeapon(t));
            Assert.AreEqual(1, t.WeaponInstance.UpgradeLevel);
            Assert.AreEqual(before + 3, t.Attack);
            Assert.AreEqual(0, inv.Count("oeil"));
            Assert.AreEqual(0, inv.Count("queue"));
        }

        [Test]
        public void Inheritance_ItemKindsCreateTheRightClass()
        {
            var c = TestHelpers.Content();
            Assert.IsInstanceOf<HealthPotion>(c.Items["potion"].CreateItem());
            Assert.IsInstanceOf<HealthPotion>(c.Items["pain"].CreateItem());
            Assert.IsInstanceOf<ManaPotion>(c.Items["ether"].CreateItem());
            Assert.IsInstanceOf<BoostItem>(c.Items["rage"].CreateItem());
            Assert.IsInstanceOf<KeyItem>(c.Items["cle_rouillee"].CreateItem());
            Assert.IsInstanceOf<MaterialItem>(c.Items["oeil"].CreateItem());
        }
    }
}
