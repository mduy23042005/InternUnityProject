using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IQuestProvider
    {
        IReadOnlyList<QuestData> Read(int playerId);
    }
}
