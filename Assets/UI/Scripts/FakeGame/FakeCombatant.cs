using System;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.UI.DebugTools
{
    public class FakeCombatant : ICombatant
    {
        public string Name { get; set; }
        public string TypeName { get; set; }
        public int Level { get; private set; } = 1;
        public int CurrentHP { get; private set; }
        public int MaxHP { get; private set; }
        public int CurrentMP { get; private set; }
        public int MaxMP { get; private set; }
        public int CurrentXP { get; private set; }
        public int XPToNextLevel
        {
            get { return 20 + Level * 15; }
        }

        public int BaseAttack { get; set; }
        public int Attack
        {
            get
            {
                if (Weapon == null)
                {
                    return BaseAttack;
                }
                return BaseAttack + Weapon.AttackBonus;
            }
        }

        public int Defense { get; set; }
        public int Speed { get; set; }
        public int Accuracy { get; set; } = 95;
        public bool IsKO
        {
            get { return CurrentHP <= 0; }
        }

        public Sprite BattleSprite { get; set; }
        public Sprite Portrait
        {
            get { return BattleSprite; }
        }

        public List<IAttackInfo> AttackList { get; } = new List<IAttackInfo>();
        public IReadOnlyList<IAttackInfo> Attacks
        {
            get { return AttackList; }
        }

        public FakeWeapon FakeWeapon { get; set; }
        public IWeaponInfo Weapon
        {
            get { return FakeWeapon; }
        }

        public event Action<int, int> OnHealthChanged;
        public event Action<int, int> OnManaChanged;
        public event Action<int, int> OnExperienceChanged;
        public event Action<int> OnLevelChanged;

        public FakeCombatant(int level, int hp, int mp)
        {
            Level = level;
            MaxHP = CurrentHP = hp;
            MaxMP = CurrentMP = mp;
        }

        public void ChangeHP(int delta)
        {
            CurrentHP = Mathf.Clamp(CurrentHP + delta, 0, MaxHP);
            OnHealthChanged?.Invoke(CurrentHP, MaxHP);
        }

        public void ChangeMP(int delta)
        {
            CurrentMP = Mathf.Clamp(CurrentMP + delta, 0, MaxMP);
            OnManaChanged?.Invoke(CurrentMP, MaxMP);
        }

        // Vrai si niveau gagné
        public bool GainXP(int amount)
        {
            bool leveled = false;
            CurrentXP += amount;
            while (CurrentXP >= XPToNextLevel)
            {
                CurrentXP -= XPToNextLevel;
                Level++;
                MaxHP += 8; BaseAttack += 2; Defense += 1; Speed += 1;
                leveled = true;
                OnLevelChanged?.Invoke(Level);
                OnHealthChanged?.Invoke(CurrentHP, MaxHP);
            }
            OnExperienceChanged?.Invoke(CurrentXP, XPToNextLevel);
            return leveled;
        }
    }
}
