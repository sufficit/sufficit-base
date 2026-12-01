using System;

namespace Sufficit.Finance
{
    /// <summary>Rows moved by a date correction, or that a preview would move, counterparts included.</summary>
    public sealed class FinancePostingRedateResult
    {
        public FinancePostingRedateMove[] Moved { get; set; } = Array.Empty<FinancePostingRedateMove>();

        /// <summary>Customer balance; a date correction never changes it.</summary>
        public decimal Balance { get; set; }
    }
}
