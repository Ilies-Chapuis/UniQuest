using System;
using System.Collections.Generic;
using UnityEngine;

namespace UniQuest.Contracts
{
    public interface IWeaponInfo
    {
        string Name { get; }
        int UpgradeLevel { get; }
        int AttackBonus { get; }
        Sprite Icon { get; }
    }
}
