using System;
using System.Collections.Generic;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Un marchand
    public class Shop : IShop
    {
        private readonly Inventory inventory;
        private readonly List<IShopOffer> offers = new List<IShopOffer>();

        public string MerchantName { get; }
        public int Gold
        {
            get { return inventory.Gold; }
        }

        public IReadOnlyList<IShopOffer> Offers
        {
            get { return offers; }
        }

        // Le marchand rachète à moitié prix (pas les clés)
        public IReadOnlyList<IShopOffer> SellOffers
        {
            get
            {
                var list = new List<IShopOffer>();
                foreach (var slot in inventory.Slots)
                    if (slot.Data.price > 0 && slot.Category != ItemCategory.Key)
                        list.Add(new Offer(slot.Data, inventory, SellPrice(slot.Data)));
                return list;
            }
        }

        public static int SellPrice(ItemData item)
        {
            return Math.Max(1, item.price / 2);
        }

        public event Action OnChanged;

        public Shop(string merchantName, IEnumerable<ItemData> stock, Inventory inventory)
        {
            MerchantName = merchantName;
            this.inventory = inventory;
            foreach (var item in stock)
                if (item != null && item.price > 0) offers.Add(new Offer(item, inventory));
        }

        public bool Buy(IShopOffer offer)
        {
            var o = offer as Offer;
            if (o == null || !inventory.SpendGold(o.Price)) return false;
            inventory.Add(o.Data, 1);
            OnChanged?.Invoke();
            return true;
        }

        public bool Sell(IShopOffer offer)
        {
            var o = offer as Offer;
            if (o == null || !inventory.Remove(o.Data.id, 1)) return false;
            inventory.AddGold(o.Price);
            OnChanged?.Invoke();
            return true;
        }

        private class Offer : IShopOffer
        {
            private readonly Inventory inventory;
            public ItemData Data { get; }
            public IItemInfo Item { get; }
            public int Price { get; }
            public int Owned
            {
                get { return inventory.Count(Data.id); }
            }

            public Offer(ItemData data, Inventory inventory, int price = -1)
            {
                Data = data;
                if (price < 0)
                {
                    Price = data.price;
                }
                else
                {
                    Price = price;
                }
                this.inventory = inventory;
                Item = new InventorySlot(data, 1);
            }
        }
    }
}
