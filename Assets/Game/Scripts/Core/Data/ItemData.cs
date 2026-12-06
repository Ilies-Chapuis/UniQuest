using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    // Fiche d'un objet
    [CreateAssetMenu(menuName = "UniQuest/Objet", fileName = "Item_")]
    public class ItemData : ScriptableObject
    {
        [Tooltip("Identifiant unique utilisé dans les sauvegardes. Ne pas changer après coup.")]
        public string id = "potion";
        public string displayName = "Potion de vie";
        [TextArea] public string description = "Rend 30 PV.";
        public Sprite icon;
        public ItemKind kind = ItemKind.HealthPotion;

        [Tooltip("Potion / snack : PV ou PM rendus. Boost : bonus en %.")]
        public int amount = 30;
        [Tooltip("Boost uniquement : la statistique augmentée pendant le combat")]
        public StatKind boostedStat = StatKind.Attack;

        [Tooltip("Prix chez le marchand (0 = pas en vente)")]
        public int price;

        public Item CreateItem()
        {
            switch (kind)
            {
                case ItemKind.HealthPotion: return new HealthPotion(id, displayName, description, icon, amount);
                case ItemKind.ManaPotion: return new ManaPotion(id, displayName, description, icon, amount);
                case ItemKind.Snack: return new Snack(id, displayName, description, icon, amount);
                case ItemKind.Boost: return new BoostItem(id, displayName, description, icon, boostedStat, amount);
                case ItemKind.Key: return new KeyItem(id, displayName, description, icon);
                default: return new MaterialItem(id, displayName, description, icon);
            }
        }
    }
}
