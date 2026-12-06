using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Choix de la cible
    public class TargetMenu : MenuPanel
    {
        [SerializeField] private Button[] buttons = new Button[0];
        [SerializeField] private TMP_Text[] labels = new TMP_Text[0];
        [Tooltip("La flèche qui pointe l'ennemi visé")]
        [SerializeField] private RectTransform pointer;

        private readonly List<ICombatant> targets = new List<ICombatant>();
        private Func<ICombatant, BattlerView> viewFor;
        private Action<ICombatant> onPicked;
        private Action onCancel;
        private bool listenersAdded;

        public void Show(IReadOnlyList<ICombatant> enemies, Func<ICombatant, BattlerView> views,
                         Action<ICombatant> picked, Action cancelled)
        {
            if (!listenersAdded)
            {
                listenersAdded = true;
                for (int i = 0; i < buttons.Length; i++)
                {
                    int index = i;
                    buttons[i].onClick.AddListener(() => Pick(index));
                }
            }

            targets.Clear();
            foreach (var e in enemies) if (e != null && !e.IsKO) targets.Add(e);
            viewFor = views;
            onPicked = picked;
            onCancel = cancelled;

            var selectables = new List<Selectable>();
            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = i < targets.Count;
                buttons[i].gameObject.SetActive(used);
                if (!used) continue;
                if (i < labels.Length && labels[i] != null) labels[i].text = targets[i].Name;
                selectables.Add(buttons[i]);
            }
            UINavigation.Vertical(selectables);
            if (selectables.Count > 0)
            {
                firstSelected = selectables[0];
            }
            else
            {
                firstSelected = null;
            }
            Open();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen || pointer == null) return;

            GameObject selected = null;
            if (EventSystem.current != null)
            {
                selected = EventSystem.current.currentSelectedGameObject;
            }
            int index = -1;
            for (int i = 0; i < buttons.Length && i < targets.Count; i++)
                if (buttons[i].gameObject == selected) index = i;

            BattlerView view = null;
            if (index >= 0 && viewFor != null)
            {
                view = viewFor(targets[index]);
            }
            pointer.gameObject.SetActive(view != null);
            if (view != null)
            {
                var r = view.Rect;
                pointer.position = r.TransformPoint(new Vector3(0f, r.rect.height + 8f, 0f));
            }
        }

        protected override void HandleClosing()
        {
            if (pointer != null) pointer.gameObject.SetActive(false);
        }

        protected override void HandleCancel()
        {
            var cancel = onCancel;
            onCancel = null;
            onPicked = null;
            Close();
            cancel?.Invoke();
        }

        private void Pick(int index)
        {
            if (index < 0 || index >= targets.Count) return;
            var target = targets[index];
            var picked = onPicked;
            onPicked = null;
            onCancel = null;
            Close();
            picked?.Invoke(target);
        }
    }
}
