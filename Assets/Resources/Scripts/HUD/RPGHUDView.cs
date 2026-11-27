using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG.HUD
{
    public sealed class RPGHUDView : MonoBehaviour
    {
        [SerializeField] private Font sourceFont;
        // Close, Achievement, Character, Equipment, Mail, Map, Quest, Settings, Shop, Skill
        [SerializeField] private Sprite[] icons;
        [SerializeField] private RPGPanel[] panelPrefabs;
        private RectTransform safeArea, design, panelSafeArea, panelDesign;
        private RectTransform profileRect, walletRect, utilityRect, navRect, closeRect;
        private RectTransform modalTopShortcuts, modalBottomShortcuts;
        private RPGPanel[] builtPanels;
        private TextMeshProUGUI playerName, levelText, gold, gems;
        private Image portrait, experience;
        private TMP_FontAsset runtimeFont;
        private Rect lastSafeArea;
        private Vector2 lastResolution, lastCanvasSize;
        private HUDLayout ui;
        private const float Width = 1600, Height = 900;
        private const float NavigationHeight = 128, NavigationBottomMargin = 20;
        private const float NavigationTop = Height - NavigationHeight - NavigationBottomMargin;

        internal void Build(RPGPanelManager manager, Action<HUDPanelId> open)
        {
            using var binding = HUDLayout.BindPrefab();
            runtimeFont = sourceFont ? TMP_FontAsset.CreateFontAsset(sourceFont) : null;
            ui = new HUDLayout(runtimeFont ? runtimeFont : TMP_Settings.defaultFontAsset, icons);
            safeArea = HUDLayout.Rect(transform, "SafeArea", 0, 0, 0, 0);
            design = Design(safeArea, "HUDLayout");
            var ink = HUDLayout.Alpha(HUDLayout.Dark, .94f);
            var profile = HUDLayout.Button(safeArea, "TopProfile", 31, 17, 430, 114, ink, () => open(HUDPanelId.Profile)).transform;
            profileRect = (RectTransform)profile;
            HUDLayout.Box(profile, "PortraitFrame", 0, 0, 115, 114, HUDLayout.White);
            HUDLayout.Box(profile, "PortraitBacking", 5, 5, 105, 104, HUDLayout.Dark);
            portrait = ui.Icon(profile, "Portrait", 8, 8, 99, 98, null);
            playerName = ui.Text(profile, "PlayerName", "", 139, 7, 270, 48, 30, HUDLayout.White, bold:true);
            playerName.enableAutoSizing = true;
            playerName.fontSizeMin = 18;
            playerName.fontSizeMax = 30;
            levelText = ui.Text(profile, "Level", "", 139, 56, 81, 43, 25, HUDLayout.White, bold:true);
            HUDLayout.Box(profile, "EXPOutline", 224, 68, 181, 19, HUDLayout.White);
            HUDLayout.Box(profile, "EXPBackground", 226, 70, 177, 15, HUDLayout.Dark);
            experience = HUDLayout.Box(profile, "EXPFill", 226, 70, 0, 15, HUDLayout.Gold);

            var wallet = HUDLayout.Rect(safeArea, "WalletBar", 790, 20, 446, 49);
            walletRect = wallet;
            gold = Currency(wallet, "Gold", false, 0, 230, open);
            gems = Currency(wallet, "Gems", true, 253, 193, open);
            var utility = HUDLayout.Rect(safeArea, "TopUtilityButtons", 1260, 12, 329, 70);
            utilityRect = utility;
            AddIcon(utility, "OpenMailButton", 0, 4, () => open(HUDPanelId.Mail));
            AddIcon(utility, "OpenAchievementButton", 81, 1, () => open(HUDPanelId.Achievement));
            AddIcon(utility, "OpenSettingsButton", 162, 7, () => open(HUDPanelId.Settings));
            AddIcon(utility, "ClosePanelButton", 243, 0, manager.Close);

            var nav = HUDLayout.Rect(design, "BottomNavigation", 73, NavigationTop, 1454, NavigationHeight);
            navRect = nav;
            var trim = HUDLayout.Box(nav, "NavigationOutline", 0, 79, 1454, 49, HUDLayout.Alpha(HUDLayout.White,.27f));
            var backing = HUDLayout.Box(nav, "NavigationBacking", 2, 81, 1450, 45, HUDLayout.Alpha(HUDLayout.Dark, .82f));
            trim.pixelsPerUnitMultiplier = backing.pixelsPerUnitMultiplier = .66f;
            int[] art = {2,3,9,6,5,8};
            HUDPanelId[] ids = {HUDPanelId.Profile, HUDPanelId.Equipment, HUDPanelId.Skill, HUDPanelId.Quest, HUDPanelId.Map, HUDPanelId.Shop};
            for (var index = 0; index < ids.Length; index++)
            {
                var id = ids[index];
                var b = HUDLayout.Button(nav, "Open" + id + "Button", 50 + index * 228, 0, 214, 124, Color.clear, () => open(id));
                ui.Icon(b.transform, "Icon", 68, 46, 78, 78, icons[art[index]]);
            }

            var blocker = HUDLayout.Rect(transform, "ModalBlocker", 0, 0, 0, 0);
            HUDLayout.Stretch(blocker);
            HUDLayout.Fill(blocker, new Color(.04f, .06f, .13f, .58f), true, false);
            panelSafeArea = HUDLayout.Rect(transform, "PanelSafeArea", 0, 0, 0, 0);
            panelDesign = Design(panelSafeArea, "Panels");
            var closeCatch = HUDLayout.Button(panelDesign, "ModalUtilityCloseButton", 1503, 12, 72, 68,
                Color.clear, manager.Close);
            closeRect = (RectTransform)closeCatch.transform;
            // Modal shortcuts sit above the blocker but below the panel's interactive surface.
            // They let the existing six HUD icons switch artwork panels without exposing world input.
            var shortcuts = HUDLayout.Rect(panelDesign, "ModalShortcuts", 0, 0, Width, Height);
            modalTopShortcuts = HUDLayout.Rect(shortcuts, "Top", 1260, 12, 234, 68);
            modalBottomShortcuts = HUDLayout.Rect(shortcuts, "Bottom", 73, NavigationTop, 1454, NavigationHeight);
            HUDPanelId[] topIds = {HUDPanelId.Mail, HUDPanelId.Achievement, HUDPanelId.Settings};
            for (var i = 0; i < topIds.Length; i++)
            {
                var id = topIds[i];
                HUDLayout.Button(modalTopShortcuts, "Open" + id, i * 81, 0, 72, 68, Color.clear, () => open(id));
            }
            for (var i = 1; i <= 3; i++)
            {
                var id = ids[i];
                HUDLayout.Button(modalBottomShortcuts, "Open" + id, 118 + i * 228, 46, 78, 78,
                    Color.clear, () => open(id));
            }

            manager.Initialize(blocker.gameObject, closeCatch.gameObject, safeArea.gameObject.AddComponent<CanvasGroup>(),
                shortcuts.gameObject);
            builtPanels = new RPGPanel[panelPrefabs.Length];
            for (var i = 0; i < panelPrefabs.Length; i++)
            {
                var item = Instantiate(panelPrefabs[i], panelDesign, false);
                item.name = panelPrefabs[i].name;
                if (!item.BindArtwork(manager.Close)) item.Build(ui, manager.Close);
                builtPanels[i] = item;
                manager.Register((HUDPanelId)i, item);
            }
            Fit(true);
        }

        private static RectTransform Design(Transform p, string name)
        {
            var r = HUDLayout.Rect(p, name, 0, 0, Width, Height);
            r.anchorMin = r.anchorMax = r.pivot = Vector2.one * .5f;
            r.anchoredPosition = Vector2.zero;
            return r;
        }
        private TextMeshProUGUI Currency(Transform p, string key, bool gem, float x, float w, Action<HUDPanelId> open)
        {
            var r = HUDLayout.Rect(p, key, x, 0, w, 48);
            HUDLayout.Fill(r, HUDLayout.Dark).pixelsPerUnitMultiplier = 1.2f;
            // Temporary geometric markers until the approved currency sprites are supplied.
            if (gem)
            {
                var marker = HUDLayout.Rect(r, "CurrencyIcon", 25, 24, 26, 26);
                marker.pivot = new Vector2(.5f, .5f);
                marker.localRotation = Quaternion.Euler(0, 0, 45);
                HUDLayout.Fill(marker, HUDLayout.Hex(0x49c7f2), corners:false);
            }
            else
            {
                var coin = HUDLayout.Box(r, "CurrencyIcon", 6, 4, 40, 40, HUDLayout.Gold);
                coin.pixelsPerUnitMultiplier = 1.35f;
                HUDLayout.Box(coin.transform, "Inset", 6, 6, 28, 28, HUDLayout.Hex(0xeab247))
                    .pixelsPerUnitMultiplier = 1.8f;
            }
            var result = ui.Text(r, "Amount", "", 55, 0, w - 95, 47, 23, HUDLayout.White, TextAlignmentOptions.Center, true);
            var plus = HUDLayout.Button(r, "OpenShopButton", w - 38, 3, 34, 42, Color.clear, () => open(HUDPanelId.Shop));
            ui.Text(plus.transform, "Plus", "+", 0, 0, 34, 42, 29, HUDLayout.Gold, TextAlignmentOptions.Center, true);
            return result;
        }
        private void AddIcon(Transform p, string name, float x, int icon, Action action)
        {
            var b = HUDLayout.Button(p, name, x, 0, 72, 68, Color.clear, action);
            ui.Icon(b.transform, "Icon", 0, 0, 72, 68, icons[icon]);
        }
        internal void SetData(PlayerStatsData profile, WalletData wallet, Sprite resolvedPortrait)
        {
            playerName.text = string.IsNullOrWhiteSpace(profile.Name) ? "—" : profile.Name;
            levelText.text = "Lv." + profile.Level;
            portrait.sprite = resolvedPortrait; portrait.enabled = resolvedPortrait != null;
            HUDLayout.Progress(experience, profile.Experience, profile.NextLevelExperience, 177);
            gold.text = wallet == null ? string.Empty : HUDLayout.Number(wallet.Gold);
            gems.text = wallet == null ? string.Empty : HUDLayout.Number(wallet.Gems);
        }
        internal RPGPanel GetPanel(HUDPanelId id) => builtPanels[(int)id];
        private void LateUpdate() { if (safeArea) Fit(false); }
        private void OnDestroy() { if (runtimeFont) Destroy(runtimeFont); }
        private void Fit(bool force)
        {
            var screen = new Vector2(Screen.width, Screen.height);
            var safe = Screen.safeArea;
            var canvasSize = ((RectTransform)transform).rect.size;
            if (screen.x <= 0 || screen.y <= 0 || canvasSize.x <= 0 || canvasSize.y <= 0) return;
            if (safe.width <= 0 || safe.height <= 0) safe = new Rect(Vector2.zero, screen);
            if (!force && safe == lastSafeArea && screen == lastResolution && canvasSize == lastCanvasSize) return;
            lastSafeArea = safe; lastResolution = screen; lastCanvasSize = canvasSize;
            foreach (var area in new[] {safeArea, panelSafeArea})
            {
                area.anchorMin = safe.min / screen; area.anchorMax = safe.max / screen;
                area.offsetMin = area.offsetMax = Vector2.zero;
            }
            var scale = Mathf.Min(safeArea.rect.width / Width, safeArea.rect.height / Height);
            if (scale <= 0) { lastResolution = Vector2.zero; return; }
            design.localScale = panelDesign.localScale = Vector3.one * scale;
            PinTop(profileRect, false, new Vector2(31, -17), scale);
            PinTop(walletRect, true, new Vector2(-364, -20), scale);
            PinTop(utilityRect, true, new Vector2(-11, -12), scale);

            // Preserve the approved bottom and modal positioning.
            var inset = (safeArea.rect.size / scale - new Vector2(Width, Height)) * .5f;
            closeRect.anchoredPosition = new Vector2(1503 + inset.x, -12 + inset.y);
            navRect.anchoredPosition = new Vector2(73, -NavigationTop - inset.y);
            modalTopShortcuts.anchoredPosition = new Vector2(1260 + inset.x, -12 + inset.y);
            modalBottomShortcuts.anchoredPosition = navRect.anchoredPosition;
        }

        private static void PinTop(RectTransform group, bool right, Vector2 margin, float scale)
        {
            var corner = new Vector2(right ? 1 : 0, 1);
            group.anchorMin = group.anchorMax = group.pivot = corner;
            group.localScale = Vector3.one * scale;
            group.anchoredPosition = margin * scale;
        }
    }
}
