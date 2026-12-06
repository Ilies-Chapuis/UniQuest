using System;
using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    [Serializable]
    public struct EncounterEntry
    {
        public EnemyData enemy;
        [Tooltip("Plus le poids est grand, plus la rencontre est fréquente")]
        public int weight;
    }
}
