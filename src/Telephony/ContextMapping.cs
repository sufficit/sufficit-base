using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     Numeric code of a customer. Having one shares its extensions: any Sufficit customer dials them as
    ///     000 + 3-digit code + 4-digit extension, the same number of the legacy device logins.
    /// </summary>
    public class ContextMapping
    {
        /// <summary>Above 999 the number would enter the short login range (<see cref="PJSIPLoginAlias"/>).</summary>
        public const uint MaxCode = 999;

        [DataMember(Name = "code", IsRequired = true, Order = 0)]
        [Column("code"), Required]
        public uint Code { get; set; }

        /// <summary>
        ///     Client ID
        /// </summary>
        [DataMember(Name = "contextid", IsRequired = true, Order = 0)]
        [Column("contextid"), Required]
        public Guid ContextId { get; set; }

        /// <summary>
        ///     Last update time
        /// </summary>
        [DataMember(Name = "timestamp", IsRequired = true, Order = 1)]
        [Column("timestamp"), DatabaseGenerated(DatabaseGeneratedOption.Computed), Required]
        [DateTimeKind(DateTimeKind.Utc)]
        public DateTime Timestamp { get; set; }

        /// <summary>Random free code.</summary>
        /// <exception cref="InvalidOperationException">No code is free.</exception>
        public static uint DrawCode(IEnumerable<uint> used)
        {
            var taken = new HashSet<uint>(used);
            var free = Enumerable.Range(1, (int)MaxCode).Where(code => !taken.Contains((uint)code)).ToArray();
            if (free.Length == 0) throw new InvalidOperationException("No customer code is free.");
            return (uint)free[new Random(Guid.NewGuid().GetHashCode()).Next(free.Length)];
        }

        /// <summary>Splits a dialed 000CCCNNNN; false for anything else.</summary>
        public static bool TryParseNumber(string? number, out uint code, out string extension)
        {
            code = 0;
            extension = string.Empty;
            if (number == null || number.Length != 10 || number.Any(digit => digit < '0' || digit > '9')) return false;
            if (!number.StartsWith("000", StringComparison.Ordinal)) return false;
            code = uint.Parse(number.Substring(3, 3));
            extension = number.Substring(6);
            return true;
        }
    }
}
