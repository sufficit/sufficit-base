using System;

namespace Sufficit.Telephony.Outbound
{
    /// <summary>UTC, half-open validity interval shared by grants and routes.</summary>
    public static class OutboundValidity
    {
        public static bool IsValidInterval(DateTime? startUtc, DateTime? expirationUtc)
            => startUtc.HasValue && expirationUtc.HasValue
                && startUtc.Value.Kind == DateTimeKind.Utc
                && expirationUtc.Value.Kind == DateTimeKind.Utc
                && expirationUtc.Value > startUtc.Value;

        public static bool Contains(DateTime? startUtc, DateTime? expirationUtc, DateTime utcNow)
        {
            if (utcNow.Kind != DateTimeKind.Utc)
                throw new ArgumentException("UTC clock required", nameof(utcNow));

            return IsValidInterval(startUtc, expirationUtc)
                && startUtc!.Value <= utcNow
                && utcNow < expirationUtc!.Value;
        }

        /// <summary>
        ///     Optional period of a route or of the permission to use a customer resource.
        ///     A null start means already valid and a null expiration means unlimited.
        /// </summary>
        public static bool IsValidPeriod(DateTime? startUtc, DateTime? expirationUtc)
            => (!startUtc.HasValue || startUtc.Value.Kind == DateTimeKind.Utc)
                && (!expirationUtc.HasValue || expirationUtc.Value.Kind == DateTimeKind.Utc)
                && (!startUtc.HasValue || !expirationUtc.HasValue || expirationUtc.Value > startUtc.Value);

        /// <summary>Same as <see cref="Contains"/>, for the optional period of <see cref="IsValidPeriod"/>.</summary>
        public static bool PeriodContains(DateTime? startUtc, DateTime? expirationUtc, DateTime utcNow)
        {
            if (utcNow.Kind != DateTimeKind.Utc)
                throw new ArgumentException("UTC clock required", nameof(utcNow));

            return IsValidPeriod(startUtc, expirationUtc)
                && (!startUtc.HasValue || startUtc.Value <= utcNow)
                && (!expirationUtc.HasValue || utcNow < expirationUtc.Value);
        }

        /// <summary>First limit among optional expirations; null when none of them is limited.</summary>
        public static DateTime? EarliestLimit(params DateTime?[] expirations)
        {
            DateTime? earliest = null;
            foreach (var value in expirations)
                if (value.HasValue && (!earliest.HasValue || value.Value < earliest.Value))
                    earliest = value;
            return earliest;
        }

        public static DateTime? EarliestExpiration(params DateTime?[] expirations)
        {
            if (expirations == null || expirations.Length == 0)
                return null;

            DateTime? earliest = null;
            foreach (var value in expirations)
            {
                if (!value.HasValue || value.Value.Kind != DateTimeKind.Utc)
                    return null;
                if (!earliest.HasValue || value.Value < earliest.Value)
                    earliest = value;
            }
            return earliest;
        }
    }
}
