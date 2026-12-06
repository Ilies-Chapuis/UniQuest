using System;

namespace UniQuest.Core
{
    // Un paquet de statistiques
    [Serializable]
    public struct StatBlock
    {
        public int maxHP;
        public int maxMP;
        public int attack;
        public int defense;
        public int speed;
        [UnityEngine.Tooltip("Précision en %, 0-100")]
        public int accuracy;

        public StatBlock(int maxHP, int maxMP, int attack, int defense, int speed, int accuracy)
        {
            this.maxHP = maxHP;
            this.maxMP = maxMP;
            this.attack = attack;
            this.defense = defense;
            this.speed = speed;
            this.accuracy = accuracy;
        }

        // Stats à ce niveau
        public static StatBlock AtLevel(StatBlock baseStats, StatBlock growth, int level)
        {
            int n = Math.Max(0, level - 1);
            return new StatBlock(
                baseStats.maxHP + growth.maxHP * n,
                baseStats.maxMP + growth.maxMP * n,
                baseStats.attack + growth.attack * n,
                baseStats.defense + growth.defense * n,
                baseStats.speed + growth.speed * n,
                Math.Min(100, baseStats.accuracy + growth.accuracy * n));
        }

        public int Get(StatKind kind)
        {
            switch (kind)
            {
                case StatKind.MaxHP: return maxHP;
                case StatKind.MaxMP: return maxMP;
                case StatKind.Attack: return attack;
                case StatKind.Defense: return defense;
                case StatKind.Speed: return speed;
                default: return accuracy;
            }
        }
    }
}
