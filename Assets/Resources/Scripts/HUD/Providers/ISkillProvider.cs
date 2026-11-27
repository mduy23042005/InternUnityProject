using System.Collections.Generic;

namespace RPG.HUD
{
    public interface ISkillProvider
    {
        IReadOnlyList<SkillData> Read(int playerId);
    }
}
