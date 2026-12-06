using System;
using System.Collections.Generic;

namespace UniQuest.Contracts
{
    public struct FightOutcome
    {
        public bool PlayerWon;
        public bool PlayerFled;
        public int ExperienceGained;
        public List<string> LevelUps;    // « Trochu passe au niveau 3 ! », gains de stats, attaques apprises
        public int GoldGained;
        public IReadOnlyList<IItemInfo> Drops;
    }
}
