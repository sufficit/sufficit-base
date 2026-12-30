using System;
using System.Text.RegularExpressions;

namespace Sufficit.Telephony.Outbound
{
    /// <summary>Limits of the new outbound system while only the Sufficit test context uses it.</summary>
    public static class OutboundPilotDialing
    {
        public static readonly Guid ContextId = new Guid("d21cfb04-9d37-473b-837c-67591a26feed");
        public const string SipPrefix = OutboundDialCode.SuggestedTelephony;
        public const string WhatsAppPrefix = OutboundDialCode.SuggestedWhatsApp;
        private static readonly Regex PublicNumber = new Regex(@"\A[1-9][0-9]{7,14}\z", RegexOptions.CultureInvariant);

        public static bool IsPublicNumber(string? number)
            => number != null && PublicNumber.IsMatch(number);

        /// <summary>Accepts any code the customer may choose; the routes decide whether it exists.</summary>
        public static bool TryParse(string input, out string prefix, out string destination)
        {
            return OutboundDialCode.TryParse(input, out prefix, out destination);
        }
    }
}
