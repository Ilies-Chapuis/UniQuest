using System;
using System.Collections.Generic;

namespace UniQuest.Core
{
    // Ce qu'on écrit dans le fichier de sauvegarde
    [Serializable]
    public class SaveData
    {
        public int version = 1;

        public int seed;
        public string rngState;

        public string zoneName;
        public int playerX;
        public int playerY;
        public int facingX;
        public int facingY = -1;
        public int stepsSinceEncounter;
        public int encounterDraws;

        public List<MemberSave> party = new List<MemberSave>();
        public List<ItemSave> inventory = new List<ItemSave>();
        public int gold;
        public List<string> openedChests = new List<string>();
        public List<string> defeatedMapEnemies = new List<string>();
        public List<string> flags = new List<string>();

        public float playTimeSeconds;
        public string savedAtIso;
    }
}
