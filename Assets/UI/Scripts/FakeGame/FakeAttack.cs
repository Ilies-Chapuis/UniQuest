using System;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.UI.DebugTools
{
    public class FakeAttack : IAttackInfo
    {
        public string Name { get; set; }
        public string TypeName { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; } = 95;
        public int CritChance { get; set; } = 10;
        public int ManaCost { get; set; }
        public bool IsMagic
        {
            get { return ManaCost > 0; }
        }

        public bool TargetsSelf { get; set; }
        public int UnlockLevel { get; set; } = 1;
        public string Description { get; set; } = "";
    }
}
