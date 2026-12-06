using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Ce que l'ennemi a décidé, et pourquoi (affiché dans le combat)
    public struct EnemyDecision
    {
        public Attack Attack;
        public string Reason;   // null = rien à annoncer

        public EnemyDecision(Attack attack, string reason = null)
        {
            Attack = attack;
            Reason = reason;
        }
    }
}
