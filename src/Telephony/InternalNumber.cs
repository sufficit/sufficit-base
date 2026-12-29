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

        /// <summary>
        ///     Legacy FreePBX extension title: customer prefix plus number, 10 digits starting with "00" (e.g. 0003226001).
        ///     Only these titles are globally unique; a short title (e.g. 6001) is unique inside its customer only.
        /// </summary>
        public static bool IsLegacyTitle(string? title) => title != null && Regex.IsMatch(title, @"\A00[0-9]{8}\z");

        /// <summary>Customer number of an extension title: legacy titles drop the 6-digit prefix, short titles are the number itself.</summary>
        public static string? FromTitle(string? title)
            => IsLegacyTitle(title) ? title!.Substring(6) : IsValid(title) ? title : null;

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
