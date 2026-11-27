using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RPG.HUD
{
    [RequireComponent(typeof(RPGHUDView), typeof(RPGPanelManager))]
    [RequireComponent(typeof(Canvas), typeof(GraphicRaycaster))]
    public sealed class RPGHUDController : MonoBehaviour
    {
        [SerializeField] private InputActionAsset uiActions;
        private readonly List<InputActionReference> actionReferences = new();
        private RPGHUDView view;
        private RPGPanelManager panels;
        private float nextRefresh;
        private Canvas hudCanvas;
        private GraphicRaycaster raycaster;
        private InputSystemUIInputModule inputModule;
        private GameObject boundPlayer;
        private int boundPlayerId;
        private bool built, ready;
        private static RPGHUDController active;
        private readonly List<RaycastResult> uiHits = new();
        private PointerEventData pointer;
        private bool hudOwnsPress;

        // PlayerController polls Mouse directly, so UI event consumption alone does not stop world input.
        public static bool BlocksWorldMouse(Vector2 position, bool held)
        {
            if (!active || !active.isActiveAndEnabled || !active.ready) return false;
            return active.BlocksPointer(position, held);
        }

        private bool BlocksPointer(Vector2 position, bool held)
        {
            if (!held) { hudOwnsPress = false; return false; }
            if (hudOwnsPress || panels.IsOpen) return hudOwnsPress = true;
            var events = EventSystem.current;
            if (!events) return false;
            if (pointer == null) pointer = new PointerEventData(events);
            pointer.position = position;
            uiHits.Clear();
            events.RaycastAll(pointer, uiHits);
            foreach (var hit in uiHits)
                if (hit.gameObject.transform.IsChildOf(transform)) return hudOwnsPress = true;
            return false;
        }

        private void OnDisable() => Suspend();

        private void Suspend()
        {
            if (ready) panels.Close();
            ready = false;
            if (active == this) active = null;
            hudOwnsPress = false;
            boundPlayer = null;
            pointer = null;
            hudCanvas.enabled = raycaster.enabled = false;
        }

        public IPlayerDataProvider PlayerProvider { get; set; } = new CachedPlayerDataProvider();
        public IWalletProvider WalletProvider { get; set; }
        public IEquipmentProvider EquipmentProvider { get; set; }
        public IInventoryProvider InventoryProvider { get; set; }
        public ISkillProvider SkillProvider { get; set; }
        public IQuestProvider QuestProvider { get; set; }
        public IAchievementProvider AchievementProvider { get; set; }
        public IMailProvider MailProvider { get; set; }
        public IShopProvider ShopProvider { get; set; }
        public IReadOnlyList<string> MapNames { get; set; }

        private void Awake()
        {
            view = GetComponent<RPGHUDView>();
            panels = GetComponent<RPGPanelManager>();
            hudCanvas = GetComponent<Canvas>();
            raycaster = GetComponent<GraphicRaycaster>();
            hudCanvas.enabled = raycaster.enabled = false;
            // A misplaced prefab must never build or configure input in Login/Create.
            if (gameObject.scene.name != "Map1") enabled = false;
        }

        private void Update()
        {
            var scene = gameObject.scene;
            var events = EventSystem.current;
            if (!scene.isLoaded || SceneManager.GetActiveScene() != scene ||
                !events || !events.isActiveAndEnabled || events.gameObject.scene != scene)
            {
                if (ready) Suspend();
                return;
            }

            var module = events.GetComponent<InputSystemUIInputModule>();
            if (!module || !module.isActiveAndEnabled ||
                (inputModule != module && !ConfigureInput(module)) || events.currentInputModule != module)
            {
                if (ready) Suspend();
                return;
            }

            var player = PlayerManager.player;
            var playerId = PlayerManager.idPlayer;
            if (!player || !player.activeInHierarchy || player.scene != scene || playerId == 0 ||
                !CacheManager.characters.TryGetValue(playerId, out var character) || character == null)
            {
                if (ready) Suspend();
                return;
            }

            if (!ready || boundPlayer != player || boundPlayerId != playerId)
            {
                if (ready) Suspend();
                boundPlayer = player;
                boundPlayerId = playerId;
                if (!built)
                {
                    view.Build(panels, Open);
                    built = true;
                }
                Render();
                ready = true;
                nextRefresh = Time.unscaledTime + .25f;
                active = this;
                hudCanvas.enabled = raycaster.enabled = true;
            }
            else if (Time.unscaledTime >= nextRefresh)
            {
                nextRefresh = Time.unscaledTime + .25f;
                Render();
            }
        }

        private PlayerStatsData Profile() => PlayerProvider?.Read(boundPlayerId) ?? new PlayerStatsData();
        private void Render()
        {
            var profile = Profile();
            var portrait = profile.Portrait;
            if (!portrait && boundPlayer && boundPlayer.TryGetComponent<SpriteRenderer>(out var renderer))
                portrait = renderer.sprite;
            view.SetData(profile, WalletProvider?.Read(boundPlayerId), portrait);
        }
        public void Refresh() { if (ready) Render(); }

        public void Open(HUDPanelId id)
        {
            if (!ready) return;
            var panel = view.GetPanel(id);
            if (panel.UsesArtwork)
            {
                panels.Open(id);
                return;
            }
            switch (panel)
            {
                case CharacterProfilePanel p: p.Bind(Profile()); break;
                case EquipmentPanel p: p.Bind(EquipmentProvider?.Read(boundPlayerId) ?? new EquipmentData(),
                    InventoryProvider?.Read(boundPlayerId) ?? new InventoryData(), Profile().Portrait); break;
                case AchievementPanel p: p.Bind(AchievementProvider?.Read(boundPlayerId)); break;
                case SkillPanel p: p.Bind(SkillProvider?.Read(boundPlayerId)); break;
                case MailPanel p: p.Bind(MailProvider?.Read(boundPlayerId)); break;
                case QuestPanel p: p.Bind(QuestProvider?.Read(boundPlayerId)); break;
                case MapPanel p: p.Bind(MapNames ?? new[]{gameObject.scene.name == "Map1" ? "Map 1" : gameObject.scene.name}); break;
                case ShopPanel p: p.Bind(ShopProvider?.Read(boundPlayerId) ?? Array.Empty<ShopData>()); break;
            }
            panels.Open(id);
        }

        private bool ConfigureInput(InputSystemUIInputModule module)
        {
            var map = uiActions?.FindActionMap("UI");
            if (map?.FindAction("Point") == null || map.FindAction("Click") == null) return false;
            foreach (var reference in actionReferences) Destroy(reference);
            actionReferences.Clear();
            pointer = null;
            InputActionReference Action(string key)
            {
                var action = map.FindAction(key);
                if (action == null) return null;
                var reference = InputActionReference.Create(action);
                actionReferences.Add(reference);
                return reference;
            }
            module.actionsAsset = uiActions;
            module.point=Action("Point"); module.move=Action("Navigate");
            module.submit=Action("Submit"); module.cancel=Action("Cancel");
            module.leftClick=Action("Click"); module.rightClick=Action("RightClick");
            module.middleClick=Action("MiddleClick"); module.scrollWheel=Action("ScrollWheel");
            module.trackedDevicePosition=Action("TrackedDevicePosition");
            module.trackedDeviceOrientation=Action("TrackedDeviceOrientation");
            inputModule = module;
            return true;
        }
        private void OnDestroy()
        {
            foreach(var reference in actionReferences)Destroy(reference);
        }
    }
}
