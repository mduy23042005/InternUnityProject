using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class AchievementPanel : RPGPanel
    {
        private IReadOnlyList<AchievementData> entries=Array.Empty<AchievementData>();
        private RectTransform content;
        private int tab;
        private TextMeshProUGUI[] tabLabels;
        private static readonly string[] TabNames={"Tất Cả","Nhân Vật","Chiến Đấu","Khám Phá","Nhiệm Vụ","Sự Kiện","Khác"};
        private static readonly string[] Categories={"","Character","Combat","Exploration","Quest","Event","Other"};
        private TextMeshProUGUI progress; private Image fill;
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Thành Tựu",1315,570,1,1);
            tabLabels = Tabs(TabNames,20,92,240,62,i=>{tab=i;Draw();});

            Box(Body,"ProgressBacking",277,89,W-299,82,Surface);
            UI.Text(Body,"ProgressLabel","Tiến Độ Thành Tựu",304,93,510,39,23,White,bold:true);
            progress=UI.Text(Body,"ProgressValue","",W-176,93,129,39,22,White,TextAlignmentOptions.MidlineRight);
            Box(Body,"ProgressTrack",303,141,W-348,15,Dark);
            fill=Box(Body,"ProgressFill",303,141,0,15,Gold);
            content=ScrollRegion("Entries",277,186,W-299,H-206);
        }
        internal void Bind(IReadOnlyList<AchievementData> data)
        {
            entries=data ?? Array.Empty<AchievementData>();
            Draw();
        }
        private void Draw()
        {
            if (!content) return;
            for(var i=0;i<TabNames.Length;i++)
            {
                var category=i;
                tabLabels[i].text=TabNames[i]+"   ("+entries.Count(e=>e!=null && (category==0 || e.Category==Categories[category]))+")";
            }
            var view=entries.Where(e=>e!=null && (tab==0 || e.Category==Categories[tab])).ToArray();
            progress.text=view.Count(x=>x.Completed)+" / "+view.Length;
            Progress(fill,view.Count(x=>x.Completed),view.Length,W-348);
            Clear(content);
            SizeList(content,view.Length,((RectTransform)content.parent).rect.height);
            if(view.Length==0)
                Empty(content,"Chưa có thành tựu nào");
            else
                for(var i=0;i<view.Length;i++)
                {
                    var e=view[i];
                    Row(content,i,e.Title,e.Description+"  "+Number(e.CurrentProgress)+" / "+Number(e.TargetProgress),content.rect.width);
                }
        }
    }
}
