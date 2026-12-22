using System;
using System.Text.Json.Serialization;

namespace Sufficit.Telephony.Filtering
{
    public class CallFilterTarget
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("destination")]
        public string Destination { get; set; } = string.Empty;
    }
}
