using System;
using System.Collections.Generic;

namespace Sufficit.Telephony.Filtering
{
    /// <summary>Call properties a condition can test, as stored and sent by the API.</summary>
    public static class CallFilterField
    {
        /// <summary>Caller number, normalized by <see cref="CallerNumber"/>.</summary>
        public const string Caller = "caller";
        /// <summary>Caller number exactly as the carrier sent it.</summary>
        public const string CallerRaw = "caller_raw";
        /// <summary>Brazilian area code of the caller.</summary>
        public const string Area = "area";
        /// <summary>One of <see cref="CallerLine"/>.</summary>
        public const string Line = "line";
        /// <summary>Hidden or missing caller number. Takes no value.</summary>
        public const string Hidden = "hidden";
        public const string Name = "name";
        public const string Called = "called";
        public const string Channel = "channel";
        public const string Endpoint = "endpoint";
        /// <summary>Id of the interconnection the call came through.</summary>
        public const string Interconnection = "interconnection";
        public const string Address = "address";

        /// <summary>Accepted operators of each field.</summary>
        public static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> Operators =
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
            {
                [Caller] = Text(), [CallerRaw] = Text(), [Name] = Text(), [Called] = Text(), [Channel] = Text(),
                [Area] = Only(CallFilterOperator.EqualTo), [Line] = Only(CallFilterOperator.EqualTo),
                [Hidden] = Only(CallFilterOperator.EqualTo), [Endpoint] = Only(CallFilterOperator.EqualTo),
                [Interconnection] = Only(CallFilterOperator.EqualTo),
                [Address] = new[] { CallFilterOperator.EqualTo, CallFilterOperator.Network },
            };

        private static IReadOnlyList<string> Only(string value) => new[] { value };
        private static IReadOnlyList<string> Text() => new[] { CallFilterOperator.EqualTo, CallFilterOperator.StartsWith,
            CallFilterOperator.EndsWith, CallFilterOperator.Contains, CallFilterOperator.Regex };
    }
}
