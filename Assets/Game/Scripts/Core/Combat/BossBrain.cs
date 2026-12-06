using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Boss : entre en furie à mi-vie, se soigne quand il est blessé, sinon frappe fort
    public class BossBrain : AggressiveBrain
    {
        public const int FuryThresholdPercent = 50;
        public const int FuryAttackBonus = 25;
        public const int HealThresholdPercent = 35;
        public const int HealChance = 70;

        private bool furious;

        public override EnemyDecision Decide(Enemy self, Character target, IRandom rng)
        {
            var decision = ChooseMove(self, target, rng);

            // Phase 2 : sous la moitié de ses PV, une seule fois, +25 % d'attaque
            if (!furious && self.CurrentHP * 100 < self.MaxHP * FuryThresholdPercent)
            {
                furious = true;
                self.AddBoost(StatKind.Attack, FuryAttackBonus);
                decision.Reason = $"{self.Name} entre en furie ! Son attaque augmente.";
            }
            return decision;
        }

        private EnemyDecision ChooseMove(Enemy self, Character target, IRandom rng)
        {
            // Phase 3 : très blessé, il se soigne souvent
            bool hurt = self.CurrentHP * 100 < self.MaxHP * HealThresholdPercent;
            if (hurt)
            {
                var heal = Usable(self).Find(a => a is HealingSpell);
                if (heal != null && rng.Chance(HealChance)) return new EnemyDecision(heal, $"{self.Name} est blessé et se replie pour se soigner !");
            }

            // Sinon : la meilleure attaque
            return base.Decide(self, target, rng);
        }
    }
}
