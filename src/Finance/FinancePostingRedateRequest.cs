using System;

namespace Sufficit.Finance
{
    /// <summary>
    ///     Reviewed correction of the date of existing postings of one customer. Values never change.
    /// </summary>
    public sealed class FinancePostingRedateRequest
    {
        /// <summary>Durable identity of one submission. Preserve through retries; not needed for a preview.</summary>
        public Guid OperationId { get; set; }

        public Guid ContextId { get; set; }

        /// <summary>Why the dates are being corrected; kept with the receipt of the operation.</summary>
        public string Reason { get; set; } = string.Empty;

        public FinancePostingRedateItem[] Items { get; set; } = Array.Empty<FinancePostingRedateItem>();
    }
}
