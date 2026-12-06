using System;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // La formule de dégâts
    public static class DamageCalculator
    {
        public const float BaseFactor = 0.35f;
        public const float CriticalMultiplier = 1.5f;
        public const float MinVariance = 0.85f;
        public const int MinHitChance = 5;

        public static int HitChance(Character attacker, Attack attack)
        {
            int chance = attack.Accuracy * attacker.Accuracy / 100;
            return Math.Max(MinHitChance, Math.Min(100, chance));
        }

        // La formule pure, sans hasard
        public static int Compute(int power, int attack, int defense, float typeMultiplier, bool critical, float variance)
        {
            float dmg = power * attack / (float)Math.Max(1, defense) * BaseFactor;
            dmg *= variance;
            dmg *= typeMultiplier;
            if (critical) dmg *= CriticalMultiplier;
            return Math.Max(1, (int)Math.Round(dmg));
        }

        // Lance les dés et calcule les dégâts
        public static AttackRoll Roll(Character attacker, Character defender, Attack attack, IRandom rng)
        {
            var roll = new AttackRoll();
            roll.Hit = rng.Next(100) < HitChance(attacker, attack);
            if (!roll.Hit) return roll;

            roll.Critical = rng.Chance(attack.CritChance);
            roll.Effectiveness = TypeChart.GetEffectiveness(attack.Type, defender.Type);
            float variance = MinVariance + (float)rng.NextDouble() * (1f - MinVariance);
            roll.Damage = Compute(attack.Power, attacker.Attack, defender.Defense,
                                  TypeChart.GetMultiplier(attack.Type, defender.Type), roll.Critical, variance);
            return roll;
        }

        // Dégâts moyens attendus
        public static float ExpectedDamage(Character attacker, Character defender, Attack attack)
        {
            float avgVariance = (MinVariance + 1f) / 2f;
            float dmg = Compute(attack.Power, attacker.Attack, defender.Defense,
                                TypeChart.GetMultiplier(attack.Type, defender.Type), false, avgVariance);
            float critBonus = 1f + attack.CritChance / 100f * (CriticalMultiplier - 1f);
            return dmg * critBonus * HitChance(attacker, attack) / 100f;
        }
    }
}
