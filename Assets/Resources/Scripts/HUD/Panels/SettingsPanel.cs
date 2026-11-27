using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public sealed class SettingsPanel : RPGPanel
    {
        // Music/SFX and the switches retain local selection until audio/preferences services are available.
        public float MusicVolume { get; private set; } = 1;
        public float SfxVolume { get; private set; } = 1;
        public bool Vibration { get; private set; }
        public bool Notifications { get; private set; }
        public bool ScreenShake { get; private set; }
        internal override void Build(HUDLayout ui, Action close)
        {
            Frame(ui,close,"Cài Đặt",1036,705,7,2);
            AddSlider("Âm Thanh Tổng",70,AudioListener.volume,v=>AudioListener.volume=v);
            AddSlider("Nhạc Nền",136,MusicVolume,v=>MusicVolume=v);
            AddSlider("Hiệu Ứng (SFX)",202,SfxVolume,v=>SfxVolume=v);
            var quality=QualitySettings.names;
            var qualityText=UI.Text(Body,"QualityValue",quality.Length>0?quality[QualitySettings.GetQualityLevel()]:"—",548,274,413,60,25,White,TextAlignmentOptions.Center,true);
            var row=SettingRow("Chất Lượng",268);
            var selected=QualitySettings.GetQualityLevel();
            var button=Button(row,"NextQualityButton",501,7,432,51,Hex(0x5c6189),()=>{
                if(quality.Length==0)return;
                selected=(selected+1)%quality.Length;
                QualitySettings.SetQualityLevel(selected);
                qualityText.text=quality[selected];
            });
            qualityText.transform.SetParent(row,false);
            qualityText.rectTransform.anchoredPosition=new Vector2(501,-5);
            UI.Text(button.transform,"DropdownMark","v",383,0,40,47,24,White,TextAlignmentOptions.Center,true);
            row=SettingRow("FPS",338);
            var buttons=new Button[3];
            var labels=new TextMeshProUGUI[3];
            int[] rates={30,60,120};
            void Select(int rate)
            {
                for(var j=0;j<rates.Length;j++)
                {
                    buttons[j].targetGraphic.color = rate==rates[j]?Gold:Hex(0x555977);
                    labels[j].color=rate==rates[j]?Ink:White;
                }
            }
            for(var i=0;i<rates.Length;i++)
            {
                var rate=rates[i];
                buttons[i]=Button(row,"FPS"+rate+"Button",500+i*144,7,138,50,Hex(0x555977),()=>{
                    QualitySettings.vSyncCount=0; Application.targetFrameRate=rate; Select(rate);
                });
                labels[i]=UI.Text(buttons[i].transform,"Label",rate.ToString(),0,0,138,50,25,White,TextAlignmentOptions.Center,true);
            }
            Select(Application.targetFrameRate);
            AddSwitch("Rung",410,()=>Vibration,v=>Vibration=v);
            AddSwitch("Thông Báo",480,()=>Notifications,v=>Notifications=v);
            AddSwitch("Rung Màn Hình",550,()=>ScreenShake,v=>ScreenShake=v);
        }
        private Transform SettingRow(string label,float y)
        {
            var r=Box(Body,label+"Row",38,y,960,60,Surface).transform;
            UI.Text(r,"Label",label,29,0,385,60,27,White,bold:true);
            return r;
        }
        private void AddSlider(string label,float y,float value,Action<float> change)
        {
            var row=SettingRow(label,y);
            var track=Rect(row,"Slider",405,12,430,36);
            Fill(track,Color.clear,true,false);
            Box(track,"Track",0,12,430,14,Hex(0x7d809b));
            var fill=Box(track,"Fill",0,12,0,14,Gold);
            var handleArea=Rect(track,"HandleArea",0,0,430,36);
            var handle=Box(handleArea,"Handle",0,3,32,32,Cream);
            handle.rectTransform.pivot=new Vector2(.5f,1);
            Box(handle.rectTransform,"CrystalAccent",11,11,10,10,Hex(0x65b6e1)).rectTransform.localRotation=Quaternion.Euler(0,0,45);
            var percent=UI.Text(row,"Percent","",855,0,90,60,24,White,TextAlignmentOptions.Center,true);
            var slider=track.gameObject.AddComponent<Slider>();
            slider.handleRect=handle.rectTransform; slider.targetGraphic=handle; slider.value=value;
            void Render(float v)
            {
                fill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,430*v);
                percent.text=Mathf.RoundToInt(v*100)+"%";
            }
            Render(value);
            slider.onValueChanged.AddListener(v=>{Render(v);change(v);});
        }
        private void AddSwitch(string label,float y,Func<bool> get,Action<bool> set)
        {
            var row=SettingRow(label,y);
            Image track=null,handle=null;
            void Apply()
            {
                track.color=get()?Gold:Hex(0x686c88);
                handle.rectTransform.anchoredPosition=new Vector2(get()?43:4,-4);
            }
            var button=Button(row,label+"Toggle",830,10,84,40,Surface,()=>{set(!get());Apply();});
            track=(Image)button.targetGraphic;
            handle=Box(button.transform,"Knob",4,4,34,32,Cream);
            Apply();
        }
    }
}
