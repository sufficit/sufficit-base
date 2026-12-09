using System;
using System.Text.RegularExpressions;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     Customer internal number (owner, 2026-12-09): any three to five digits, valid only inside the customer, the
    ///     same rule for every internal destination (extension alias, AI agent, IVR, mailbox, ReceitaNet, queue).
    ///     No range or code is reserved. Uniqueness inside the customer is the shared registry's job
    ///     (sufficit-efdata <c>InternalNumberRegistry</c>); this type only checks the format.
    /// </summary>
    public static class InternalNumber
    {
        public static bool IsValid(string? value) => value != null && Regex.IsMatch(value, @"\A[0-9]{3,5}\z");

        /// <summary>Trimmed number, null when blank; throws when it is not 3 to 5 digits.</summary>
        public static string? Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            value = value.Trim();
            if (!IsValid(value))
                throw new ArgumentException("Use an available internal number with 3 to 5 digits.", nameof(value));
            return value;
        }
    }
}
