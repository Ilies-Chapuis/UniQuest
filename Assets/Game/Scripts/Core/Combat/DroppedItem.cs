using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Un objet gagné en fin de combat, pour l'affichage
    public class DroppedItem : IItemInfo
    {
        private readonly ItemData data;

        public DroppedItem(ItemData data, int quantity)
        {
            this.data = data;
            Quantity = quantity;
        }

        public string Name
        {
            get
            {
                if (Quantity > 1)
                {
                    return $"{data.displayName} ×{Quantity}";
                }
                else
                {
                    return data.displayName;
                }
            }
        }

        public string Description
        {
            get { return data.description; }
        }

        public Sprite Icon
        {
            get { return data.icon; }
        }

        public ItemCategory Category
        {
            get { return ItemCategory.Material; }
        }

        public int Quantity { get; }
        public bool UsableInFight
        {
            get { return false; }
        }

        public bool UsableOutsideFight
        {
            get { return false; }
        }

        public bool NeedsTarget
        {
            get { return false; }
        }
    }
}
