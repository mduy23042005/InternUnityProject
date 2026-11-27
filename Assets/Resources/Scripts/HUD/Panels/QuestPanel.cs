using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class QuestPanel : RPGPanel
    {
        private static readonly string[] Types={"","Main","Side","Daily","Event"};
        private IReadOnlyList<QuestData> quests=Array.Empty<QuestData>();
        private RectTransform list, detail;
        private int tab;

        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Nhiệm Vụ",1320,667,6,0);
            Tabs(new[]{"Tất Cả","Chính","Phụ","Hàng Ngày","Sự Kiện"},20,92,220,67,i=>{tab=i;Draw();});
            list=ScrollRegion("QuestList",253,85,357,H-105);
            detail=ScrollRegion("QuestDetail",622,85,W-644,H-105);
        }
        internal void Bind(IReadOnlyList<QuestData> data) { quests=data ?? Array.Empty<QuestData>(); Draw(); }

        private void Draw()
        {
            var entries=quests.Where(q=>q!=null && (tab==0 || q.QuestType==Types[tab])).ToArray();
            Clear(list);
            SizeList(list,entries.Length,562);
            if(entries.Length==0)
            {
                for(var i=0;i<6;i++)Box(list,"EmptyQuestRow"+i,13,16+i*89,331,73,Hex(0xe6d4c2));
                DrawDetail(null);
                return;
            }
            for(var i=0;i<entries.Length;i++)
            {
                var quest=entries[i];
                var b=Button(list,"QuestEntry"+i,9,8+i*70,339,62,Hex(0xe5d2bf),()=>DrawDetail(quest));
                UI.Text(b.transform,"Title",quest.Title,13,0,313,60,23,Ink,bold:true);
            }
            DrawDetail(entries[0]);
        }
        private void DrawDetail(QuestData quest)
        {
            Clear(detail);
            SizeList(detail,0,562);
            if(quest==null)
            {
                Empty(detail,"Hiện chưa có nhiệm vụ","Khi có nhiệm vụ mới, chúng sẽ hiển thị tại đây.");
                return;
            }
            var w=detail.rect.width;
            UI.Text(detail,"Title",quest.Title,24,20,w-48,52,32,Ink,bold:true);
            var description=UI.Text(detail,"Description",quest.Description,26,82,w-52,116,24,Ink,TextAlignmentOptions.TopLeft);
            description.textWrappingMode=TextWrappingModes.Normal;
            UI.Text(detail,"Progress",Number(quest.CurrentProgress)+" / "+Number(quest.TargetProgress),26,209,w-52,42,24,Ink);
            if(quest.Objectives==null)return;
            for(var i=0;i<quest.Objectives.Count;i++)
                UI.Text(detail,"Objective"+i,quest.Objectives[i],26,265+i*44,w-52,39,22,Ink);
            detail.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,Math.Max(562,280+44*quest.Objectives.Count));
        }
    }
}
