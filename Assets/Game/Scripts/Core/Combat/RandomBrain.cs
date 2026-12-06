using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Larve : instinct. Achève une proie faible, vise souvent le point faible, sinon au hasard
    public class RandomBrain : EnemyBrain
    {
        public const int WeakPointChance = 60;

        public override EnemyDecision Decide(Enemy self, Character target, IRandom rng)
        {
            var options = Offensive(Usable(self));
            if (options.Count == 0) return new EnemyDecision(null);

            var finisher = Finisher(self, target, options);
            if (finisher != null) return new EnemyDecision(finisher, $"{self.Name} sent que {target.Name} faiblit !");

            var weak = WeakPoint(target, options);
            if (weak != null && rng.Chance(WeakPointChance)) return new EnemyDecision(weak, $"{self.Name} flaire un point faible !");

            return new EnemyDecision(options[rng.Next(options.Count)]);
        }
    }
}
