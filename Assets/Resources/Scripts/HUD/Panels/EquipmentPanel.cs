using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class EquipmentPanel : RPGPanel
    {
        private readonly string[] keys={"Weapon","OffHand","Necklace","Ring1","Ring2","Helmet","Armor","Gloves","Pants","Boots"};
        private readonly Image[] slots = new Image[10];
        private InventoryData inventory;
        private RectTransform grid;
        private TextMeshProUGUI capacity;
        private Image silhouette;
        private int tab;
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Trang Bị",1400,555,3,1);
            Tabs(new[]{"Trang Bị","Túi Đồ","Nguyên Liệu","Khác"},11,84,232,65,i=>{tab=i;DrawGrid();},new[]{3,-1,-1,-1});
            Box(Body,"EquipmentPane",253,84,522,456,Hex(0x2a2c34));
            silhouette=UI.Icon(Body,"Appearance",380,135,239,265,null); silhouette.color=Alpha(White,.22f);
            string[] names={"Vũ Khí","Tay Phụ","Dây Chuyền","Nhẫn 1","Nhẫn 2","Mũ","Giáp","Găng Tay","Quần","Giày"};
            for(var i=0;i<slots.Length;i++)
            {
                float x=i<4?269:i==4?380:654;
                float y=i<3?98+i*106:i<5?423:98+(i-5)*86;
                Box(Body,"SlotBorder"+keys[i],x,y,103,78,Hex(0x62656c));
                Box(Body,"Slot"+keys[i],x+2,y+2,99,74,Dark);
                slots[i]=UI.Icon(Body,"Equipped"+keys[i],x+27,y+5,49,44,null);
                UI.Text(Body,"SlotLabel",names[i],x+2,y+48,99,26,16,White,TextAlignmentOptions.Center);
            }
            capacity=UI.Text(Body,"Capacity","",804,87,550,46,27,White,bold:true);
            grid=ScrollRegion("InventoryGrid",792,138,596,399);
        }
        internal void Bind(EquipmentData gear, InventoryData bag, Sprite appearance)
        {
            inventory=bag;
            silhouette.sprite=appearance; silhouette.enabled=appearance!=null;
            for(var i=0;i<keys.Length;i++)
            {
                EquipmentItemData item=null;
                if(gear.Slots!=null)gear.Slots.TryGetValue(keys[i],out item);
                slots[i].sprite=item?.Icon; slots[i].enabled=slots[i].sprite!=null;
            }
            DrawGrid();
        }
        private void DrawGrid()
        {
            if(inventory==null)return;
            Clear(grid);
            var entries=(inventory.Entries??Array.Empty<InventoryEntryData>()).Where(e=>e?.Item!=null && (tab==1 || 
                (tab==0 && (string.IsNullOrEmpty(e.Category)||e.Category=="Equipment")) ||
                (tab==2 && e.Category=="Material") || (tab==3 && e.Category=="Other"))).ToArray();
            capacity.text=(tab==0?"Túi Trang Bị":"Túi Đồ")+" ("+entries.Length+"/"+inventory.Capacity+")";
            var count=Mathf.Max(24,Mathf.Max(inventory.Capacity, entries.Length));
            for(var i=0;i<count;i++)
            {
                var x=10+i%6*97; var y=9+i/6*94;
                Box(grid,"SlotOutline"+i,x,y,87,83,Hex(0x676970));
                Box(grid,"InventorySlot"+i,x+2,y+2,83,79,Dark);
                if(i>=entries.Length)continue;
                var item=entries[i];
                UI.Icon(grid,"ItemIcon",x+14,y+6,59,57,item.Item.Icon);
                UI.Text(grid,"ItemLabel",item.Item.Icon?Number(item.Quantity):item.Item.Name,x+4,y+59,79,21,15,White,TextAlignmentOptions.Center);
            }
            grid.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,Mathf.Max(399,Mathf.CeilToInt(count/6f)*94+9));
        }
    }
}
