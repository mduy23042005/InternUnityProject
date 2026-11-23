using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RPG.HUD
{
    public sealed class RPGPanelManager : MonoBehaviour
    {
        private GameObject blocker, utilityClose, shortcuts, previousSelection;
        private CanvasGroup baseHud;
        private readonly Dictionary<HUDPanelId, RPGPanel> panels = new();
        private RPGPanel active;
        public bool IsOpen => active != null;
        public void Initialize(GameObject modalBlocker, GameObject modalUtilityClose, CanvasGroup mainHud, GameObject modalShortcuts)
        {
            blocker = modalBlocker; utilityClose = modalUtilityClose; baseHud = mainHud; shortcuts = modalShortcuts; Close();
        }
        internal void Register(HUDPanelId id, RPGPanel panel)
        {
            panels.Add(id, panel); panel.gameObject.SetActive(false);
        }
        public void Open(HUDPanelId id)
        {
            if (!panels.TryGetValue(id, out var next)) return;
            if (!active && EventSystem.current) previousSelection = EventSystem.current.currentSelectedGameObject;
            if (active && active != next) active.gameObject.SetActive(false);
            active = next;
            blocker.SetActive(true);
            utilityClose.SetActive(true);
            shortcuts.SetActive(true);
            baseHud.interactable = baseHud.blocksRaycasts = false;
            active.gameObject.SetActive(true);
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(active.CloseTarget);
        }
        public void Close()
        {
            var wasOpen = active != null;
            if (active) active.gameObject.SetActive(false);
            active = null;
            if (blocker) blocker.SetActive(false);
            if (utilityClose) utilityClose.SetActive(false);
            if (shortcuts) shortcuts.SetActive(false);
            if (baseHud) baseHud.interactable = baseHud.blocksRaycasts = true;
            if (wasOpen && EventSystem.current) EventSystem.current.SetSelectedGameObject(previousSelection);
            previousSelection = null;
        }
    }

    public enum HUDPanelId { Profile, Equipment, Achievement, Settings, Skill, Mail, Quest, Map, Shop }
}
