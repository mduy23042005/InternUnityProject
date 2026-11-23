using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class EquipmentData
    {
        public IReadOnlyDictionary<string, EquipmentItemData> Slots = new Dictionary<string, EquipmentItemData>();
    }
}
