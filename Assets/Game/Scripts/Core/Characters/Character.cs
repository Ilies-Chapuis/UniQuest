using System;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Base de tous les combattants
    public abstract class Character : ICombatant
    {
        public string Name { get; protected set; }
        public ElementType Type { get; protected set; }
        public string TypeName
        {
            get { return Type.DisplayName(); }
        }

        public int Level { get; protected set; }

        public StatBlock BaseStats { get; protected set; }

        public int CurrentHP { get; private set; }
        public int CurrentMP { get; private set; }
        public int MaxHP
        {
            get { return BaseStats.maxHP; }
        }

        public int MaxMP
        {
            get { return BaseStats.maxMP; }
        }

        public virtual int CurrentXP
        {
            get { return 0; }
        }

        public virtual int XPToNextLevel
        {
            get { return 0; }
        }

        public int Attack
        {
            get { return WithBoost(StatKind.Attack, BaseStats.attack + EquipmentAttackBonus); }
        }

        public int Defense
        {
            get { return WithBoost(StatKind.Defense, BaseStats.defense); }
        }

        public int Speed
        {
            get { return WithBoost(StatKind.Speed, BaseStats.speed); }
        }

        public int Accuracy
        {
            get { return Math.Min(100, WithBoost(StatKind.Accuracy, BaseStats.accuracy)); }
        }

        protected virtual int EquipmentAttackBonus
        {
            get { return 0; }
        }

        public bool IsKO
        {
            get { return CurrentHP <= 0; }
        }

        public Sprite BattleSprite { get; protected set; }
        public Sprite Portrait { get; protected set; }

        protected readonly List<Attack> attacks = new List<Attack>();

        public IReadOnlyList<IAttackInfo> Attacks
        {
            get { return attacks; }
        }

        public IReadOnlyList<Attack> AttackList
        {
            get { return attacks; }
        }

        public virtual IWeaponInfo Weapon
        {
            get { return null; }
        }

        // Retrouve une attaque par son nom
        public Attack FindAttack(string attackName)
        {
            foreach (var a in attacks) if (a.Name == attackName) return a;
            return null;
        }

        // Première attaque de ce genre
        public T FindAttack<T>() where T : Attack
        {
            foreach (var a in attacks) { var t = a as T; if (t != null) return t; }
            return null;
        }

        private readonly Dictionary<StatKind, int> boostPercents = new Dictionary<StatKind, int>();

        public event Action<int, int> OnHealthChanged;
        public event Action<int, int> OnManaChanged;
        public event Action<int, int> OnExperienceChanged;
        public event Action<int> OnLevelChanged;

        protected Character(string name, ElementType type, int level, StatBlock stats)
        {
            Name = name;
            Type = type;
            Level = Math.Max(1, level);
            BaseStats = stats;
            CurrentHP = stats.maxHP;
            CurrentMP = stats.maxMP;
        }

        // Retire des PV
        public int TakeDamage(int amount)
        {
            if (amount <= 0 || IsKO) return 0;
            if (IsInvulnerable)
            {
                return 0;
            }
            int lost = Math.Min(amount, CurrentHP);
            SetHP(CurrentHP - lost);
            return lost;
        }

        // Vrai : ne perd jamais de PV (redéfini par les membres de l'équipe)
        protected virtual bool IsInvulnerable
        {
            get { return false; }
        }

        // Rend des PV
        public int Heal(int amount)
        {
            if (amount <= 0 || IsKO) return 0;
            int gained = Math.Min(amount, MaxHP - CurrentHP);
            SetHP(CurrentHP + gained);
            return gained;
        }

        public void SpendMana(int amount)
        {
            if (amount <= 0) return;
            SetMP(CurrentMP - amount);
        }

        // Rend des PM
        public int RestoreMana(int amount)
        {
            if (amount <= 0 || IsKO) return 0;
            int gained = Math.Min(amount, MaxMP - CurrentMP);
            SetMP(CurrentMP + gained);
            return gained;
        }

        // Soigne tout, y compris un perso KO
        public void FullRestore()
        {
            SetHP(MaxHP);
            SetMP(MaxMP);
        }

        // Utilisé par le chargement d'une sauvegarde
        public void SetVitals(int hp, int mp)
        {
            SetHP(hp);
            SetMP(mp);
        }

        private void SetHP(int value)
        {
            CurrentHP = Math.Max(0, Math.Min(MaxHP, value));
            OnHealthChanged?.Invoke(CurrentHP, MaxHP);
        }

        private void SetMP(int value)
        {
            CurrentMP = Math.Max(0, Math.Min(MaxMP, value));
            OnManaChanged?.Invoke(CurrentMP, MaxMP);
        }

        // Ajoute un bonus en %
        public void AddBoost(StatKind stat, int percent)
        {
            int current;
            boostPercents.TryGetValue(stat, out current);
            boostPercents[stat] = Math.Min(100, current + percent);
        }

        public int GetBoost(StatKind stat)
        {
            int value;
            if (boostPercents.TryGetValue(stat, out value))
            {
                return value;
            }
            else
            {
                return 0;
            }
        }

        public void ClearBoosts()
        {
            boostPercents.Clear();
        }

        private int WithBoost(StatKind stat, int value)
        {
            int percent = GetBoost(stat);
            if (percent == 0)
            {
                return value;
            }
            else
            {
                return value + value * percent / 100;
            }
        }

        // Remplace les stats et prévient l'UI
        protected void ApplyNewStats(StatBlock stats, bool keepMissingHP)
        {
            int missingHP = MaxHP - CurrentHP;
            int missingMP = MaxMP - CurrentMP;
            BaseStats = stats;
            if (keepMissingHP)
            {
                if (IsKO)
                {
                    SetHP(0);
                }
                else
                {
                    SetHP(MaxHP - missingHP);
                }
                SetMP(MaxMP - missingMP);
            }
            else
            {
                SetHP(MaxHP);
                SetMP(MaxMP);
            }
        }

        protected void RaiseExperienceChanged()
        {
            OnExperienceChanged?.Invoke(CurrentXP, XPToNextLevel);
        }

        protected void RaiseLevelChanged()
        {
            OnLevelChanged?.Invoke(Level);
        }
    }
}
