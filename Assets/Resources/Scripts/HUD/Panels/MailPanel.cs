using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class MailPanel : RPGPanel
    {
        private IReadOnlyList<MailData> entries=Array.Empty<MailData>();
        private RectTransform content;
        private int tab;
        
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Thư",1450,740,4,2);
            Tabs(new[]{"Hộp Thư","Thư Đã Nhận"},20,92,270,67,i=>{tab=i;Draw();});
            
            
            content=ScrollRegion("Entries",309,85,W-331,H-105);
        }
        internal void Bind(IReadOnlyList<MailData> data)
        {
            entries=data ?? Array.Empty<MailData>();
            Draw();
        }
        private void Draw()
        {
            if (!content) return;
            var view=entries.Where(e=>e!=null && (tab==1 ? e.ClaimState : !e.ClaimState)).ToArray();
            
            Clear(content);
            SizeList(content,view.Length,((RectTransform)content.parent).rect.height);
            if(view.Length==0)
                Empty(content,"Hiện không có thư nào");
            else
                for(var i=0;i<view.Length;i++)
                {
                    var e=view[i];
                    Row(content,i,e.Title,e.Sender+"  ·  "+e.Body,content.rect.width);
                }
        }
    }
}
