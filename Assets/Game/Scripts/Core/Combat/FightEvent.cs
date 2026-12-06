using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Un événement du combat
    public class FightEvent
    {
        public FightEventKind Kind;
        public ActionResult Action;
        public string Message;
        public PlayerCharacter Member;
        public FightOutcome Outcome;
        public Enemy Enemy;

        public override string ToString()
        {
            if (Message != null)
            {
                return Kind + ": " + Message;
            }
            return Kind.ToString();
        }
    }
}
