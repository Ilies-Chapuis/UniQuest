using System.Collections.Generic;
using UnityEngine;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Game
{
    // Un marchand
    public class MerchantNPC : NPC
    {
        [Tooltip("Ce qu'il vend (le prix est celui de la fiche de l'objet : champ Price)")]
        [SerializeField] private ItemData[] stock = new ItemData[0];
        [Tooltip("Ids de secours si les fiches sont perdues")]
        [SerializeField] private string[] stockIds = new string[0];

        protected override void AfterTalk(bool firstTime)
        {
            if (World == null) return;
            World.OpenShop(new Shop(speaker, Stock(), Session.State.Inventory));
        }

        // Les fiches, retrouvées par id si une référence est perdue
        private List<ItemData> Stock()
        {
            var list = new List<ItemData>();
            for (int i = 0; i < Mathf.Max(stock.Length, stockIds.Length); i++)
            {
                ItemData item = null;
                if (i < stock.Length)
                {
                    item = stock[i];
                }
                if (item == null && i < stockIds.Length && Session.Database != null) item = Session.Database.FindItem(stockIds[i]);
                if (item != null) list.Add(item);
            }
            return list;
        }

        // Utilisé par le générateur
        public void SetStock(ItemData[] items, string[] ids = null)
        {
            stock = items;
            stockIds = ids ?? new string[0];
        }
    }
}
