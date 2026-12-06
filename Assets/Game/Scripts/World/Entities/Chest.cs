using System.Collections.Generic;
using UnityEngine;
using UniQuest.Data;

namespace UniQuest.Game
{
    // Un coffre
    public class Chest : MapEntity
    {
        [Tooltip("Identifiant unique (sauvegardé)")]
        [SerializeField] private string chestId = "coffre";
        [Tooltip("Pièces d'or dans le coffre (0 = aucune)")]
        [SerializeField] private int gold;
        [SerializeField] private ItemCost[] contents = new ItemCost[0];
        [Tooltip("Optionnel : clé nécessaire")]
        [SerializeField] private ItemData requiredKey;
        [SerializeField] private bool consumeKey = true;
        [SerializeField] private Sprite closedSprite;
        [SerializeField] private Sprite openSprite;

        private bool IsOpened
        {
            get { return Session.State.IsChestOpened(chestId); }
        }

        public override void Refresh()
        {
            if (spriteRenderer != null) {
                if (IsOpened)
                {
                    spriteRenderer.sprite = openSprite;
                }
                else
                {
                    spriteRenderer.sprite = closedSprite;
                }
            }
        }

        public override void Interact(UniQuest.Gameplay.PlayerController player)
        {
            if (IsOpened)
            {
                Say("", new[] { "Le coffre est vide. Il a quand même une drôle d'odeur." });
                return;
            }

            var inventory = Session.State.Inventory;
            if (requiredKey != null && !inventory.Has(requiredKey.id))
            {
                Say("", new[] { "Le coffre est verrouillé.", $"Il faudrait {requiredKey.displayName}..." });
                return;
            }

            var found = new List<string>();
            if (requiredKey != null)
            {
                found.Add($"Vous utilisez {requiredKey.displayName}.");
                if (consumeKey) inventory.Remove(requiredKey.id, 1);
            }

            if (gold > 0)
            {
                inventory.AddGold(gold);
                found.Add($"Vous trouvez {gold} pièces d'or !");
            }

            foreach (var c in contents)
            {
                if (c.item == null || c.quantity <= 0) continue;
                inventory.Add(c.item, c.quantity);
                if (c.quantity > 1)
                {
                    found.Add($"Vous trouvez {c.item.displayName} ×{c.quantity} !");
                }
                else
                {
                    found.Add($"Vous trouvez {c.item.displayName} !");
                }
            }
            if (found.Count == 0) found.Add("Il n'y a rien dedans. Quelqu'un est passé avant vous.");

            Session.State.MarkChestOpened(chestId);
            Refresh();
            Say("", found.ToArray());
        }

        // Utilisé par le générateur
        public void Configure(string id, int goldInside, ItemCost[] items, ItemData key, Sprite closed, Sprite open)
        {
            chestId = id;
            gold = goldInside;
            contents = items;
            requiredKey = key;
            closedSprite = closed;
            openSprite = open;
        }
    }
}
