using System;

namespace Sufficit.Finance
{
    /// <summary>One statement row to move in time, guarded by the instant the caller saw.</summary>
    public sealed class FinancePostingRedateItem
    {
        /// <summary>Identity of the financial record, as returned by the records search.</summary>
        public Guid Id { get; set; }

        /// <summary>Instant the row had when it was read; a row moved by someone else since then is refused.</summary>
        [DateTimeKind(DateTimeKind.Utc)]
        public DateTime ExpectedTimestamp { get; set; }

        /// <summary>New instant of the movement, in UTC.</summary>
        [DateTimeKind(DateTimeKind.Utc)]
        public DateTime NewTimestamp { get; set; }
    }
}
