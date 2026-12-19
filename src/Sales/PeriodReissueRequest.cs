using System;

namespace Sufficit.Sales;

/// <summary>The caller identifies the two periods. All monetary and delivery facts come from the server.</summary>
public sealed class PeriodReissueRequest : BillingCorrection
{
    public Guid ContractId { get; set; }
    public Guid CreditedPeriodId { get; set; }
    public string? ReviewHash { get; set; }
}
