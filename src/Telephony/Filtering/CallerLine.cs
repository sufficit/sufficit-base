using System.Collections.Generic;

namespace Sufficit.Telephony.Filtering
{
    public static class CallerLine
    {
        public const string Mobile = "mobile";
        public const string Landline = "landline";
        public const string TollFree = "tollfree";
        public const string International = "international";
        public const string Internal = "internal";

        public static readonly IReadOnlyList<string> All = new[] { Mobile, Landline, TollFree, International, Internal };
    }
}
