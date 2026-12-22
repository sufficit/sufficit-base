using System;
using System.Linq;

namespace Sufficit.Telephony.Filtering
{
    /// <summary>
    /// Caller number in one shape, whatever the carrier sent. The length decides before the prefix:
    /// 55999912345 has 11 digits, so it is area code 55 (RS) and not country code 55.
    /// </summary>
    public sealed class CallerNumber
    {
        /// <summary>Normalized number, the original text when it fits no rule, or null when hidden.</summary>
        public string? Number { get; }

        /// <summary>Brazilian area code, or null.</summary>
        public string? Area { get; }

        /// <summary>One of <see cref="CallerLine"/>, or null when unknown.</summary>
        public string? Line { get; }

        private CallerNumber(string? number, string? area = null, string? line = null)
        { Number = number; Area = area; Line = line; }

        public static CallerNumber Parse(string? value)
        {
            var text = (value ?? string.Empty).Trim();
            if (text.Length == 0 || IsHiddenText(text)) return new CallerNumber(null);

            var compact = new string(text.Where(c => " -().".IndexOf(c) < 0).ToArray());
            var plus = compact.StartsWith("+", StringComparison.Ordinal);
            var digits = plus ? compact.Substring(1) : compact;
            // Extension ids and names are kept as they came.
            if (digits.Length == 0 || digits.Any(c => c < '0' || c > '9')) return new CallerNumber(text);

            if (!plus && digits.Length <= 6) return new CallerNumber(digits, null, CallerLine.Internal);
            if (!plus && digits.StartsWith("00", StringComparison.Ordinal)) { plus = true; digits = digits.Substring(2); }

            if (plus)
            {
                if (!digits.StartsWith("55", StringComparison.Ordinal)) return new CallerNumber(digits, null, CallerLine.International);
                return Brazil(digits.Substring(2)) ?? new CallerNumber(digits);
            }

            if (digits.StartsWith("550800", StringComparison.Ordinal)) return Brazil(digits.Substring(2)) ?? new CallerNumber(digits);
            if (digits[0] == '0' || digits.Length == 10 || digits.Length == 11) return Brazil(digits) ?? new CallerNumber(digits);
            if (digits.Length == 12 || digits.Length == 13)
            {
                if (digits.StartsWith("55", StringComparison.Ordinal)) return Brazil(digits.Substring(2)) ?? new CallerNumber(digits);
                return new CallerNumber(digits, null, CallerLine.International);
            }
            return new CallerNumber(digits);
        }

        public static bool IsHiddenText(string? value)
        {
            var text = (value ?? string.Empty).Trim();
            return text.Length == 0 || new[] { "anonymous", "unknown", "unavailable", "restricted", "private" }
                .Contains(text, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>National number, with or without the trunk 0. Null when it is not one.</summary>
        private static CallerNumber? Brazil(string national)
        {
            if (national.StartsWith("0800", StringComparison.Ordinal) && national.Length >= 10 && national.Length <= 11)
                return new CallerNumber("55" + national.Substring(1), null, CallerLine.TollFree);
            if (national.StartsWith("0", StringComparison.Ordinal)) national = national.Substring(1);
            if (national.Length != 10 && national.Length != 11 || national[0] == '0') return null;
            if (national.StartsWith("800", StringComparison.Ordinal)) return new CallerNumber("55" + national, null, CallerLine.TollFree);
            // Area codes never use zero; 300, 500 and 900 services have no area.
            if (national[1] == '0') return new CallerNumber("55" + national);
            var line = national.Length == 11
                ? (national[2] == '9' ? CallerLine.Mobile : null)
                : national[2] >= '2' && national[2] <= '5' ? CallerLine.Landline
                : national[2] >= '6' ? CallerLine.Mobile : null;
            return new CallerNumber("55" + national, national.Substring(0, 2), line);
        }
    }
}
