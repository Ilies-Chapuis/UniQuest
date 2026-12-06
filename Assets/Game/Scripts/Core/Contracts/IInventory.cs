using System;
using System.Collections.Generic;
using UnityEngine;

namespace UniQuest.Contracts
{
    // L'inventaire vu par l'UI
    public interface IInventory
    {
        IReadOnlyList<IItemInfo> Items { get; }

        int Gold { get; }

        event Action OnInventoryChanged;

        // Utilise un objet hors combat
        bool Use(IItemInfo item, ICombatant target);

        void Discard(IItemInfo item);

        // Assez de matériaux pour améliorer ?
        bool CanUpgradeWeapon(ICombatant owner);

        // Coût de l'amélioration, en texte
        string GetUpgradeCost(ICombatant owner);

        bool UpgradeWeapon(ICombatant owner);
    }
}
