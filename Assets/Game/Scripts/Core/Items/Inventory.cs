using System;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // L'inventaire du joueur
    public class Inventory : IInventory
    {
        public const int MaxStack = 99;

        private readonly List<InventorySlot> slots = new List<InventorySlot>();

        public IReadOnlyList<IItemInfo> Items
        {
            get { return slots; }
        }

        public IReadOnlyList<InventorySlot> Slots
        {
            get { return slots; }
        }

        public event Action OnInventoryChanged;

        public int Gold { get; private set; }

        public void AddGold(int amount)
        {
            if (amount <= 0) return;
            Gold += amount;
            OnInventoryChanged?.Invoke();
        }

        // Paie si l'on a assez d'or
        public bool SpendGold(int amount)
        {
            if (amount < 0 || amount > Gold) return false;
            Gold -= amount;
            OnInventoryChanged?.Invoke();
            return true;
        }

        // Chargement d'une sauvegarde
        public void SetGold(int amount)
        {
            Gold = Math.Max(0, amount);
            OnInventoryChanged?.Invoke();
        }

        public void Add(ItemData data, int quantity = 1)
        {
            if (data == null || quantity <= 0) return;
            var slot = Find(data.id);
            if (slot != null) slot.Quantity = Math.Min(MaxStack, slot.Quantity + quantity);
            else slots.Add(new InventorySlot(data, Math.Min(MaxStack, quantity)));
            OnInventoryChanged?.Invoke();
        }

        public bool Remove(string itemId, int quantity = 1)
        {
            var slot = Find(itemId);
            if (slot == null || slot.Quantity < quantity) return false;
            slot.Quantity -= quantity;
            if (slot.Quantity <= 0) slots.Remove(slot);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public int Count(string itemId)
        {
            var slot = Find(itemId);
            if (slot != null)
            {
                return slot.Quantity;
            }
            else
            {
                return 0;
            }
        }

        public bool Has(string itemId)
        {
            return Count(itemId) > 0;
        }

        public InventorySlot Find(string itemId)
        {
            return slots.Find(s => s.Data.id == itemId);
        }

        public void Clear()
        {
            slots.Clear();
            OnInventoryChanged?.Invoke();
        }

        // Utilise un objet sur un perso
        public ItemUseResult UseOn(IItemInfo info, Character target, bool inFight)
        {
            var slot = info as InventorySlot;
            if (slot == null || !slots.Contains(slot) || slot.Quantity <= 0)
                return ItemUseResult.Fail("Objet introuvable.");

            var consumable = slot.Item as Consumable;
            if (consumable == null)
                return ItemUseResult.Fail($"{slot.Name} ne s'utilise pas comme ça.");
            if (!inFight && !consumable.UsableOutsideFight)
                return ItemUseResult.Fail($"{slot.Name} ne s'utilise qu'en combat.");
            if (!consumable.CanUseOn(target, inFight))
                return ItemUseResult.Fail("Ça n'aurait aucun effet.");

            var result = consumable.Apply(target);
            Remove(slot.Data.id, 1);
            return result;
        }

        // Version IInventory de UseOn
        public bool Use(IItemInfo item, ICombatant target)
        {
            return UseOn(item, target as Character, false).Success;
        }

        public void Discard(IItemInfo item)
        {
            var slot = item as InventorySlot;
            if (slot == null || !slots.Contains(slot)) return;
            if (slot.Category == ItemCategory.Key) return;
            slots.Remove(slot);
            OnInventoryChanged?.Invoke();
        }

        public bool CanUpgradeWeapon(ICombatant owner)
        {
            var pc = owner as PlayerCharacter;
            if (pc == null || pc.WeaponInstance == null || pc.WeaponInstance.IsMaxed) return false;
            foreach (var c in pc.WeaponInstance.Cost)
                if (c.item != null && Count(c.item.id) < c.quantity) return false;
            return true;
        }

        public string GetUpgradeCost(ICombatant owner)
        {
            var pc = owner as PlayerCharacter;
            if (pc == null || pc.WeaponInstance == null) return "";
            if (pc.WeaponInstance.IsMaxed) return "Niveau maximum";
            return pc.WeaponInstance.CostText();
        }

        public bool UpgradeWeapon(ICombatant owner)
        {
            if (!CanUpgradeWeapon(owner)) return false;
            var pc = (PlayerCharacter)owner;
            foreach (var c in pc.WeaponInstance.Cost)
                if (c.item != null)
                {
                    var slot = Find(c.item.id);
                    slot.Quantity -= c.quantity;
                    if (slot.Quantity <= 0) slots.Remove(slot);
                }
            pc.UpgradeWeapon();
            OnInventoryChanged?.Invoke();
            return true;
        }
    }
}
