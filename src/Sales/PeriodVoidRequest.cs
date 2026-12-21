using System;

namespace Sufficit.Sales;

/// <summary>Identifies the contract for the single billing period specified in the route.</summary>
public sealed class PeriodVoidRequest : BillingCorrection
{
    public Guid ContractId { get; set; }
}
