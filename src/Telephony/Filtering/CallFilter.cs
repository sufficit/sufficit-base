using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Sufficit.Telephony.Filtering
{
    /// <summary>
    /// Customer call filter: ordered rules choose where a call goes, by its origin.
    /// Route: <c>sufficit-app-filter,{id:N},1</c>.
    /// </summary>
    public class CallFilter : IDestination, IFriendly
    {
        public const string ASTERISKCONTEXT = "sufficit-app-filter";
        public const string FRIENDLYNAME = "Filtro";

        /// <summary>Global destination that refuses the call (Asterisk cause 57, SIP 403).</summary>
        public const string RejectDestination = ASTERISKCONTEXT + ",reject,1";

        /// <inheritdoc cref="RejectDestination"/>
        public static Destination Reject => new Destination { Asterisk = RejectDestination, TypeName = nameof(EndDestination), Title = "Recusar" };

        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("contextid")]
        public Guid ContextId { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>Destination when no rule matches. Empty: uses <see cref="FailureDestination"/>.</summary>
        [JsonPropertyName("defaultdestination")]
        public string? DefaultDestination { get; set; }

        /// <summary>
        /// Single fallback of the filter: service outage, a rule without target and an empty default.
        /// Left empty, it becomes the destination of the first enabled rule when saved.
        /// </summary>
        [JsonPropertyName("failuredestination")]
        public string? FailureDestination { get; set; }

        /// <summary>Version for optimistic concurrency; assigned by the server.</summary>
        [JsonPropertyName("updatedatutc")]
        public DateTime UpdatedAtUtc { get; set; }

        [JsonPropertyName("targets")]
        public List<CallFilterTarget> Targets { get; set; } = new List<CallFilterTarget>();

        /// <summary>Evaluated in this order; the first match decides.</summary>
        [JsonPropertyName("rules")]
        public List<CallFilterRule> Rules { get; set; } = new List<CallFilterRule>();

        public static string Route(Guid id) => $"{ASTERISKCONTEXT},{id:N},1";

        /// <summary>Every destination this filter can choose, without duplicates.</summary>
        public IEnumerable<string> Destinations()
            => Targets.Select(t => t.Destination).Concat(new[] { DefaultDestination, FailureDestination })
                .Where(d => !string.IsNullOrWhiteSpace(d)).Select(d => d!).Distinct(StringComparer.Ordinal);

        /// <summary>Fills the failure destination from the first enabled rule, so the operator does not have to.</summary>
        public void FillFailureDestination()
        {
            if (!string.IsNullOrWhiteSpace(FailureDestination)) return;
            var first = Rules.FirstOrDefault(r => r.Enabled && r.TargetId.HasValue);
            FailureDestination = first == null ? null : Targets.FirstOrDefault(t => t.Id == first.TargetId)?.Destination;
        }

        string IFriendly.ToFriendly() => FRIENDLYNAME;
        Guid? IDestination.Id => Id;
        string IDestination.TypeName => nameof(CallFilter);
        Guid? IDestination.ContextId => ContextId;
        string IDestination.Asterisk => Route(Id);
        string? IDestination.Title => Title;
        string? IDestination.Description => string.Empty;
    }
}
