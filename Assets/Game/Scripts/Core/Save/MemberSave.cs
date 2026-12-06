using System;
using System.Collections.Generic;

namespace UniQuest.Core
{
    [Serializable]
    public class MemberSave
    {
        public string id;
        public string name;
        public int level;
        public int xp;
        public int hp;
        public int mp;
        public int weaponLevel;
    }
}
