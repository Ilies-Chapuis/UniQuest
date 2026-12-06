using System;
using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    [Serializable]
    public struct DropEntry
    {
        public ItemData item;
        [Range(0, 100)] public int chance;
        public int min;
        public int max;
    }
}
