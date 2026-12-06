using System;

namespace UniQuest.Core
{
    // Toute source de hasard
    public interface IRandom
    {
        // Entier dans [0, maxExclusive[
        int Next(int maxExclusive);

        // Entier dans [minInclusive, maxExclusive[
        int Range(int minInclusive, int maxExclusive);

        // Réel dans [0, 1[
        double NextDouble();

        // Vrai avec une probabilité de percent %
        bool Chance(int percent);
    }
}
