using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RPG.HUD.HUDLayout;

namespace RPG.HUD
{
    public abstract class RPGPanel : MonoBehaviour
    {
        private protected HUDLayout UI;
        private protected RectTransform Body;
        private protected Color Foreground, Surface, Accent;
        private protected float W, H;
        internal GameObject CloseTarget { get; private set; }
        internal abstract void Build(HUDLayout ui, Action close);
        internal bool UsesArtwork { get; private set; }

        internal bool BindArtwork(Action close)
        {
            var artwork = transform.Find("Artwork");
            if (!artwork || !artwork.TryGetComponent<Image>(out var image) || !image.sprite)
                return false;
            var hitbox = transform.Find("InteractionLayer/CloseButton").GetComponent<Button>();
            hitbox.onClick.AddListener(() => close());
            CloseTarget = hitbox.gameObject;
            UsesArtwork = true;
            return true;
        }

        private protected void Frame(HUDLayout ui, Action close, string title, float w, float h, int icon, int style)
        {
            UI = ui; W = w; H = h;
            var root = (RectTransform)transform;
            root.anchorMin = root.anchorMax = new Vector2(.5f, .5f);
            root.pivot = Vector2.one * .5f; root.sizeDelta = new Vector2(w,h); root.anchoredPosition = Vector2.zero;
            Body = root;
            Foreground = style == 0 ? Ink : White;
            Surface = style == 0 ? Hex(0xf1e1cf) : style == 1 ? Hex(0x30333e) : Hex(0x424564);
            Accent = style == 0 ? Blue : Gold;
            var outline = style == 0 || style == 2 ? Gold : Hex(0x565a66);
            Box(root,"Frame",0,0,w,h,outline);
            Box(root,"Background",3,3,w-6,h-6,style == 0 ? Hex(0xfbefe0) : style == 1 ? Dark : Navy);
            if (style == 1)
            {
                Box(root, "Header", 5, 5, w-10, 72, Hex(0x292c37));
                UI.Icon(root,"HeaderIcon",23,4,66,63,UI.Icons[icon]);
                UI.Text(root,"Title",title,100,2,w-185,68,34,White,bold:true);
            }
            else
            {
                Box(root,"HeaderTrim",w/2-215,-24,430,76,Gold);
                Box(root,"Header",w/2-210,-20,420,68,style == 0 ? Blue : Hex(0x494c70));
                UI.Icon(root,"HeaderIcon",w/2-190,-20,72,68,UI.Icons[icon]);
                UI.Text(root,"Title",title,w/2-118,-20,310,68,36,White,TextAlignmentOptions.Center,true);
            }
            var b = Button(root,"CloseButton",w-71,-14,76,76,Color.clear,close);
            CloseTarget = b.gameObject;
            UI.Icon(b.transform,"Icon",0,0,76,76,UI.Icons[0]);
        }

        private protected TextMeshProUGUI[] Tabs(string[] labels, float x, float y, float w, float step, Action<int> select, int[] icons = null)
        {
            var buttons = new Button[labels.Length];
            var titles = new TextMeshProUGUI[labels.Length];
            void Set(int index)
            {
                for (var i=0; i<buttons.Length; ++i)
                {
                    buttons[i].targetGraphic.color = i == index ? Accent : Surface;
                    titles[i].color = i == index && Accent == Blue ? White : i == index ? Ink : Foreground;
                }
                select(index);
            }
            for (var i=0; i<labels.Length; ++i)
            {
                int index = i;
                var b = Button(Body,"Tab"+i,x,y+i*step,w,step-6,Surface,()=>Set(index));
                buttons[i]=b;
                var hasIcon = icons != null && icons[i] >= 0;
                if (hasIcon) UI.Icon(b.transform,"Icon",12,4,42,step-14,UI.Icons[icons[i]]);
                titles[i] = UI.Text(b.transform,"Label",labels[i],hasIcon?64:16,0,w-(hasIcon?74:26),step-6,23,Foreground,bold:true);
            }
            buttons[0].targetGraphic.color = Accent;
            titles[0].color = Accent == Blue ? White : Ink;
            return titles;
        }

        private protected RectTransform ScrollRegion(string name, float x, float y, float w, float h)
        {
            var r = Rect(Body,name,x,y,w,h);
            Fill(r, Surface, true);
            r.gameObject.AddComponent<RectMask2D>();
            var content = Rect(r,"Content",0,0,w,h);
            var scroll=r.gameObject.AddComponent<ScrollRect>();
            scroll.viewport=r; scroll.content=content; scroll.horizontal=false;
            scroll.movementType=ScrollRect.MovementType.Clamped; scroll.scrollSensitivity=34;
            return content;
        }

        private protected void Clear(RectTransform content)
        {
            for (var i=content.childCount-1; i>=0; i--)
            {
                var child=content.GetChild(i);
                child.gameObject.SetActive(false);
                child.SetParent(null,false);
                Destroy(child.gameObject);
            }
        }

        private protected void Empty(RectTransform p, string message, string description = null)
        {
            var w=p.rect.width; var h=p.rect.height;
            // Neutral reserved illustration space, pending the dedicated reference art.
            var c=Alpha(Foreground,.13f);
            Box(p,"IllustrationPlaceholder",w/2-48,h*.40f-46,96,72,c);
            UI.Text(p,"EmptyState",message,15,h*.48f,w-30,52,32,Foreground,TextAlignmentOptions.Center,true);
            if (description != null)
            {
                var label = UI.Text(p,"EmptyDescription",description,12,h*.48f+50,w-24,58,21,
                    Alpha(Foreground,.75f),TextAlignmentOptions.Center);
                label.textWrappingMode = TextWrappingModes.Normal;
            }
        }

        private protected void Row(RectTransform content, int i, string title, string detail, float width)
        {
            var row = Box(content,"Entry"+i,10,10+i*70,width-20,62,Alpha(Foreground,.11f)).transform;
            UI.Text(row,"Title",title,14,2,width-48,30,23,Foreground,bold:true);
            UI.Text(row,"Detail",detail,14,31,width-48,25,18,Foreground);
        }

        private protected static void SizeList(RectTransform content, int items, float minimum)
        {
            content.anchoredPosition = Vector2.zero;
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(minimum,items*70+20));
        }
    }
}
