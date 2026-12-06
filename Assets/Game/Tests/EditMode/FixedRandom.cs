using System.Collections.Generic;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Tests
{
    // Un faux générateur qui renvoie toujours la même valeur
    public class FixedRandom : IRandom
    {
        private readonly int value;
        private readonly double fraction;

        // Valeur fixe
        public FixedRandom(int value, double fraction = 0.999999)
        {
            this.value = value;
            this.fraction = fraction;
        }

        public int Next(int maxExclusive)
        {
            return System.Math.Min(value, maxExclusive - 1);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return minInclusive;
        }

        public double NextDouble()
        {
            return fraction;
        }

        public bool Chance(int percent)
        {
            return Next(100) < percent;
        }
    }
}
