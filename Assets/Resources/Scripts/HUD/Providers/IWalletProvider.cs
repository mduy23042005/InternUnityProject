using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IWalletProvider
    {
        WalletData Read(int playerId);
    }
}
