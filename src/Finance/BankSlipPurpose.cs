namespace Sufficit.Finance
{
    /// <summary>
    /// What the money of a paid bank slip is for, agreed when the slip is issued.
    /// </summary>
    /// <remarks>Renewals always come first. A slip without a stated purpose keeps its money in the balance for the
    /// renewals due soon; only when the call balance is low does the rest become call credit.</remarks>
    public enum BankSlipPurpose
    {
        /// <summary>No purpose stated: renewals first, the rest becomes call credit only when the call balance is low.</summary>
        Undefined = 0,
        /// <summary>Recharge of call credit: the paid amount becomes call credit on payment.</summary>
        CallCreditRecharge = 1,
        /// <summary>Monthly invoice: the money stays in the balance for the service renewals.</summary>
        MonthlyInvoice = 2,
    }
}
