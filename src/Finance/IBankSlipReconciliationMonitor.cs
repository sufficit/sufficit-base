using System;
using System.Threading;
using System.Threading.Tasks;

namespace Sufficit.Finance
{
    /// <summary>Read-only, cross-tenant counts for the production bank-slip audit.</summary>
    public interface IBankSlipReconciliationMonitor
    {
        /// <summary>Counts slips continuously pending since before the supplied UTC cutoff.</summary>
        Task<int> CountPendingBeforeAsync(DateTime cutoffUtc, CancellationToken cancellationToken);
    }
}
