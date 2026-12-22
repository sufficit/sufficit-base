namespace Sufficit.Telephony.Filtering
{
    /// <summary>Operators as stored in the database and sent by the API.</summary>
    public static class CallFilterOperator
    {
        public const string EqualTo = "equals";
        public const string StartsWith = "starts";
        public const string EndsWith = "ends";
        public const string Contains = "contains";
        public const string Regex = "regex";

        /// <summary>IPv4 or IPv6 network, such as 45.6.116.0/24.</summary>
        public const string Network = "network";
    }
}
