using Sufficit.Gateway.PhoneVox;
using Sufficit.Gateway.ReceitaNet;
using Sufficit.Gateway.WhatsApp;
using Sufficit.Telefonia;
using Sufficit.Telephony.CallDispatch;
using Sufficit.Telephony.CallForward;
using Sufficit.Telephony.Filtering;
using Sufficit.Telephony.Holidays;
using Sufficit.Telephony.InterConnection;
using Sufficit.Telephony.IVR;
using Sufficit.Telephony.Outbound;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     All client informations and objects
    /// </summary>
    public class Organization
    {
        public Organization(Guid contextid) 
        { 
            ContextId = contextid;
        }

        public Guid ContextId { get; }

        public ContextMapping? Mapping { get; set; }

        /// <summary>Endpoint caller-ID records owned by this context.</summary>
        [JsonPropertyName("callerids")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<CallerID>? CallerIDs { get; set; }

        [JsonPropertyName("dids")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<DirectInwardDialing>? DIDs { get; set; }

        [JsonPropertyName("queues")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<FilaEspera>? Queues { get; set; }

        [JsonPropertyName("endpoints")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<EndPoint>? EndPoints { get; set; }

        [JsonPropertyName("endpointproperties")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<EndPointProperty>? EndPointProperties { get; set; }

        /// <summary>
        ///     Provisioning devices
        /// </summary>
        [JsonPropertyName("devices")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<Device>? Devices { get; set; }

        /// <summary>
        ///     New Menus (IVR)
        /// </summary>
        [JsonPropertyName("ivrs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<IVRMenu>? IVRs { get; set; }

        [JsonPropertyName("musiconhold")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<MusicOnHoldInfo>? MusicOnHold { get; set; }

        [JsonPropertyName("customs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<DestinoPersonalizado>? Customs { get; set; }

        [JsonPropertyName("followme")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        [Obsolete("Generic siga-me (FollowMe) is not used in this system. Use CallForwardApplication (sufficit-app-forward) for standalone proactive call forwarding.")]
        public IEnumerable<FollowMe>? FollowMe { get; set; }

        [JsonPropertyName("timeconditions")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<CondicaoTempo>? TimeConditions { get; set; }

        [JsonPropertyName("webcallback")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public WebCallBack? WebCallBack { get; set; }

        /// <summary>
        ///     PHONEVOX Integrations 
        /// </summary>
        [JsonPropertyName("gateway.scripts")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<AGIScript>? Scripts { get; set; }

        /// <summary>
        ///     PHONEVOX Integrations (new)
        /// </summary>
        [JsonPropertyName("gateway.phonevox")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<PhoneVoxOptions>? PhoneVoxOptions { get; set; }

        /// <summary>
        ///     RECEITANET Integrations
        /// </summary>
        [JsonPropertyName("gateway.receitanet")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<RNOptions>? ReceitaNetOptions { get; set; }

        [JsonPropertyName("audios")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<Sufficit.Telefonia.Audio>? Audios { get; set; }

        [JsonPropertyName("announcements")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<Sufficit.Telefonia.Anuncio>? Announcements { get; set; }

        [JsonPropertyName("mailboxes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<VoiceMailBox>? MailBoxes { get; set; }

        [JsonPropertyName("billingcosts")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<BillingCost>? BillingCosts { get; set; }

        [JsonPropertyName("billingbalance")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public Balance? BillingBalance { get; set; }

        /// <summary>Queues of the current queue service. <see cref="Queues"/> lists the older ones.</summary>
        [JsonPropertyName("nativequeues")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<OrganizationQueue>? NativeQueues { get; set; }

        /// <summary>Pickup groups.</summary>
        [JsonPropertyName("callgroups")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<CallGroup>? CallGroups { get; set; }

        /// <summary>Forwarding rules.</summary>
        [JsonPropertyName("callforwards")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<CallForwardApplication>? CallForwards { get; set; }

        /// <summary>Inbound call filters.</summary>
        [JsonPropertyName("callfilters")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<CallFilter>? CallFilters { get; set; }

        /// <summary>Call dispatch configurations.</summary>
        [JsonPropertyName("calldispatches")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<CallDispatchConfiguration>? CallDispatches { get; set; }

        /// <summary>Holiday calendars created by this customer. National and state calendars are shared and not listed.</summary>
        [JsonPropertyName("holidays")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<HolidayCatalog>? Holidays { get; set; }

        /// <summary>Connections to the customer's own carrier or PBX, without credentials.</summary>
        [JsonPropertyName("interconnections")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<Interconnection>? Interconnections { get; set; }

        /// <summary>WhatsApp numbers and where their calls go, without the provider token.</summary>
        [JsonPropertyName("whatsapp")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<WhatsAppGatewayRoute>? WhatsApp { get; set; }

        /// <summary>What an outbound route may use: contracted services and WhatsApp numbers.</summary>
        [JsonPropertyName("outboundoptions")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<OutboundRouteSourceCandidate>? OutboundOptions { get; set; }

        /// <summary>Numbers that an outbound route may present as caller ID.</summary>
        [JsonPropertyName("outboundcallerids")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<string>? OutboundCallerIds { get; set; }

        /// <summary>Outbound routes in order of preference.</summary>
        [JsonPropertyName("outboundroutes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<OutboundRouteSource>? OutboundRoutes { get; set; }

        /// <summary>Sections that could not be read now. A missing section that is not listed here is empty.</summary>
        [JsonPropertyName("unavailable")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public IEnumerable<string>? Unavailable { get; set; }

        [JsonPropertyName("oldones")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault)]
        public LegacyPurgeSummary? LegacyPurgePreview { get; set; }
    }    

    public class LegacyPurgeSummary
    {
        public DateTime CreationTime { get; } = DateTime.Now;

        public bool Test { get; set; }

        public Guid IDContexto { get; set; }

        public int DIDs { get; set; }

        public int Queues { get; set; }

        public int IVRs { get; set; }

        public int CustomApps { get; set; }

        public int Extensions { get; set; }

        [Obsolete("Generic siga-me (FollowMe) is not used in this system. Use CallForwardApplication (sufficit-app-forward) for standalone proactive call forwarding.")]
        public int FollowMe { get; set; }

        public int TimeConditions { get; set; }

        public int WebCallBacks { get; set; }

        public int Integrations { get; set; }

        public int Audios { get; set; }

        public int Announcements { get; set; }

        public int MailBoxes { get; set; }

        public int BillingCosts { get; set; }

        public int BillingBalance { get; set; }

        public int Mapping { get; set; }

        public int PendingTotal => DIDs
            + Queues
            + IVRs
            + CustomApps
            + Extensions
            + TimeConditions
            + WebCallBacks
            + Integrations
            + Audios
            + Announcements
            + MailBoxes
            + BillingCosts
            + BillingBalance
            + Mapping;
    }
}
