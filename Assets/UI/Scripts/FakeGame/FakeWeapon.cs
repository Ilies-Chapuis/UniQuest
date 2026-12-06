using System;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.UI.DebugTools
{
    public class FakeWeapon : IWeaponInfo
    {
        public string Name { get; set; }
        public int UpgradeLevel { get; set; }
        public int AttackBonus
        {
            get { return 4 + UpgradeLevel * 3; }
        }

        public Sprite Icon { get; set; }
    }
}
