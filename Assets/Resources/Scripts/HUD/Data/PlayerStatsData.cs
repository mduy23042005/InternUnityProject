using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class PlayerStatsData
    {
        public string Name, ClassName;
        public int Level;
        public long Experience, NextLevelExperience, CombatPower, HP, MP, Attack, Defense, MagicAttack, MagicDefense;
        public Sprite Portrait;
    }
}
