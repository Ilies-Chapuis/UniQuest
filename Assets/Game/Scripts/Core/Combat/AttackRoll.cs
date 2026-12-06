using System;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Résultat brut d'une attaque, avant d'être appliqué
    public struct AttackRoll
    {
        public bool Hit;
        public bool Critical;
        public Effectiveness Effectiveness;
        public int Damage;
    }
}
