using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Le menu "Objet" en combat
    public class FightItemMenu : MenuPanel
    {
        [SerializeField] private Transform listContainer;
        [SerializeField] private ItemRowButton itemPrefab;
        [SerializeField] private TMP_Text descriptionText;

        public event Action<IItemInfo> OnItemChosen;

        public static List<IItemInfo> Usable(IInventory inventory)
        {
            var list = new List<IItemInfo>();
            if (inventory == null) return list;
            foreach (var item in inventory.Items)
                if (item.UsableInFight && item.Quantity > 0) list.Add(item);
            return list;
        }

        public void Show(IInventory inventory)
        {
            UINavigation.ClearChildren(listContainer);
            var selectables = new List<Selectable>();
            IItemInfo firstItem = null;

            foreach (var item in Usable(inventory))
            {
                var row = Instantiate(itemPrefab, listContainer);
                row.Setup(item);
                row.OnChosen += HandleChosen;
                row.OnHighlighted += ShowDescription;
                selectables.Add(row.Button);
                if (firstItem == null) firstItem = item;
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
            if (firstItem != null) ShowDescription(firstItem);
            Open();
        }

        private void ShowDescription(IItemInfo item)
        {
            if (descriptionText != null && item != null) descriptionText.text = item.Description;
        }

        private void HandleChosen(IItemInfo item)
        {
            Close();
            OnItemChosen?.Invoke(item);
        }
    }
}
