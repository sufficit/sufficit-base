#if NET10_0_OR_GREATER
using System;
namespace Sufficit.Telephony;

/// <summary>Immutable ledger acceptance plus optional correlated execution evidence; audio is never inferred.</summary>
public sealed record AgentVoiceCallStatus(Guid RequestId, string State, DateTime CreatedAtUtc,
    bool RedialAllowed = false, bool Answered = false, bool AudioVerified = false,
    AgentVoiceExecutionEvidence? Execution = null, DateTime? CheckedAtUtc = null,
    DateTime? SearchFromUtc = null, DateTime? SearchUntilUtc = null);
#endif
