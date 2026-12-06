using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Arme d'un membre de l'équipe
    public class Weapon : IWeaponInfo
    {
        public WeaponData Data { get; }
        public int UpgradeLevel { get; private set; }

        public string Name
        {
            get { return Data.displayName; }
        }

        public Sprite Icon
        {
            get { return Data.icon; }
        }

        public int AttackBonus
        {
            get { return Data.baseAttackBonus + UpgradeLevel * Data.attackBonusPerUpgrade; }
        }

        public bool IsMaxed
        {
            get { return UpgradeLevel >= Data.maxUpgrade; }
        }

        public Weapon(WeaponData data, int upgradeLevel = 0)
        {
            Data = data;
            UpgradeLevel = Mathf.Clamp(upgradeLevel, 0, data.maxUpgrade);
        }

        public IEnumerable<ItemCost> Cost
        {
            get { return Data.upgradeCost; }
        }

        // Coût de l'amélioration, en texte
        public string CostText()
        {
            var sb = new StringBuilder();
            foreach (var c in Data.upgradeCost)
            {
                if (c.item == null) continue;
                if (sb.Length > 0) sb.Append(" + ");
                sb.Append(c.quantity).Append(' ').Append(c.item.displayName);
            }
            if (sb.Length > 0)
            {
                return sb.ToString();
            }
            else
            {
                return "Gratuit";
            }
        }

        // Passe au niveau suivant
        internal bool Upgrade()
        {
            if (IsMaxed) return false;
            UpgradeLevel++;
            return true;
        }
    }
}
