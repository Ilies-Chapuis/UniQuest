using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Résultat d'un objet utilisé
    public struct ItemUseResult
    {
        public bool Success;
        public int HPGained;
        public int MPGained;
        public string Message;

        public static ItemUseResult Fail(string message)
        {
            return new ItemUseResult { Success = false, Message = message };
        }
    }
}
