#if NET10_0_OR_GREATER
namespace Sufficit.Telephony;

/// <summary>Observed CDR evidence is separate from the immutable originate acknowledgement.</summary>
public sealed record AgentVoiceExecutionEvidence(string State, string Source, string[] Dispositions,
    bool? Answered = null, bool AudioVerified = false)
{
    /// <summary>Distinct SIP/PJSIP destination channel prefixes from the correlated CDR legs.</summary>
    public string[] DestinationChannelPrefixes { get; init; } = [];

    /// <summary>Destination channel prefixes from CDR legs with an ANSWERED disposition.</summary>
    public string[] AnsweredDestinationChannelPrefixes { get; init; } = [];
}
#endif
