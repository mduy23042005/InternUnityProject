using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class QuestData
    {
        public string QuestID, QuestType, Title, Description, State;
        public IReadOnlyList<string> Objectives, Rewards;
        public long CurrentProgress, TargetProgress;
        public bool Tracked, Completed;
    }
}
