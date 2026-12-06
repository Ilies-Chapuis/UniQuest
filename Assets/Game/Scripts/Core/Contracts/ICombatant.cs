using System;
using System.Collections.Generic;
using UnityEngine;

namespace UniQuest.Contracts
{
    // Un personnage vu par l'UI
    public interface ICombatant
    {
        string Name { get; }
        string TypeName { get; }
        int Level { get; }

        int CurrentHP { get; }
        int MaxHP { get; }
        int CurrentMP { get; }
        int MaxMP { get; }
        int CurrentXP { get; }
        int XPToNextLevel { get; }

        int Attack { get; }
        int Defense { get; }
        int Speed { get; }
        int Accuracy { get; }

        bool IsKO { get; }

        Sprite BattleSprite { get; }
        Sprite Portrait { get; }

        IReadOnlyList<IAttackInfo> Attacks { get; }

        IWeaponInfo Weapon { get; }

        event Action<int, int> OnHealthChanged;
        event Action<int, int> OnManaChanged;
        event Action<int, int> OnExperienceChanged;
        event Action<int> OnLevelChanged;
    }
}
