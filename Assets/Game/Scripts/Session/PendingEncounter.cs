using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UniQuest.Contracts;
using UniQuest.Core;
using UniQuest.Data;
using UniQuest.UI;

namespace UniQuest.Game
{
    // Un combat demandé par la carte
    public class PendingEncounter
    {
        public EnemyData Enemy;
        public List<EnemyData> Group = new List<EnemyData>();
        public string MapEnemyId;
        public string Speaker;
        public string[] VictoryLines;
        public bool IsFinal;
    }
}
