using System.Collections.Generic;

namespace RPG.HUD
{
    public interface IMailProvider
    {
        IReadOnlyList<MailData> Read(int playerId);
    }
}
