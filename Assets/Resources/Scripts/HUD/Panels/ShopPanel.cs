using System;
using System.Collections.Generic;
using UnityEngine;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class ShopPanel : RPGPanel
    {
        private RectTransform list;
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Cửa Hàng",1130,585,8,0);
            list=ScrollRegion("ShopList",28,85,1074,472);
        }
        internal void Bind(IReadOnlyList<ShopData> products)
        {
            Clear(list); SizeList(list,products.Count,472);
            if(products.Count==0)Empty(list,"Hiện không có vật phẩm");
            for(var i=0;i<products.Count;i++)
            {
                var product=products[i];
                Row(list,i,product.ItemName,Number(product.Price)+" "+product.CurrencyType,1074);
                UI.Icon(list,"ProductIcon",991,14+i*70,52,52,product.Icon);
            }
        }
    }
}
