using System;
using System.Collections.Generic;
using UnityEngine;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class MapPanel : RPGPanel
    {
        private RectTransform list;
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Bản Đồ",1130,585,5,0);
            list=ScrollRegion("MapList",28,85,1074,472);
        }
        internal void Bind(IReadOnlyList<string> maps)
        {
            Clear(list); SizeList(list,maps.Count,472);
            for(var i=0;i<maps.Count;i++)Row(list,i,maps[i],string.Empty,1074);
            if(maps.Count==0)Empty(list,"Chưa có bản đồ");
        }
    }
}
