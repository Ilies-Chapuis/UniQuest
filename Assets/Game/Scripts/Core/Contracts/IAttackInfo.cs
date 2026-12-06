using System;
using System.Collections.Generic;
using UnityEngine;

namespace UniQuest.Contracts
{
    public interface IAttackInfo
    {
        string Name { get; }
        string TypeName { get; }
        int Power { get; }
        int Accuracy { get; }
        int CritChance { get; }
        int ManaCost { get; }
        bool IsMagic { get; }
        int UnlockLevel { get; }
        bool TargetsSelf { get; }
        string Description { get; }
    }
}
