using System;
using System.Text.Json.Serialization;

namespace Sufficit.Telephony.Filtering
{
    public class CallFilterDecision
    {
        public const string Rule = "rule";
        public const string Default = "default";

        [JsonPropertyName("destination")]
        public string Destination { get; set; } = string.Empty;

        /// <summary><see cref="Rule"/> or <see cref="Default"/>.</summary>
        [JsonPropertyName("reason")]
        public string Reason { get; set; } = Default;

        /// <summary>Position of the matching rule, from 1.</summary>
        [JsonPropertyName("position")]
        public int? Position { get; set; }

        [JsonPropertyName("ruleid")]
        public Guid? RuleId { get; set; }

        /// <summary>
        /// Position, from 1, of the condition that decided: the first true one when any is enough; null when all were required.
        /// </summary>
        [JsonPropertyName("condition")]
        public int? Condition { get; set; }
    }
}
