using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IPlayerDataProvider
    {
        PlayerStatsData Read(int playerId);
    }
}
