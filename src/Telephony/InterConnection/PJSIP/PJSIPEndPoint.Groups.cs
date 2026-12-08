using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sufficit.Telephony.InterConnection.PJSIP
{
    public partial class PJSIPEndPoint
    {
        /// <summary>
        ///     The named call groups of a channel (comma separated): which pickup groups can capture
        ///     a call ringing on this endpoint.
        /// </summary>
        [JsonPropertyName("named_call_group")]
        [Column("named_call_group")]
        public virtual string? named_call_group { get; set; }

        /// <summary>
        ///     The named pickup groups of a channel (comma separated): which call groups this endpoint
        ///     can capture with the pickup feature (*8).
        /// </summary>
        [JsonPropertyName("named_pickup_group")]
        [Column("named_pickup_group")]
        public virtual string? named_pickup_group { get; set; }
    }
}
