using System;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Une case de l'inventaire
    public class InventorySlot : IItemInfo
    {
        public ItemData Data { get; }
        public Item Item { get; }
        public int Quantity { get; internal set; }

        public string Name
        {
            get { return Item.Name; }
        }

        public string Description
        {
            get { return Item.Description; }
        }

        public Sprite Icon
        {
            get { return Item.Icon; }
        }

        public ItemCategory Category
        {
            get { return Item.Category; }
        }

        public bool UsableInFight
        {
            get { return Item.UsableInFight; }
        }

        public bool UsableOutsideFight
        {
            get { return Item.UsableOutsideFight; }
        }

        public bool NeedsTarget
        {
            get { return Item.NeedsTarget; }
        }

        public InventorySlot(ItemData data, int quantity)
        {
            Data = data;
            Item = data.CreateItem();
            Quantity = quantity;
        }
    }
}
