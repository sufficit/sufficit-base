using System;

namespace Sufficit.Telephony.Audio
{
    /// <summary>Another live audio of the same customer already uses the requested title (case ignored).</summary>
    public sealed class AudioTitleConflictException : InvalidOperationException
    {
        public AudioTitleConflictException() : base("Another audio of this customer already uses this title.") { }
    }
}
