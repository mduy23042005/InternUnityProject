using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class SkillPanel : RPGPanel
    {
        private RectTransform tree, content;
        private IReadOnlyList<SkillData> skills=Array.Empty<SkillData>();
        private int tab;
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Kỹ Năng",1275,647,9,0);
            Tabs(new[]{"Cây Kỹ Năng","Chủ Động","Bị Động","Nâng Cấp"},13,76,217,70,i=>{tab=i;Draw();});
            tree=Rect(Body,"SkillTree",244,73,623,545);
            Fill(tree,Hex(0xd9def6));
            content=ScrollRegion("SkillDetails",882,73,371,545);
        }
        internal void Bind(IReadOnlyList<SkillData> data) { skills=data ?? Array.Empty<SkillData>(); Draw(); }
        private void Draw()
        {
            Clear(tree); Clear(content);
            var data=skills.Where(s=>s!=null && (tab==0 || tab==1 && s.SkillType=="Active" || tab==2 && s.SkillType=="Passive" || tab==3 && s.Unlocked)).ToArray();
            var shade=Hex(0x8191c5);
            if(data.Length==0)
            {
                Box(tree,"Trunk",309,80,5,187,shade);
                Box(tree,"Branch",152,180,321,5,shade);
                foreach(var x in new[]{151,470})
                {
                    Box(tree,"Branch",x,180,5,200,shade);
                    Box(tree,"Branch",x-76,357,157,5,shade);
                }
                var points=new[]{new Vector2(311,91),new Vector2(154,255),new Vector2(311,255),new Vector2(473,255),new Vector2(76,429),new Vector2(230,429),new Vector2(396,429),new Vector2(552,429)};
                foreach(var point in points)
                {
                    Box(tree,"EmptySkillNode",point.x-43,point.y-43,86,86,Hex(0xb9ada6)).pixelsPerUnitMultiplier=.69f;
                    Box(tree,"NodeCenter",point.x-39,point.y-39,78,78,Hex(0xe4e0e5)).pixelsPerUnitMultiplier=.76f;
                }
                SizeList(content,0,545);
                Empty(content,"Chưa có kỹ năng","Hiện chưa có kỹ năng trong hệ thống.");
                return;
            }
            // Real provider nodes are laid out by parent depth; malformed parent chains are bounded.
            var byId=new Dictionary<string,SkillData>();
            foreach(var skill in data)if(!string.IsNullOrEmpty(skill.SkillID))byId[skill.SkillID]=skill;
            int Depth(SkillData skill)
            {
                var seen=new HashSet<string>(); int depth=0;
                while(!string.IsNullOrEmpty(skill.ParentSkillID) && seen.Add(skill.ParentSkillID) &&
                    byId.TryGetValue(skill.ParentSkillID,out var parent)) { skill=parent; depth++; }
                return depth;
            }
            var groups=data.GroupBy(Depth).OrderBy(g=>g.Key).ToArray();
            var pointsByNode=new Dictionary<SkillData,Vector2>();
            for(var row=0;row<groups.Length;row++)
            {
                var nodes=groups[row].ToArray();
                for(var j=0;j<nodes.Length;j++)
                    pointsByNode[nodes[j]]=new Vector2(623f*(j+1)/(nodes.Length+1),545f*(row+1)/(groups.Length+1));
            }
            foreach(var node in data)
            {
                if(string.IsNullOrEmpty(node.ParentSkillID) || !byId.TryGetValue(node.ParentSkillID,out var parent))continue;
                var a=pointsByNode[node];var b=pointsByNode[parent];var delta=b-a;
                var line=Box(tree,"Connection",a.x,a.y,delta.magnitude,3,shade).rectTransform;
                line.localRotation=Quaternion.Euler(0,0,-Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
            }
            void Detail(SkillData node)
            {
                Clear(content); SizeList(content,1,545);
                Row(content,0,node.SkillName,node.Description,content.rect.width);
            }
            foreach(var node in data)
            {
                var point=pointsByNode[node];
                var button=Button(tree,"SkillNode",point.x-30,point.y-30,60,60,node.Unlocked?Blue:Surface,()=>Detail(node));
                UI.Icon(button.transform,"Icon",5,5,50,50,node.Icon);
                if(!node.Icon)UI.Text(button.transform,"Name",node.SkillName,3,4,54,52,16,Ink,TextAlignmentOptions.Center);
            }
            Detail(data[0]);
        }
    }
}
