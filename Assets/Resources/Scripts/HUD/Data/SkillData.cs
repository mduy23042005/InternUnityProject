using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class SkillData
    {
        public string SkillID, SkillName, SkillType, Description, ParentSkillID;
        public Sprite Icon;
        public int Level, MaxLevel;
        public bool Unlocked;
        public IReadOnlyList<string> Requirements, Effects;
        public long Cost;
    }
}
