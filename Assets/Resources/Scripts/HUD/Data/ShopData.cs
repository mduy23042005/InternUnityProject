using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class ShopData
    {
        public string ItemID, ItemName, CurrencyType, Category;
        public Sprite Icon;
        public long Price;
        public int Stock, PurchaseLimit;
    }
}
