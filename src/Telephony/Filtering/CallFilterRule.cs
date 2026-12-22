using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sufficit.Telephony.Filtering
{
    public class CallFilterRule
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        /// <summary>Target of the same filter. Empty: uses the failure destination.</summary>
        [JsonPropertyName("targetid")]
        public Guid? TargetId { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>True requires every condition; false requires any of them.</summary>
        [JsonPropertyName("matchall")]
        public bool MatchAll { get; set; } = true;

        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; } = true;

        [JsonPropertyName("conditions")]
        public List<CallFilterCondition> Conditions { get; set; } = new List<CallFilterCondition>();
    }
}
