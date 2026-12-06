using System;
using System.Collections.Generic;
using UnityEngine;

namespace UniQuest.Contracts
{
    // L'équipe vue par l'UI
    public interface IParty
    {
        IReadOnlyList<ICombatant> Members { get; }
        event Action OnPartyChanged;
    }
}
