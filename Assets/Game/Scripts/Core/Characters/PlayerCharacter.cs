using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Un membre de l'équipe du joueur
    public class PlayerCharacter : Character
    {
        public CharacterData Data { get; }

        private int currentXP;
        public override int CurrentXP
        {
            get { return currentXP; }
        }

        public override int XPToNextLevel
        {
            get { return ExperienceCurve.Required(Level); }
        }

        private readonly Weapon weapon;
        public override IWeaponInfo Weapon
        {
            get { return weapon; }
        }

        public Weapon WeaponInstance
        {
            get { return weapon; }
        }

        protected override int EquipmentAttackBonus
        {
            get
            {
                if (weapon != null)
                {
                    return weapon.AttackBonus;
                }
                else
                {
                    return 0;
                }
            }
        }

        public const int MaxLevel = 99;

        // Niveau demandé, sinon celui de la fiche
        private static int StartLevel(CharacterData data, int level)
        {
            if (level > 0)
            {
                return level;
            }
            return data.startLevel;
        }

        public PlayerCharacter(CharacterData data, int level = 0, int weaponLevel = 0)
            : base(data.displayName, data.type, StartLevel(data, level),
                   StatBlock.AtLevel(data.baseStats, data.growth, StartLevel(data, level)))
        {
            Data = data;
            BattleSprite = data.battleSprite;
            if (data.portrait != null)
            {
                Portrait = data.portrait;
            }
            else
            {
                Portrait = data.battleSprite;
            }

            foreach (var a in data.attacks)
                if (a != null) attacks.Add(a.CreateAttack());

            if (data.weapon != null) weapon = new Weapon(data.weapon, weaponLevel);
        }

        // Ajoute de l'XP
        public List<string> GainXP(int amount)
        {
            var messages = new List<string>();
            if (amount <= 0 || IsKO) return messages;

            currentXP += amount;
            while (Level < MaxLevel && currentXP >= XPToNextLevel)
            {
                currentXP -= XPToNextLevel;
                Level++;
                var before = BaseStats;
                ApplyNewStats(StatBlock.AtLevel(Data.baseStats, Data.growth, Level), keepMissingHP: true);
                RaiseLevelChanged();
                messages.Add($"{Name} passe au niveau {Level} !");
                messages.Add(Gains(before, BaseStats));

                foreach (var a in attacks)
                    if (a.UnlockLevel == Level)
                        messages.Add($"{Name} apprend {a.Name} !");
            }
            if (Level >= MaxLevel) currentXP = 0;

            RaiseExperienceChanged();
            return messages;
        }

        // Triche : invulnérable si elle est activée
        protected override bool IsInvulnerable
        {
            get { return Cheats.Invulnerable; }
        }

        // Triche : niveau maximum, PV et PM au plein, toutes les attaques débloquées
        public void CheatMaxLevel()
        {
            Level = MaxLevel;
            ApplyNewStats(StatBlock.AtLevel(Data.baseStats, Data.growth, Level), false);
            SetVitals(MaxHP, MaxMP);
            currentXP = 0;
            RaiseLevelChanged();
            RaiseExperienceChanged();
        }

        // « PV +6 · PM +2 · Atq +2 ... »
        private static string Gains(StatBlock a, StatBlock b)
        {
            return $"PV +{b.maxHP - a.maxHP} · PM +{b.maxMP - a.maxMP} · Atq +{b.attack - a.attack} · Déf +{b.defense - a.defense} · Vit +{b.speed - a.speed}";
        }

        // Utilisé par le chargement d'une sauvegarde
        public void RestoreProgress(int xp, int hp, int mp)
        {
            if (xp < 0)
            {
                currentXP = 0;
            }
            else
            {
                currentXP = xp;
            }
            SetVitals(hp, mp);
            RaiseExperienceChanged();
        }

        internal bool UpgradeWeapon()
        {
            return weapon != null && weapon.Upgrade();
        }
    }
}
