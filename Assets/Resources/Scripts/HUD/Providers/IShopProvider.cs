using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IShopProvider
    {
        IReadOnlyList<ShopData> Read(int playerId);
    }
}
