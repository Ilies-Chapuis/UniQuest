using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Les ennemis à l'écran
    public class EnemyFormation : MonoBehaviour
    {
        [SerializeField] private BattlerView[] slots = new BattlerView[0];

        [Header("Places (repère : bas-gauche de l'écran, pied du sprite)")]
        [SerializeField] private Vector2 single = new Vector2(250, 196);
        [SerializeField] private Vector2[] pair = { new Vector2(160, 236), new Vector2(350, 186) };
        [SerializeField] private Vector2[] trio = { new Vector2(130, 262), new Vector2(330, 238), new Vector2(225, 160) };

        [Header("Taille des pixels")]
        [SerializeField] private int singleScale = 4;
        [SerializeField] private int singleEliteScale = 5;
        [SerializeField] private int groupScale = 3;
        [SerializeField] private int groupEliteScale = 4;

        private readonly List<ICombatant> enemies = new List<ICombatant>();

        public void Bind(IReadOnlyList<ICombatant> group, System.Func<ICombatant, bool> isElite)
        {
            enemies.Clear();
            int count;
            if (group == null)
            {
                count = 0;
            }
            else
            {
                count = Mathf.Min(group.Count, slots.Length);
            }
            for (int i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (slot == null) continue;
                bool used = i < count;
                slot.gameObject.SetActive(used);
                if (!used) continue;

                var e = group[i];
                enemies.Add(e);
                slot.SetHome(PlaceFor(count, i));
                if (count == 1) slot.SetScales(singleScale, singleEliteScale);
                else slot.SetScales(groupScale, groupEliteScale);
                slot.Bind(e, isElite != null && isElite(e));
                if (e.IsKO) slot.gameObject.SetActive(false);
            }
        }

        // Ennemi évolué : nouveau sprite
        public void Rebind(ICombatant enemy, bool elite)
        {
            var view = ViewFor(enemy);
            if (view != null) view.Bind(enemy, elite);
        }

        public BattlerView ViewFor(ICombatant enemy)
        {
            if (enemy == null) return null;
            foreach (var slot in slots)
                if (slot != null && slot.gameObject.activeSelf && slot.Combatant == enemy) return slot;
            return null;
        }

        private Vector2 PlaceFor(int count, int index)
        {
            if (count <= 1) return single;
            Vector2[] places = trio;
            if (count == 2)
            {
                places = pair;
            }
            if (index < places.Length)
            {
                return places[index];
            }
            else
            {
                return single;
            }
        }

    }
}
