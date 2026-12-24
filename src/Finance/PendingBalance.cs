using System;

namespace Sufficit.Finance
{
    /// <summary>
    /// Months already due that were not debited because the customer had no balance.
    /// A zero balance with a pending amount is not a settled account.
    /// </summary>
    /// <remarks>Totals only; never the customer's individual commercial records.</remarks>
    public class PendingBalance
    {
        /// <summary>Customer (contact) identity.</summary>
        public Guid ContextId { get; set; }

        /// <summary>Total waiting for balance.</summary>
        public decimal Amount { get; set; }

        /// <summary>Number of distinct calendar months waiting.</summary>
        public int Months { get; set; }

        /// <summary>Start of the oldest month waiting.</summary>
        public DateTime Since { get; set; }
    }
}
