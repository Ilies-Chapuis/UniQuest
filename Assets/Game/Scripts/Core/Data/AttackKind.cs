using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    public enum AttackKind
    {
        [Tooltip("Attaque physique, gratuite")]
        Physical,
        [Tooltip("Sort offensif, coûte des PM")]
        Magic,
        [Tooltip("Sort de soin sur le lanceur, coûte des PM")]
        Healing
    }
}
