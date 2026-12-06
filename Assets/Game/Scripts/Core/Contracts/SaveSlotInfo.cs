using System;
using System.Collections.Generic;

namespace UniQuest.Contracts
{
    // Résumé d'un emplacement de sauvegarde
    public struct SaveSlotInfo
    {
        public int Index;
        public bool IsEmpty;
        public string ZoneName;
        public DateTime SavedAt;
        public TimeSpan PlayTime;
        public int Seed;
        public string PartySummary;
    }
}
