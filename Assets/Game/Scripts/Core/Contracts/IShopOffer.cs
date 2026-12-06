using System;
using System.Collections.Generic;

namespace UniQuest.Contracts
{
    // Un article chez le marchand
    public interface IShopOffer
    {
        IItemInfo Item { get; }
        int Price { get; }
        int Owned { get; }
    }
}
