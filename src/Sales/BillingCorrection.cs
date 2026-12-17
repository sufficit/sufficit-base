using System;
using System.Collections.Generic;

namespace Sufficit.Sales;

/// <summary>An actor-scoped, retryable correction for one verified customer.</summary>
public class BillingCorrection
{
    public Guid ContextId { get; set; }
    public Guid OperationId { get; set; }
    public string Reason { get; set; } = string.Empty;

    public void Validate(Guid actor)
    {
        if (ContextId == Guid.Empty || actor == Guid.Empty || OperationId == Guid.Empty
            || string.IsNullOrWhiteSpace(Reason) || Reason.Length > 500)
            throw new ArgumentException("Informe cliente, operação e motivo de até 500 caracteres.");
    }
}

/// <summary>Use one exclusive calendar boundary or explicit periods of this contract.</summary>
public sealed class PeriodWaiver : BillingCorrection
{
    public Guid ContractId { get; set; }
    public DateTime? UntilUtc { get; set; }
    public Guid[]? PeriodIds { get; set; }
    public bool ConfirmVisibleReversal { get; set; }
}

/// <summary>Protected receipt. Never serialize it as a public statement or a service note.</summary>
public sealed class BillingCorrectionAudit
{
    public Guid OperationId { get; set; }
    public Guid ContextId { get; set; }
    public Guid? ContractId { get; set; }
    public Guid ActorId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime ExecutedAtUtc { get; set; }
    public string Action { get; set; } = string.Empty;
    public List<PeriodCorrectionAudit> Changes { get; set; } = new();
}

public sealed class PeriodCorrectionAudit
{
    public ContractPeriod? Before { get; set; }
    public decimal? BillableAfter { get; set; }
    public Guid? RecordId { get; set; }
    public DateTime? CreatedUtc { get; set; }
    public decimal? RecordValue { get; set; }
    public string? OriginalRecordJson { get; set; }
    public decimal? BalanceBefore { get; set; }
    public decimal? BalanceAfter { get; set; }
    public Guid? ReversalId { get; set; }
    public bool ReviewedException { get; set; }
}

public sealed class BillingCorrectionConflict : InvalidOperationException
{
    public BillingCorrectionConflict(string message) : base(message) { }
    public const string Deadline = "Prazo de 3 dias (72 horas) encerrado. Confirme com o gestor o estorno visível.";
    public static bool InWindow(DateTime createdUtc, DateTime nowUtc)
        => createdUtc != default && createdUtc <= nowUtc && nowUtc - createdUtc <= TimeSpan.FromDays(3);
}
