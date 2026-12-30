using System;

namespace Sufficit.Telephony.Outbound
{
    /// <summary>
    ///     Customer-facing ordered outbound source that may reference a Sufficit service or a customer interconnection.
    /// </summary>
    public class OutboundRouteSource
    {
        public Guid Id { get; set; }

        public Guid ContextId { get; set; }

        public OutboundRouteSourceKind Kind { get; set; } = OutboundRouteSourceKind.UNKNOWN;

        public Guid? ServiceId { get; set; }

        public Guid? InterconnectionId { get; set; }

        /// <summary>
        ///     Session identifier of a WhatsApp number owned by this context.
        ///     This is an inventory reference, never a credential.
        /// </summary>
        public string? WhatsAppSessionId { get; set; }

        /// <summary>
        ///     Optional Asterisk-style destination pattern used to select this source.
        ///     Empty means any destination; it never rewrites dialed digits.
        /// </summary>
        public string? DialPattern { get; set; }

        /// <summary>Code chosen by the customer and typed before the number (see <see cref="OutboundDialCode"/>), or null for ordinary dialing.</summary>
        public string? DialPrefix { get; set; }

        /// <summary>
        ///     What happens when a call made with <see cref="DialPrefix"/> cannot use this route. False ends the call;
        ///     true continues with the ordinary list, as if the number had been dialed without a code.
        /// </summary>
        public bool FollowListOnFailure { get; set; }

        /// <summary>Public DID from the customer's inventory, in international digits.</summary>
        public string? CallerIdNumber { get; set; }

        /// <summary>Optional ordered SIP group owned by this route source.</summary>
        public OutboundRouteGroup? Group { get; set; }

        public string? DestinationClass { get; set; }

        public OutboundRouteRuleMatchMode MatchMode { get; set; } = OutboundRouteRuleMatchMode.UNKNOWN;

        public Guid? ProviderId { get; set; }

        public int Priority { get; set; } = 100;

        public bool Enabled { get; set; } = true;

        /// <summary>Null means already valid. Set it only for a route limited to a period.</summary>
        public DateTime? StartUtc { get; set; }

        /// <summary>Null means unlimited.</summary>
        public DateTime? ExpirationUtc { get; set; }

        /// <summary>Null marks a legacy route that has not been migrated.</summary>
        public OutboundAdministrativeState? AdministrativeState { get; set; }

        public long? Revision { get; set; }

        public string? ValidityOwner { get; set; }

        public string? SourceSystem { get; set; }

        public string? ExternalContractLineId { get; set; }

        public long? SourceVersion { get; set; }

        public bool IsEligibleAt(DateTime utcNow)
            => Enabled
                && AdministrativeState == OutboundAdministrativeState.Enabled
                && OutboundValidity.PeriodContains(StartUtc, ExpirationUtc, utcNow);

        /// <summary>
        ///     Include an inactive customer service when selecting this route in the preview.
        ///     This does not grant an active entitlement or authorize a real call.
        /// </summary>
        public bool IncludeInactiveServiceInSimulation { get; set; }

        public string? Servers { get; set; }

        public string? Comments { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }
    }
}
