using System;
using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    // Les ennemis qu'on peut croiser dans une zone
    [CreateAssetMenu(menuName = "UniQuest/Table de rencontres", fileName = "Encounters_")]
    public class EncounterTable : ScriptableObject
    {
        [Tooltip("Chance (%) de rencontre à chaque pas dans les hautes herbes")]
        [Range(0, 100)] public int chancePerStep = 8;
        [Tooltip("Pas minimum entre deux rencontres (évite deux combats d'affilée)")]
        public int minStepsBetween = 4;
        public EncounterEntry[] entries = new EncounterEntry[0];

        [Header("Meute")]
        [Tooltip("Nombre minimum d'ennemis dans une rencontre")]
        [Range(1, 3)] public int minGroup = 1;
        [Tooltip("Nombre maximum d'ennemis dans une rencontre")]
        [Range(1, 3)] public int maxGroup = 1;
        [Tooltip("Chance (%) d'un ennemi de plus, pour chaque place au-delà du minimum")]
        [Range(0, 100)] public int extraChance = 40;
        [Tooltip("Les ennemis évolués (ex. l'amas) arrivent seuls")]
        public bool elitesAlone = true;

        // Tire un groupe
        public System.Collections.Generic.List<EnemyData> PickGroup(IRandom rng)
        {
            var group = new System.Collections.Generic.List<EnemyData>();
            int min = Mathf.Clamp(minGroup, 1, 3);
            int max = Mathf.Clamp(Mathf.Max(maxGroup, min), 1, 3);
            int size = min;
            while (size < max && rng.Chance(extraChance)) size++;

            var first = Pick(rng);
            if (first == null) return group;
            group.Add(first);
            if (elitesAlone && first.isElite) return group;

            int tries = 0;
            while (group.Count < size && tries++ < 10)
            {
                var next = Pick(rng);
                if (next == null) break;
                if (elitesAlone && (next.isElite || next.isBoss)) continue;
                group.Add(next);
            }
            return group;
        }

        // Tire un ennemi au hasard selon les poids
        public EnemyData Pick(IRandom rng)
        {
            int total = 0;
            foreach (var e in entries) if (e.enemy != null && e.weight > 0) total += e.weight;
            if (total <= 0) return null;

            int roll = rng.Next(total);
            foreach (var e in entries)
            {
                if (e.enemy == null || e.weight <= 0) continue;
                if (roll < e.weight) return e.enemy;
                roll -= e.weight;
            }
            return null;
        }
    }
}
