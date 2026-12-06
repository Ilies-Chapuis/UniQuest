using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UniQuest.UI
{
    // Base de tous les panneaux
    public class MenuPanel : MonoBehaviour
    {
        private static readonly List<MenuPanel> openStack = new List<MenuPanel>();

        [Tooltip("Bouton sélectionné à l'ouverture. Vide = premier bouton actif trouvé dans le panneau.")]
        [SerializeField] protected Selectable firstSelected;
        [Tooltip("Empêche le joueur de bouger sur la carte tant que le panneau est ouvert")]
        [SerializeField] private bool blocksGameplay = true;
        [Tooltip("Échap ferme ce panneau")]
        [SerializeField] protected bool closeOnCancel = true;

        private GameObject selectionBeforeOpen;
        private GameObject lastSelectedInside;

        public bool IsOpen { get; private set; }
        public bool IsTopmost
        {
            get { return openStack.Count > 0 && openStack[openStack.Count - 1] == this; }
        }

        protected int OpenedFrame { get; private set; } = -1;

        public event Action OnOpened;
        public event Action OnClosed;

        public static bool AnyOpen
        {
            get { return openStack.Count > 0; }
        }

        public void Open()
        {
            if (IsOpen) return;

            if (EventSystem.current != null)
            {
                selectionBeforeOpen = EventSystem.current.currentSelectedGameObject;
            }
            else
            {
                selectionBeforeOpen = null;
            }
            gameObject.SetActive(true);
            IsOpen = true;
            OpenedFrame = Time.frameCount;
            openStack.Add(this);
            if (blocksGameplay) UIState.Push();

            HandleOpened();
            SelectDefault();
            OnOpened?.Invoke();
        }

        public void Close()
        {
            if (!IsOpen) return;

            HandleClosing();
            IsOpen = false;
            openStack.Remove(this);
            if (blocksGameplay) UIState.Pop();
            gameObject.SetActive(false);

            if (EventSystem.current != null && selectionBeforeOpen != null && selectionBeforeOpen.activeInHierarchy)
                EventSystem.current.SetSelectedGameObject(selectionBeforeOpen);

            OnClosed?.Invoke();
        }

        // Appelé juste après l'ouverture
        protected virtual void HandleOpened() { }

        // Appelé juste avant la fermeture
        protected virtual void HandleClosing() { }

        // Appelé quand Échap est pressé sur ce panneau
        protected virtual void HandleCancel()
        {
            Close();
        }

        // Sélectionne le bouton par défaut
        public void SelectDefault()
        {
            if (EventSystem.current == null) return;

            GameObject target = null;
            if (firstSelected != null && firstSelected.gameObject.activeInHierarchy && firstSelected.interactable)
                target = firstSelected.gameObject;
            else
                target = FindFirstSelectable();

            Select(target);
        }

        public void Select(GameObject target)
        {
            if (EventSystem.current == null) return;
            EventSystem.current.SetSelectedGameObject(null);
            if (target != null) EventSystem.current.SetSelectedGameObject(target);
        }

        protected GameObject FindFirstSelectable()
        {
            foreach (var s in GetComponentsInChildren<Selectable>())
                if (s.interactable && s.gameObject.activeInHierarchy && s.navigation.mode != Navigation.Mode.None)
                    return s.gameObject;
            return null;
        }

        protected virtual void Update()
        {
            if (!IsOpen || !IsTopmost) return;

            KeepSelectionAlive();

            if (closeOnCancel && Time.frameCount != OpenedFrame && UIInput.TryConsumeCancel())
                HandleCancel();
        }

        // Garde une sélection active
        private void KeepSelectionAlive()
        {
            var es = EventSystem.current;
            if (es == null) return;

            var current = es.currentSelectedGameObject;
            if (current != null && current.activeInHierarchy && current.transform.IsChildOf(transform))
            {
                lastSelectedInside = current;
                return;
            }

            if (lastSelectedInside != null && lastSelectedInside.activeInHierarchy
                && lastSelectedInside.transform.IsChildOf(transform))
                Select(lastSelectedInside);
            else
                SelectDefault();
        }

        protected virtual void OnDisable()
        {
            if (IsOpen)
            {
                IsOpen = false;
                openStack.Remove(this);
                if (blocksGameplay) UIState.Pop();
            }
        }

        // Ferme tout
        public static void CloseAll()
        {
            for (int i = openStack.Count - 1; i >= 0; i--)
                if (openStack[i] != null) openStack[i].Close();
            openStack.Clear();
        }
    }
}
