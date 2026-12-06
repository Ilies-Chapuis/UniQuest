using System;
using System.Collections.Generic;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // L'équipe du joueur
    public class Party : IParty
    {
        public const int MaxSize = 4;

        private readonly List<PlayerCharacter> members = new List<PlayerCharacter>();

        public IReadOnlyList<ICombatant> Members
        {
            get { return members; }
        }

        public IReadOnlyList<PlayerCharacter> PlayerMembers
        {
            get { return members; }
        }

        public event Action OnPartyChanged;

        public PlayerCharacter Leader
        {
            get { return members.Find(m => !m.IsKO); }
        }

        public bool IsWiped
        {
            get { return members.TrueForAll(m => m.IsKO); }
        }

        public bool Contains(string characterId)
        {
            return members.Exists(m => m.Data.id == characterId);
        }

        public bool Contains(PlayerCharacter member)
        {
            return members.Contains(member);
        }

        public bool Add(PlayerCharacter member)
        {
            if (member == null || members.Count >= MaxSize || Contains(member.Data.id)) return false;
            members.Add(member);
            OnPartyChanged?.Invoke();
            return true;
        }

        public void Clear()
        {
            members.Clear();
            OnPartyChanged?.Invoke();
        }

        // Soigne tout le monde, KO compris
        public void RestoreAll()
        {
            foreach (var m in members) m.FullRestore();
            OnPartyChanged?.Invoke();
        }

        // Efface les bonus de combat
        public void ClearBoosts()
        {
            foreach (var m in members) m.ClearBoosts();
        }

        public void NotifyChanged()
        {
            OnPartyChanged?.Invoke();
        }
    }
}
