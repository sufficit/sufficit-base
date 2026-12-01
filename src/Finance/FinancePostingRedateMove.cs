using System;

namespace Sufficit.Finance
{
    /// <summary>A statement row that moved (or would move, in a preview) and where it went.</summary>
    public sealed class FinancePostingRedateMove
    {
        public Guid Id { get; set; }

        /// <summary>Customer whose statement holds the row; differs from the request for a transfer counterpart.</summary>
        public Guid ContextId { get; set; }

        public string Kind { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Value { get; set; }

        /// <summary>Instant before the correction.</summary>
        [DateTimeKind(DateTimeKind.Utc)]
        public DateTime Timestamp { get; set; }

        [DateTimeKind(DateTimeKind.Utc)]
        public DateTime NewTimestamp { get; set; }

        /// <summary>True for the other leg of a transfer, moved together to keep the pair on one instant.</summary>
        public bool Counterpart { get; set; }
    }
}
