using System;

namespace Sufficit.Telephony.Filtering
{
    /// <summary>The filter changed or was removed after it was read, or the title is already in use. The message is for the user.</summary>
    public sealed class CallFilterConflictException : Exception
    {
        public CallFilterConflictException(string message, Exception? inner = null) : base(message, inner) { }
    }
}
