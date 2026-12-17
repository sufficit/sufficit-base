using System;

namespace Sufficit.Sales;

/// <summary>Reviewed change to an open-ended monthly service after its first prorated debit.</summary>
public sealed class IssuedProrationAlignment
{
    public Guid OperationId { get; set; }
    public Guid ContextId { get; set; }
    public Guid ContractId { get; set; }
    public Guid PeriodId { get; set; }
    public DateTime ExpectedUpdatedAtUtc { get; set; }
    public DateTime ExpectedPeriodEnd { get; set; }
    public decimal ExpectedBillableAmount { get; set; }
    public decimal? ExpectedContractValue { get; set; }
    public DateTime Boundary { get; set; }
    public uint DueDay { get; set; }
    public decimal MonthlyValue { get; set; }
    public bool ConfirmOpenEnded { get; set; }
    public string Reason { get; set; } = string.Empty;
}
