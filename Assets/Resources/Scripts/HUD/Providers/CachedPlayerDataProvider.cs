using UnityEngine;

namespace RPG.HUD
{
    public sealed class CachedPlayerDataProvider : IPlayerDataProvider
    {
        private string lastAppearance;
        private Sprite portrait;

        public PlayerStatsData Read(int playerId)
        {
            if (!CacheManager.characters.TryGetValue(playerId, out var character))
                return new PlayerStatsData();

            CacheManager.clazzes.TryGetValue(character.clazz, out var playerClass);
            if (lastAppearance != character.appearance)
            {
                lastAppearance = character.appearance;
                portrait = string.IsNullOrEmpty(lastAppearance) ? null : Resources.Load<Sprite>("Sprites/Appearance/" + lastAppearance);
            }
            return new PlayerStatsData
            {
                Name = character.nameCharacter, ClassName = playerClass?.nameClazz,
                Level = character.level, Portrait = portrait
            };
        }
    }
}
