using System;
using UnityEngine;

namespace UniQuest.Data
{
    // Fiche d'une arme améliorable
    [CreateAssetMenu(menuName = "UniQuest/Arme", fileName = "Weapon_")]
    public class WeaponData : ScriptableObject
    {
        public string displayName = "Casque de Trochu";
        public Sprite icon;
        [Tooltip("Bonus d'attaque au niveau +0")]
        public int baseAttackBonus = 4;
        [Tooltip("Bonus gagné à chaque amélioration")]
        public int attackBonusPerUpgrade = 3;
        public int maxUpgrade = 5;
        [Tooltip("Coût d'UNE amélioration")]
        public ItemCost[] upgradeCost = new ItemCost[0];
    }
}
