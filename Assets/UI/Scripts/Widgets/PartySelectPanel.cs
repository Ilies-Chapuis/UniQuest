using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Panneau "choisis un membre de l'équipe"
    public class PartySelectPanel : MenuPanel
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private Transform listContainer;
        [SerializeField] private PartyMemberButton memberPrefab;

        private Action<ICombatant> onPicked;
        private Action onCancelled;
        private bool cancellable;

        // Ouvre le choix d'un membre
        public void Show(string title, IReadOnlyList<ICombatant> members, Func<ICombatant, bool> canPick,
                         Action<ICombatant> picked, bool allowCancel, Action cancelled = null,
                         ICombatant active = null, string hint = null)
        {
            onPicked = picked;
            onCancelled = cancelled;
            cancellable = allowCancel;
            closeOnCancel = allowCancel;

            if (titleText != null) titleText.text = title;
            if (hintText != null)
            {
                hintText.gameObject.SetActive(!string.IsNullOrEmpty(hint));
                hintText.text = hint;
            }

            UINavigation.ClearChildren(listContainer);
            var selectables = new List<Selectable>();
            Selectable first = null;

            foreach (var m in members)
            {
                var row = Instantiate(memberPrefab, listContainer);
                bool ok = canPick == null || canPick(m);
                row.Setup(m, ok, m == active);
                row.OnChosen += HandleChosen;
                selectables.Add(row.Button);
                if (ok && first == null) first = row.Button;
            }

            UINavigation.Vertical(selectables);
            firstSelected = first;

            if (IsOpen) SelectDefault();
            else Open();
        }

        private void HandleChosen(ICombatant member)
        {
            var callback = onPicked;
            onPicked = null;
            onCancelled = null;
            Close();
            callback?.Invoke(member);
        }

        protected override void HandleCancel()
        {
            if (!cancellable) return;
            var callback = onCancelled;
            onPicked = null;
            onCancelled = null;
            Close();
            callback?.Invoke();
        }
    }
}
