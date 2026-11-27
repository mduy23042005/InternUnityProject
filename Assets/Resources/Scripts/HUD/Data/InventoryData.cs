using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class InventoryData
    {
        public int Capacity;
        public IReadOnlyList<InventoryEntryData> Entries = Array.Empty<InventoryEntryData>();
    }
}
