using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // XP pour le niveau suivant
    public static class ExperienceCurve
    {
        public static int Required(int level)
        {
            return 20 + level * 15 + level * level * 2;
        }
    }
}
