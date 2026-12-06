using System;
using System.Collections.Generic;
using UnityEngine;

namespace UniQuest.Contracts
{
    public interface IItemInfo
    {
        string Name { get; }
        string Description { get; }
        Sprite Icon { get; }
        ItemCategory Category { get; }
        int Quantity { get; }
        bool UsableInFight { get; }
        bool UsableOutsideFight { get; }
        bool NeedsTarget { get; }
    }
}
