using System;
using System.Collections.Generic;

namespace UniQuest.Contracts
{
    // Sauvegarde vue par l'UI
    public interface ISaveService
    {
        int SlotCount { get; }
        IReadOnlyList<SaveSlotInfo> GetSlots();
        bool Save(int slotIndex);
        bool Load(int slotIndex);
        bool HasAnySave { get; }
        int LastUsedSlot { get; }
    }
}
