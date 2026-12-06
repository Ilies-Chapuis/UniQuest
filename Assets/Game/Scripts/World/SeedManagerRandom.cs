using System.Collections.Generic;
using System;
using System.Collections;
using UnityEngine;
using UniQuest.Core;
using UniQuest.Gameplay;
using UniQuest.UI;

namespace UniQuest.Game
{
    // Le SeedManager vu comme un IRandom
    public class SeedManagerRandom : IRandom
    {
        private readonly SeedManager seeds;

        public SeedManagerRandom(SeedManager seedManager)
        {
            seeds = seedManager;
        }

        private IRandom Fallback
        {
            get { return GameSession.Instance.State.Rng; }
        }

        public int Next(int maxExclusive)
        {
            if (seeds != null)
            {
                return seeds.GetRandomNumber(maxExclusive);
            }
            else
            {
                return Fallback.Next(maxExclusive);
            }
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (seeds != null)
            {
                return seeds.GetRandomRange(minInclusive, maxExclusive);
            }
            else
            {
                return Fallback.Range(minInclusive, maxExclusive);
            }
        }

        public double NextDouble()
        {
            if (seeds != null)
            {
                return seeds.GetRandomValue();
            }
            else
            {
                return Fallback.NextDouble();
            }
        }

        public bool Chance(int percent)
        {
            if (seeds != null)
            {
                return seeds.RollChance(percent);
            }
            else
            {
                return Fallback.Chance(percent);
            }
        }
    }
}
