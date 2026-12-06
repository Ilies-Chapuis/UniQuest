using System;
using System.Collections.Generic;

namespace UniQuest.Contracts
{
    public struct ActionResult
    {
        public ICombatant Actor;
        public ICombatant Target;
        public string ActionName;
        public int Damage;
        public bool IsMiss;
        public bool IsCritical;
        public Effectiveness Effectiveness;
        public string CustomMessage;
    }
}
