using System.Text.Json.Serialization;

namespace Sufficit.Telephony.Filtering
{
    /// <summary>Call as it entered the PBX. Null means the information is not available.</summary>
    public class CallFilterCall
    {
        /// <summary>Caller number as received.</summary>
        [JsonPropertyName("caller")]
        public string? Caller { get; set; }

        /// <summary>The network asked not to show the number.</summary>
        [JsonPropertyName("hidden")]
        public bool Hidden { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("called")]
        public string? Called { get; set; }

        [JsonPropertyName("channel")]
        public string? Channel { get; set; }

        [JsonPropertyName("endpoint")]
        public string? Endpoint { get; set; }

        [JsonPropertyName("interconnection")]
        public string? Interconnection { get; set; }

        /// <summary>IP address, without port.</summary>
        [JsonPropertyName("address")]
        public string? Address { get; set; }
    }
}
