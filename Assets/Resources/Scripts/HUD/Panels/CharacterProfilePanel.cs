using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class CharacterProfilePanel : RPGPanel
    {
        private Image avatar, preview, exp;
        private readonly TextMeshProUGUI[] values = new TextMeshProUGUI[11];
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Hồ Sơ Nhân Vật",1190,614,2,0);
            Box(Body,"AvatarColumn",27,65,134,521,Surface);
            UI.Text(Body,"AvatarLabel","Chọn Avatar",33,67,122,43,20,Ink,TextAlignmentOptions.Center,true);
            for (var i=0;i<4;i++)
            {
                Box(Body,"AvatarSlot"+i,46,119+i*111,96,96,i==0?Blue:Hex(0xd2bdab));
                Box(Body,"AvatarInset"+i,50,123+i*111,88,88,i==0?Cream:Hex(0xcbb8a5));
                if(i>0) UI.Text(Body,"EmptyAvatarSlot","+",50,123+i*111,88,88,42,White,TextAlignmentOptions.Center,true);
            }
            avatar=UI.Icon(Body,"SelectedAvatar",54,126,80,82,null);
            Box(Body,"PreviewBacking",177,72,394,514,Hex(0xc0dcf5));
            preview=UI.Icon(Body,"CharacterPreview",198,114,350,412,null);
            var names=new[]{"Tên","Class","Cấp độ","EXP","Lực Chiến","HP","MP","ATK","DEF","Magic ATK","Magic DEF"};
            for(var i=0;i<names.Length;i++)
            {
                var x=i<5?590: i<8?590:882;
                var y=i<5?62+i*55:369+(i<8?i-5:i-8)*68;
                var w=i<5?569:277;
                Box(Body,"StatRow"+i,x,y,w,i<5?48:61,Surface);
                UI.Text(Body,"StatLabel"+i,names[i],x+16,y, i<5?134:135, i<5?48:61,22,Ink,bold:true);
                var start=i==3?x+345:(i<5?x+156:x+153);
                values[i]=UI.Text(Body,"Value"+i,"",start,y,x+w-start-14,i<5?48:61,23,i==4?Hex(0x986344):Ink,
                    i<5?TextAlignmentOptions.MidlineLeft:TextAlignmentOptions.MidlineRight,true);
            }
            Box(Body,"EXPTrack",746,244,174,15,Dark);
            exp=Box(Body,"EXPFill",746,244,0,15,Gold);
        }
        internal void Bind(PlayerStatsData data)
        {
            foreach (var image in new[]{avatar,preview})
            {
                image.sprite=data.Portrait; image.enabled=data.Portrait!=null;
            }
            string[] text={data.Name??"—",data.ClassName??"—",Number(data.Level),
                Number(data.Experience)+" / "+Number(data.NextLevelExperience),Number(data.CombatPower),
                Number(data.HP),Number(data.MP),Number(data.Attack),Number(data.Defense),Number(data.MagicAttack),Number(data.MagicDefense)};
            for(var i=0;i<text.Length;i++)values[i].text=text[i];
            Progress(exp,data.Experience,data.NextLevelExperience,174);
        }
    }
}
