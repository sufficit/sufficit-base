using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Sufficit.Telephony.Outbound
{
    /// <summary>
    ///     Short code the customer chooses to force one outbound route: an asterisk followed by two digits.
    /// </summary>
    /// <remarks>
    ///     The asterisk is mandatory. Plain digits are ambiguous with area codes: "8" plus a nine-digit mobile
    ///     is indistinguishable from a landline of area code 89.
    /// </remarks>
    public static class OutboundDialCode
    {
        /// <summary>Column size and dialed length.</summary>
        public const int Length = 3;

        /// <summary>Suggestion for telephony routes. The customer may choose another one.</summary>
        public const string SuggestedTelephony = "*91";

        /// <summary>Suggestion for WhatsApp routes. The customer may choose another one.</summary>
        public const string SuggestedWhatsApp = "*92";

        private static readonly Regex Format = new Regex(@"\A\*[0-9]{2}\z", RegexOptions.CultureInvariant);

        /// <summary>Codes already used by the PBX: *43 is the echo test, *20 starts the legacy support entry *200.</summary>
        private static readonly HashSet<string> Reserved = new HashSet<string>(StringComparer.Ordinal) { "*20", "*43" };

        public static bool IsReserved(string? code) => code != null && Reserved.Contains(code);

        /// <summary>True for a code that a customer may use.</summary>
        public static bool IsValid(string? code)
            => code != null && Format.IsMatch(code) && !Reserved.Contains(code);

        /// <summary>
        ///     Separates the code from the number. The number may be dialed as usual in Brazil (area code + number,
        ///     with or without a leading zero) or in international digits, optionally after "+" or "00". The result is always "+" and the country code.
        /// </summary>
        public static bool TryParse(string? input, out string code, out string destination)
        {
            code = string.Empty;
            destination = input ?? string.Empty;
            if (input == null || input.Length <= Length)
                return false;

            var candidate = input.Substring(0, Length);
            if (!IsValid(candidate) || !TryNormalizeDestination(input.Substring(Length), out var normalized))
                return false;

            code = candidate;
            destination = normalized;
            return true;
        }

        private static readonly Regex National = new Regex(@"\A0?(?<number>[1-9][1-9](?:9[0-9]{8}|[2-5][0-9]{7}))\z", RegexOptions.CultureInvariant);
        private static readonly Regex TollFree = new Regex(@"\A0(?<number>800[0-9]{7})\z", RegexOptions.CultureInvariant);

        private static readonly Regex Local = new Regex(@"\A(?:9[0-9]{8}|[2-5][0-9]{7})\z", RegexOptions.CultureInvariant);

        private static bool TryNormalizeDestination(string dialed, out string destination)
        {
            destination = string.Empty;
            if (!dialed.StartsWith("+", StringComparison.Ordinal))
            {
                var national = National.Match(dialed);
                if (!national.Success)
                    national = TollFree.Match(dialed);
                if (national.Success)
                {
                    destination = "+55" + national.Groups["number"].Value;
                    return true;
                }
            }

            // Without an area code the number would be read as another country's.
            if (Local.IsMatch(dialed))
                return false;

            var digits = dialed.StartsWith("+", StringComparison.Ordinal) ? dialed.Substring(1)
                : dialed.StartsWith("00", StringComparison.Ordinal) ? dialed.Substring(2) : dialed;
            if (!OutboundPilotDialing.IsPublicNumber(digits))
                return false;

            destination = "+" + digits;
            return true;
        }

        /// <summary>
        ///     Finds another enabled route that makes <paramref name="item"/>'s code ambiguous. One code selects one
        ///     service, trunk or WhatsApp line; several numbers of the same service may share it.
        /// </summary>
        /// <param name="sameGroup">Ids saved together with the item, which share its code on purpose.</param>
        public static OutboundRouteSource? FindConflict(OutboundRouteSource item, IEnumerable<OutboundRouteSource> others,
            ICollection<Guid>? sameGroup = null)
        {
            if (string.IsNullOrEmpty(item.DialPrefix))
                return null;

            var list = others as IReadOnlyCollection<OutboundRouteSource> ?? others.ToArray();
            var grouped = new HashSet<Guid>(list
                .Where(other => other.Group?.SourceIds.Contains(item.Id) == true)
                .SelectMany(other => other.Group!.SourceIds));

            return list.FirstOrDefault(other => other.Id != item.Id
                && other.ContextId == item.ContextId
                && other.Enabled
                && other.AdministrativeState != OutboundAdministrativeState.Revoked
                && other.DialPrefix == item.DialPrefix
                && sameGroup?.Contains(other.Id) != true
                && !grouped.Contains(other.Id)
                && !SharesResource(item, other));
        }

        private static bool SharesResource(OutboundRouteSource left, OutboundRouteSource right)
            => left.Kind == OutboundRouteSourceKind.SERVICE && right.Kind == OutboundRouteSourceKind.SERVICE
                && left.ServiceId.HasValue && left.ServiceId == right.ServiceId;

        /// <summary>True when the customer allowed calls made with this code to continue through the ordinary list.</summary>
        public static bool FollowsList(string? code, IEnumerable<OutboundRouteSource> routes)
            => !string.IsNullOrEmpty(code)
                && routes.Any(route => route.Enabled && route.DialPrefix == code && route.FollowListOnFailure);

        /// <summary>
        ///     True when the code belongs to WhatsApp routes only. Those calls are not telephony: they need neither an
        ///     identified telephone number nor telephony credit.
        /// </summary>
        public static bool IsWhatsApp(string? code, IEnumerable<OutboundRouteSource> routes)
        {
            if (string.IsNullOrEmpty(code))
                return false;
            var selected = routes.Where(route => route.Enabled && route.DialPrefix == code).ToArray();
            return selected.Length > 0 && selected.All(route => route.Kind == OutboundRouteSourceKind.WHATSAPP);
        }
    }
}
