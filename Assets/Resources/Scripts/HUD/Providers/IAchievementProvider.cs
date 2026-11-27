using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IAchievementProvider
    {
        IReadOnlyList<AchievementData> Read(int playerId);
    }
}
