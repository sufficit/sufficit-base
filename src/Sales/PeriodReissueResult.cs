using System;

namespace Sufficit.Sales;

/// <summary>Reviewed facts and delivery state. Only the financial worker may report a stored debit.</summary>
public sealed record PeriodReissueResult(
    Guid OperationId, Guid ContextId, Guid ContractId, Guid PeriodId, Guid CreditedPeriodId,
    DateTime PeriodStart, DateTime PeriodEnd, decimal Amount, long OriginalRevision, long Revision,
    Guid ActorId, string Reason, DateTime? QueuedAtUtc, string Status, string? ReviewHash);
