using System;

namespace UniQuest.Core
{
    // Le système de seed
    public sealed class SeededRandom : IRandom
    {
        public int Seed { get; }

        public ulong State { get; private set; }

        public SeededRandom(int seed)
        {
            Seed = seed;
            State = Mix((ulong)(uint)seed ^ 0x9E3779B97F4A7C15UL);
        }

        // Recrée un générateur à un point précis de sa suite
        public SeededRandom(int seed, ulong state)
        {
            Seed = seed;
            State = state;
        }

        // Crée une seed au hasard
        public static int NewSeed()
        {
            unchecked { return (int)Mix((ulong)DateTime.Now.Ticks) & 0x7FFFFFFF; }
        }

        private ulong NextULong()
        {
            unchecked
            {
                State += 0x9E3779B97F4A7C15UL;
                return Mix(State);
            }
        }

        private static ulong Mix(ulong z)
        {
            unchecked
            {
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0) throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            return (int)(NextULong() % (ulong)maxExclusive);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            return minInclusive + Next(maxExclusive - minInclusive);
        }

        public double NextDouble()
        {
            return (NextULong() >> 11) * (1.0 / (1UL << 53));
        }

        public bool Chance(int percent)
        {
            if (percent <= 0) return false;
            if (percent >= 100) return true;
            return Next(100) < percent;
        }
    }
}
