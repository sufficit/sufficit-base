using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sufficit.Telephony.Filtering
{
    /// <summary>One field against one or more values; any value is enough.</summary>
    public class CallFilterCondition
    {
        /// <summary>One of <see cref="CallFilterField"/>.</summary>
        [JsonPropertyName("field")]
        public string Field { get; set; } = string.Empty;

        /// <summary>One of <see cref="CallFilterOperator"/>.</summary>
        [JsonPropertyName("operator")]
        public string Operator { get; set; } = CallFilterOperator.EqualTo;

        [JsonPropertyName("values")]
        public List<string> Values { get; set; } = new List<string>();

        [JsonPropertyName("negated")]
        public bool Negated { get; set; }
    }
}
