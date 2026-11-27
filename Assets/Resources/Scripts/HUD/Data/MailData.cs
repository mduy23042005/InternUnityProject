using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.HUD
{
    public sealed class MailData
    {
        public string MailID, Sender, Title, Body;
        public DateTimeOffset Timestamp, Expiration;
        public bool ReadState, ClaimState;
        public IReadOnlyList<string> Attachments;
    }
}
