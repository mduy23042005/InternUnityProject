using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class EquipmentItemData
    {
        public string ItemID, ItemType, Rarity, Name;
        public int Level;
        public Sprite Icon;
        public IReadOnlyDictionary<string, float> BaseStats, BonusStats, Modifiers;
    }
}
