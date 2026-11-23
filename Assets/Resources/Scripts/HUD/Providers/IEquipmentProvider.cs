using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IEquipmentProvider
    {
        EquipmentData Read(int playerId);
    }
}
