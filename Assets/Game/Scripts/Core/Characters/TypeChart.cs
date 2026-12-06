using UniQuest.Contracts;

namespace UniQuest.Core
{
    public static class TypeChart
    {
        public const float SuperEffectiveMultiplier = 1.5f;
        public const float NotVeryEffectiveMultiplier = 0.6f;

        private static readonly ElementType[] Cycle =
            { ElementType.Lumiere, ElementType.Chair, ElementType.Alchimie, ElementType.Fer };

        public static Effectiveness GetEffectiveness(ElementType attack, ElementType target)
        {
            int a = System.Array.IndexOf(Cycle, attack);
            int t = System.Array.IndexOf(Cycle, target);
            if (a < 0 || t < 0) return Effectiveness.Normal;
            if ((a + 1) % Cycle.Length == t) return Effectiveness.SuperEffective;
            if ((t + 1) % Cycle.Length == a) return Effectiveness.NotVeryEffective;
            return Effectiveness.Normal;
        }

        public static float GetMultiplier(ElementType attack, ElementType target)
        {
            switch (GetEffectiveness(attack, target))
            {
                case Effectiveness.SuperEffective: return SuperEffectiveMultiplier;
                case Effectiveness.NotVeryEffective: return NotVeryEffectiveMultiplier;
                default: return 1f;
            }
        }

        // Nom affiché
        public static string DisplayName(this ElementType type)
        {
            switch (type)
            {
                case ElementType.Lumiere: return "Lumière";
                case ElementType.Chair: return "Chair";
                case ElementType.Alchimie: return "Alchimie";
                case ElementType.Fer: return "Fer";
                default: return "Neutre";
            }
        }
    }
}
