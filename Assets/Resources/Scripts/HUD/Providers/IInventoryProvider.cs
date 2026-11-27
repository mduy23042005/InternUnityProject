using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IInventoryProvider
    {
        InventoryData Read(int playerId);
    }
}
