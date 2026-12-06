using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Larve acide, amas : prend toujours l'attaque qui fait le plus mal
    public class AggressiveBrain : EnemyBrain
    {
        public override EnemyDecision Decide(Enemy self, Character target, IRandom rng)
        {
            var best = Strongest(self, target, Offensive(Usable(self)));
            if (best != null && TypeChart.GetEffectiveness(best.Type, target.Type) == Effectiveness.SuperEffective)
                return new EnemyDecision(best, $"{self.Name} vise le point faible de {target.Name} !");
            return new EnemyDecision(best);
        }
    }
}
