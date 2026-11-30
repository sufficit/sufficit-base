#if NET10_0_OR_GREATER
using System;
namespace Sufficit.Telephony;

/// <summary>A request identifier belongs to one immutable call fingerprint.</summary>
public sealed class AgentVoiceCallConflictException() : InvalidOperationException("Request id already used with another call.");
#endif
