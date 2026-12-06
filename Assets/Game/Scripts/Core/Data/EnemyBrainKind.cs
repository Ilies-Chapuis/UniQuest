using System;
using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    public enum EnemyBrainKind
    {
        [Tooltip("Choisit une attaque au hasard")]
        Random,
        [Tooltip("Choisit l'attaque qui fait le plus mal")]
        Aggressive,
        [Tooltip("Se soigne quand il est blessé, sinon frappe fort")]
        Boss
    }
}
