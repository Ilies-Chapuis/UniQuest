using System;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.UI.DebugTools
{
    public class FakeItem : IItemInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Sprite Icon { get; set; }
        public ItemCategory Category { get; set; }
        public int Quantity { get; set; }
        public bool UsableInFight
        {
            get { return Category == ItemCategory.Heal || Category == ItemCategory.Snack || Category == ItemCategory.Boost; }
        }

        public bool UsableOutsideFight
        {
            get { return UsableInFight; }
        }

        public bool NeedsTarget
        {
            get { return UsableInFight; }
        }

        public int HealHP { get; set; }
        public int HealMP { get; set; }
    }
}
