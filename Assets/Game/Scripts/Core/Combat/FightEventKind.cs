using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    public enum FightEventKind
    {
        Started,
        Action,
        Info,
        SwitchRequired,
        ActiveChanged,
        EnemyChanged,
        Ended
    }
}
