using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // L'IA des ennemis (pattern Strategy : un cerveau par type d'ennemi)
    public abstract class EnemyBrain
    {
        // Choisit l'attaque et explique le choix
        public abstract EnemyDecision Decide(Enemy self, Character target, IRandom rng);

        // Raccourci : seulement l'attaque
        public Attack Choose(Enemy self, Character target, IRandom rng)
        {
            return Decide(self, target, rng).Attack;
        }

        public static EnemyBrain Create(EnemyBrainKind kind)
        {
            switch (kind)
            {
                case EnemyBrainKind.Aggressive: return new AggressiveBrain();
                case EnemyBrainKind.Boss: return new BossBrain();
                default: return new RandomBrain();
            }
        }

        // Les attaques que l'ennemi peut lancer maintenant
        protected static List<Attack> Usable(Enemy self)
        {
            var list = new List<Attack>();
            foreach (var a in self.AttackList)
                if (a.CanBeUsedBy(self)) list.Add(a);
            return list;
        }

        protected static List<Attack> Offensive(List<Attack> attacks)
        {
            return attacks.FindAll(a => !a.TargetsSelf);
        }

        // Une attaque qui devrait mettre la cible KO
        protected static Attack Finisher(Enemy self, Character target, List<Attack> attacks)
        {
            foreach (var a in attacks)
                if (DamageCalculator.ExpectedDamage(self, target, a) >= target.CurrentHP) return a;
            return null;
        }

        // Une attaque super efficace contre le type de la cible
        protected static Attack WeakPoint(Character target, List<Attack> attacks)
        {
            foreach (var a in attacks)
                if (TypeChart.GetEffectiveness(a.Type, target.Type) == Effectiveness.SuperEffective) return a;
            return null;
        }

        // L'attaque aux dégâts attendus les plus hauts
        protected static Attack Strongest(Enemy self, Character target, List<Attack> attacks)
        {
            Attack best = null;
            float bestScore = -1f;
            foreach (var a in attacks)
            {
                float score = DamageCalculator.ExpectedDamage(self, target, a);
                if (score > bestScore) { best = a; bestScore = score; }
            }
            return best;
        }
    }
}
