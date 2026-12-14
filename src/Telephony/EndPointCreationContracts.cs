#if NET10_0_OR_GREATER
using System;
namespace Sufficit.Telephony;

/// <summary>Insert-only request with an optional compatible ten-character password.</summary>
/// <remarks>
///     Technology is ignored and kept only for compatibility (default unchanged): new extensions are PJSIP only.
///     ExpectedTitle is the preview Title, which for new extensions is the number itself (e.g. 6001, no FreePBX prefix).
///     RequestId becomes the extension id: a fresh GUID per creation, never the ContextId (refused with 400).
/// </remarks>
public sealed record EndPointCreationRequest(Guid RequestId, Guid ContextId, string Number, string Description, string Technology = "SIP+PJSIP", bool Recording = true, string ExpectedTitle = "", string? Password = null);
public sealed record EndPointCreationPreview(Guid ContextId, string Number, string Title, string Technology = "SIP+PJSIP", bool Recording = true);
public sealed record EndPointCreationResult(Guid Id, Guid ContextId, string Number, string Title, bool AlreadyCreated, bool? RuntimeApplicationConfirmed = null);

public sealed record EndPointCreationAudit(Guid Id, Guid ContextId, string Number, string Description, string Technology, bool Recording);

#endif
