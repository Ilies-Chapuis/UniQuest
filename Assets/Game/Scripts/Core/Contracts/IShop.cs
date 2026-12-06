using System;
using System.Collections.Generic;

namespace UniQuest.Contracts
{
    // Un marchand, vu par l'UI
    public interface IShop
    {
        string MerchantName { get; }
        int Gold { get; }
        IReadOnlyList<IShopOffer> Offers { get; }

        // Ce que le joueur peut revendre (moitié prix)
        IReadOnlyList<IShopOffer> SellOffers { get; }

        // Achète un exemplaire
        bool Buy(IShopOffer offer);

        // Vend un exemplaire
        bool Sell(IShopOffer offer);

        event Action OnChanged;
    }
}
