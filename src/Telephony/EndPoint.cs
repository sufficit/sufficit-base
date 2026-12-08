using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     EndPoint Extension
    /// </summary>
    public class EndPoint : ITimestamp
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; } = default!;

        [JsonPropertyName("contextid")]
        public Guid ContextId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("userid")]
        public Guid? UserId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>Calls are recorded unless the customer turns it off (default on).</summary>
        [JsonPropertyName("recording")]
        public bool Recording { get; set; } = true;

        /// <summary>
        /// Interval for qualify endpoint, in milliseconds
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("qualify")]
        public uint? Qualify { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("forwarding")]
        public bool? Forwarding { get; set; }

        /// <summary>
        /// Disallow codecs
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("disallow")]
        public string? Disallow { get; set; }

        /// <summary>
        /// Allowed codecs
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("allow")]
        public string? Allow { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("outboundcid")]
        public string? OutboundCID { get; set; }

        /// <summary>
        ///     Last updated time
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        /// <summary>
        ///     Legacy endpoint rows expose only one persisted timestamp.
        ///     Treat it as the stable creation watermark for incremental sync.
        /// </summary>
        [JsonIgnore]
        public DateTime CreatedAtUtc => Timestamp;

        /// <summary>
        ///     Legacy endpoint rows do not separate creation from update.
        ///     The existing timestamp stays as the update watermark.
        /// </summary>
        [JsonIgnore]
        public DateTime? UpdatedAtUtc => Timestamp;

        /// <summary>
        ///     Soft-delete tombstone used by the compatibility projection.
        /// </summary>
        [JsonIgnore]
        public DateTime? DeletedAtUtc { get; set; }


        [JsonPropertyName("pending")]
        public bool Pending { get; set; }

        /// <summary>
        ///     Legacy flag. SIP and PJSIP are the same extension: the PJSIP endpoint exists for every
        ///     extension regardless of this value. It only keeps the chan_sip account generated while
        ///     chan_sip is loaded; new extensions always store it as true. Not a configuration choice.
        /// </summary>
        [JsonPropertyName("tech_sip")]
        public bool TechSIP { get; set; }

        /// <summary>
        ///     Legacy flag, not a protocol switch: the PJSIP endpoint exists for every extension.
        ///     Today it only selects the device provisioning profile (registration by GUID over
        ///     TCP 26498 when true, the legacy chan_sip profile when false). New extensions store true.
        /// </summary>
        [JsonPropertyName("tech_pjsip")]
        public bool TechPJSIP { get; set; }

        [JsonPropertyName("tech_iax")]
        public bool TechIAX { get; set; }
    }
}
