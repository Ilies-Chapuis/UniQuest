using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // L'équipe en formation
    public class PartyLineup : MonoBehaviour
    {
        [Tooltip("Une place par membre possible (dans l'ordre de l'équipe)")]
        [SerializeField] private BattlerView[] slots = new BattlerView[0];
        [Tooltip("Décalage du membre actif : vers la gauche, vers l'ennemi")]
        [SerializeField] private Vector2 stepForward = new Vector2(-80f, 0f);

        private readonly List<ICombatant> team = new List<ICombatant>();
        private ICombatant active;

        // Place toute l'équipe
        public void Bind(IReadOnlyList<ICombatant> members, ICombatant activeMember)
        {
            team.Clear();
            active = activeMember;
            for (int i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (slot == null) continue;
                bool used = members != null && i < members.Count;
                slot.gameObject.SetActive(used);
                if (!used) continue;

                var m = members[i];
                team.Add(m);
                slot.Bind(m);
                // Celui qui combat fait un pas en avant
                if (m == active)
                {
                    slot.PlaceAt(stepForward);
                }
                else
                {
                    slot.PlaceAt(Vector2.zero);
                }
                if (m.IsKO) slot.ShowDown(true);
            }
        }

        // Le membre actif change
        public IEnumerator SetActive(ICombatant newActive)
        {
            var previous = ViewFor(active);
            var next = ViewFor(newActive);
            active = newActive;
            if (previous != null && previous != next)
            {
                var back = previous.StepTo(Vector2.zero);
                StartCoroutine(back);
            }
            if (next != null)
            {
                next.ShowDown(newActive.IsKO);
                yield return next.StepTo(stepForward);
            }
        }

        // Le sprite d'un membre de l'équipe
        public BattlerView ViewFor(ICombatant member)
        {
            if (member == null) return null;
            foreach (var slot in slots)
                if (slot != null && slot.gameObject.activeSelf && slot.Combatant == member) return slot;
            return null;
        }

        // Debout ou au sol selon les PV
        public void RefreshKO()
        {
            foreach (var slot in slots)
                if (slot != null && slot.gameObject.activeSelf && slot.Combatant != null)
                    slot.ShowDown(slot.Combatant.IsKO);
        }
    }
}
