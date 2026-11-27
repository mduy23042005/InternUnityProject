using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class AchievementData
    {
        public string AchievementID, Category, Title, Description, Reward;
        public long CurrentProgress, TargetProgress;
        public bool Completed, Claimed;
    }
}
