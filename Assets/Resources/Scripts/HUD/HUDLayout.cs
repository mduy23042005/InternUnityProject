using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG.HUD
{
    internal sealed class HUDLayout
    {
        internal static readonly Color Cream = Hex(0xf9e8cb), Gold = Hex(0xf6c863), White = Hex(0xfffaf2),
            Ink = Hex(0x393231), Dark = Hex(0x23252e), Navy = Hex(0x353754), Blue = Hex(0x3066c7);
        private static Sprite rounded;
        private static HashSet<RectTransform> claimed;

        // Bind authored prefab children once. Dynamic list content is still created on demand.
        internal static IDisposable BindPrefab() => new BindingScope();
        private sealed class BindingScope : IDisposable
        {
            private readonly HashSet<RectTransform> previous = claimed;
            internal BindingScope() => claimed = new HashSet<RectTransform>();
            public void Dispose() => claimed = previous;
        }
        internal readonly TMP_FontAsset Font;
        internal readonly Sprite[] Icons;
        internal HUDLayout(TMP_FontAsset font, Sprite[] icons) { Font = font; Icons = icons; }
        internal static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        internal static Color Alpha(Color c, float a) { c.a = a; return c; }
        internal static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            if (claimed != null)
            {
                foreach (Transform child in parent)
                    if (child.name == name && child is RectTransform authored && claimed.Add(authored))
                        return authored;
            }
            var node = new GameObject(name, typeof(RectTransform));
            node.layer = 5;
            var rect = node.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(w, h);
            claimed?.Add(rect);
            return rect;
        }
        internal static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }
        private static Sprite Rounded
        {
            get
            {
                if (rounded) return rounded;
                const int size = 64;
                const float radius = 29;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                texture.wrapMode = TextureWrapMode.Clamp;
                var pixels = new Color[size * size];
                for (var y = 0; y < size; y++)
                for (var x = 0; x < size; x++)
                {
                    var v = new Vector2(Mathf.Max(0, Mathf.Abs(x + .5f - 32) - (32 - radius)),
                        Mathf.Max(0, Mathf.Abs(y + .5f - 32) - (32 - radius)));
                    pixels[y * size + x] = Alpha(Color.white, Mathf.Clamp01(radius - v.magnitude + .5f));
                }
                texture.SetPixels(pixels);
                texture.Apply(false, true);
                rounded = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f, 100, 0,
                    SpriteMeshType.FullRect, new Vector4(30, 30, 30, 30));
                return rounded;
            }
        }
        internal static Image Fill(RectTransform r, Color color, bool raycast = false, bool corners = true)
        {
            if (r.TryGetComponent<Image>(out var existing))
            {
                existing.raycastTarget = raycast;
                return existing;
            }
            var i = r.gameObject.AddComponent<Image>();
            i.color = color; i.raycastTarget = raycast;
            if (corners) { i.sprite = Rounded; i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.65f; }
            return i;
        }
        internal static Image Box(Transform p, string n, float x, float y, float w, float h, Color c)
            => Fill(Rect(p, n, x, y, w, h), c);
        internal Image Icon(Transform p, string n, float x, float y, float w, float h, Sprite s)
        {
            var r = Rect(p, n, x, y, w, h);
            var i = r.TryGetComponent<Image>(out var authored) ? authored : r.gameObject.AddComponent<Image>();
            i.sprite = s; i.preserveAspect = true; i.raycastTarget = false; i.enabled = s != null;
            return i;
        }
        internal TextMeshProUGUI Text(Transform p, string name, string value, float x, float y, float w, float h,
            float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft, bool bold = false)
        {
            var r = Rect(p, name, x, y, w, h);
            if (r.TryGetComponent<TextMeshProUGUI>(out var authored))
            {
                if (Font) { authored.font = Font; authored.fontSharedMaterial = Font.material; }
                return authored;
            }
            var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = Font; t.text = value; t.fontSize = size; t.color = color; t.alignment = align;
            t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis; t.raycastTarget = false; t.richText = false;
            return t;
        }
        internal static Button Button(Transform p, string name, float x, float y, float w, float h, Color color, Action action)
        {
            var image = Fill(Rect(p, name, x, y, w, h), color, true);
            var b = image.TryGetComponent<Button>(out var authored) ? authored : image.gameObject.AddComponent<Button>();
            b.targetGraphic = image;
            var colors = b.colors;
            colors.highlightedColor = new Color(.93f, .93f, .93f);
            colors.pressedColor = new Color(.8f, .8f, .8f);
            b.colors = colors;
            b.onClick.AddListener(() => action?.Invoke());
            return b;
        }
        internal static void Progress(Image fill, long value, long total, float width)
            => fill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                total > 0 ? Mathf.Clamp01((float)value / total) * width : 0);

        internal static string Number(long n) => n.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN"));
    }
}
