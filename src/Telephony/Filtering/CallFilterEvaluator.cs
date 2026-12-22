#if NET7_0_OR_GREATER
using Sufficit.Telephony.InterConnection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace Sufficit.Telephony.Filtering
{
    /// <summary>
    /// Validated, immutable filter, without database or Asterisk. The real call and the test screen share it.
    /// Customer expressions run without backtracking, so a bad one cannot stall the calls of others.
    /// </summary>
    public sealed class CallFilterEvaluator
    {
        public const int MaxRules = 50;
        public const int MaxTargets = 50;
        public const int MaxConditions = 20;
        public const int MaxValues = 500;
        public const int MaxExpressions = 20;
        public const int MaxValueLength = 500;
        public const int MaxTitleLength = 100;

        private sealed record Condition(Func<Subject, bool> Matches, bool Negated);
        private sealed record Rule(Guid Id, int Position, string Destination, bool MatchAll, Condition[] Conditions);

        private sealed class Subject
        {
            public Subject(CallFilterCall call)
            {
                Call = call;
                Hidden = call.Hidden || CallerNumber.IsHiddenText(call.Caller);
                Number = CallerNumber.Parse(Hidden ? null : call.Caller);
            }
            public CallFilterCall Call { get; }
            public bool Hidden { get; }
            public CallerNumber Number { get; }
        }

        private readonly Rule[] _rules;
        private readonly string _default;

        private CallFilterEvaluator(CallFilter filter, Rule[] rules, string fallback, string failure, IReadOnlySet<string> fields)
        { Id = filter.Id; UpdatedAtUtc = filter.UpdatedAtUtc; _rules = rules; _default = fallback; FailureDestination = failure; Fields = fields; }

        public Guid Id { get; }
        public DateTime UpdatedAtUtc { get; }

        /// <summary>Destination the node retains to use while the service is down.</summary>
        public string FailureDestination { get; }

        /// <summary>Fields tested by enabled rules, so the caller reads only these from the channel.</summary>
        public IReadOnlySet<string> Fields { get; }

        /// <summary>Validates and compiles. <paramref name="error"/> is in Portuguese, for the user.</summary>
        public static bool TryCreate(CallFilter filter, out CallFilterEvaluator? evaluator, out string? error)
        {
            evaluator = null;
            try { evaluator = Create(filter); error = null; return true; }
            catch (FormatException ex) { error = ex.Message; return false; }
        }

        public CallFilterDecision Evaluate(CallFilterCall call)
        {
            var subject = new Subject(call);
            foreach (var rule in _rules)
            {
                int? decisive = null;
                bool matched;
                if (rule.MatchAll) matched = Array.TrueForAll(rule.Conditions, c => c.Matches(subject) != c.Negated);
                else
                {
                    var index = Array.FindIndex(rule.Conditions, c => c.Matches(subject) != c.Negated);
                    matched = index >= 0;
                    if (matched) decisive = index + 1;
                }
                if (matched)
                    return new CallFilterDecision { Destination = rule.Destination, Reason = CallFilterDecision.Rule, Position = rule.Position, RuleId = rule.Id, Condition = decisive };
            }
            return new CallFilterDecision { Destination = _default, Reason = CallFilterDecision.Default };
        }

        private static CallFilterEvaluator Create(CallFilter filter)
        {
            if (string.IsNullOrWhiteSpace(filter.Title) || filter.Title.Trim().Length > MaxTitleLength)
                throw new FormatException($"Informe um nome de até {MaxTitleLength} caracteres.");
            var targets = new Dictionary<Guid, string>();
            if (filter.Targets is null || filter.Rules is null) throw new FormatException("Filtro incompleto.");
            if (filter.Targets.Count > MaxTargets) throw new FormatException($"Use no máximo {MaxTargets} destinos.");
            if (filter.Rules.Count > MaxRules) throw new FormatException($"Use no máximo {MaxRules} regras.");
            foreach (var target in filter.Targets)
            {
                if (target is null || target.Id == Guid.Empty || (target.Title?.Length ?? 0) > MaxTitleLength) throw new FormatException("Destino do filtro inválido.");
                if (!targets.TryAdd(target.Id, Route(target.Destination, "Escolha para onde vai cada destino do filtro.")))
                    throw new FormatException("Há destinos repetidos no filtro.");
            }
            var failure = Route(filter.FailureDestination, "Escolha o destino de falha.");
            var fallback = string.IsNullOrWhiteSpace(filter.DefaultDestination) ? failure : Route(filter.DefaultDestination, "Destino de quando nenhuma regra serve inválido.");

            var fields = new HashSet<string>(StringComparer.Ordinal);
            var rules = new List<Rule>();
            for (var i = 0; i < filter.Rules.Count; i++)
            {
                var rule = filter.Rules[i]; var label = $"Regra {i + 1}: ";
                if (rule is null || rule.Conditions is null || rule.Conditions.Count == 0) throw new FormatException(label + "inclua pelo menos uma condição.");
                if ((rule.Title?.Length ?? 0) > MaxTitleLength) throw new FormatException(label + $"use um nome de até {MaxTitleLength} caracteres.");
                if (rule.Conditions.Count > MaxConditions) throw new FormatException(label + $"use no máximo {MaxConditions} condições.");
                var destination = failure;
                if (rule.TargetId is { } id && !targets.TryGetValue(id, out destination!)) throw new FormatException(label + "o destino escolhido não existe mais.");
                Condition[] conditions;
                try { conditions = rule.Conditions.Select(c => new Condition(Compile(c), c.Negated)).ToArray(); }
                catch (FormatException ex) { throw new FormatException(label + ex.Message); }
                if (!rule.Enabled) continue;
                fields.UnionWith(rule.Conditions.Select(c => c.Field));
                rules.Add(new Rule(rule.Id, i + 1, destination, rule.MatchAll, conditions));
            }
            return new CallFilterEvaluator(filter, rules.ToArray(), fallback, failure, fields);
        }

        private static string Route(string? value, string message)
            => CustomerInterconnectionIngress.ValidDestination(value) ? value! : throw new FormatException(message);

        private static Func<Subject, bool> Compile(CallFilterCondition? condition)
        {
            if (condition?.Field is null || !CallFilterField.Operators.TryGetValue(condition.Field, out var operators)) throw new FormatException("condição desconhecida.");
            if (!operators.Contains(condition.Operator, StringComparer.Ordinal)) throw new FormatException("comparação não aceita nesse campo.");
            if (condition.Field == CallFilterField.Hidden) return s => s.Hidden;

            var values = (condition.Values ?? new List<string>()).Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.Trim()).Distinct(StringComparer.Ordinal).ToArray();
            if (values.Length == 0) throw new FormatException("informe pelo menos um valor.");
            if (values.Length > MaxValues) throw new FormatException($"use no máximo {MaxValues} valores por condição.");
            if (values.Any(v => v.Length > MaxValueLength)) throw new FormatException($"cada valor pode ter até {MaxValueLength} caracteres.");

            if (condition.Operator == CallFilterOperator.Regex) return Expression(Reader(condition.Field), values);
            switch (condition.Field)
            {
                case CallFilterField.Area:
                    if (values.Any(v => v.Length != 2 || v.Any(c => c < '1' || c > '9'))) throw new FormatException("DDD deve ter dois números, como 67.");
                    return s => s.Number.Area is { } area && values.Contains(area);
                case CallFilterField.Line:
                    if (values.Any(v => !CallerLine.All.Contains(v))) throw new FormatException("tipo de linha desconhecido.");
                    return s => s.Number.Line is { } line && values.Contains(line);
                case CallFilterField.Interconnection:
                    var ids = values.Select(v => Guid.TryParse(v, out var id) ? id : throw new FormatException("interconexão inválida.")).ToHashSet();
                    return s => Guid.TryParse(s.Call.Interconnection, out var id) && ids.Contains(id);
                case CallFilterField.Address:
                    return Address(values, condition.Operator == CallFilterOperator.Network);
                case CallFilterField.Caller:
                case CallFilterField.Called:
                    return Phone(condition.Field, condition.Operator, values);
            }
            return Text(Reader(condition.Field), condition.Operator, values);
        }

        private static Func<Subject, string?> Reader(string field) => field switch
        {
            CallFilterField.Caller => s => s.Number.Number,
            // A withheld number stays unknown even when the carrier sends it.
            CallFilterField.CallerRaw => s => s.Hidden ? null : s.Call.Caller,
            CallFilterField.Name => s => s.Call.Name,
            CallFilterField.Called => s => CallerNumber.Parse(s.Call.Called).Number,
            CallFilterField.Channel => s => s.Call.Channel,
            CallFilterField.Endpoint => s => s.Call.Endpoint,
            _ => throw new FormatException("condição desconhecida."),
        };

        private static Func<Subject, bool> Expression(Func<Subject, string?> read, string[] values)
        {
            if (values.Length > MaxExpressions) throw new FormatException($"use no máximo {MaxExpressions} expressões por condição.");
            Regex[] expressions;
            try { expressions = values.Select(v => new Regex(v, RegexOptions.NonBacktracking | RegexOptions.CultureInvariant)).ToArray(); }
            catch (ArgumentException ex) { throw new FormatException("expressão inválida: " + ex.Message); }
            catch (NotSupportedException) { throw new FormatException("a expressão usa um recurso não aceito (referência anterior, lookaround ou repetição grande demais)."); }
            return s => read(s) is { Length: > 0 } text && expressions.Any(e => e.IsMatch(text));
        }

        /// <summary>Numbers accept the usual formatting, and "starts with" accepts the number with or without 55.</summary>
        private static Func<Subject, bool> Phone(string field, string comparison, string[] values)
        {
            var read = Reader(field);
            if (comparison == CallFilterOperator.EqualTo)
            {
                var numbers = values.Select(v => CallerNumber.Parse(v).Number).Where(v => v is not null).ToHashSet(StringComparer.OrdinalIgnoreCase);
                return s => read(s) is { } number && numbers.Contains(number);
            }
            var parts = values.Select(v => new string(v.Where(char.IsAsciiLetterOrDigit).ToArray())).ToArray();
            if (parts.Any(p => p.Length == 0)) throw new FormatException("informe os números da comparação.");
            var match = Text(s => read(s), comparison, parts);
            if (comparison != CallFilterOperator.StartsWith) return match;
            var national = Text(s => read(s) is { Length: 12 or 13 } n && n.StartsWith("55", StringComparison.Ordinal) ? n[2..] : null, comparison, parts);
            return s => match(s) || national(s);
        }

        private static Func<Subject, bool> Text(Func<Subject, string?> read, string comparison, string[] values)
        {
            const StringComparison Ignore = StringComparison.OrdinalIgnoreCase;
            Func<string, string, bool> compare = comparison switch
            {
                CallFilterOperator.EqualTo => (text, value) => text.Equals(value, Ignore),
                CallFilterOperator.StartsWith => (text, value) => text.StartsWith(value, Ignore),
                CallFilterOperator.EndsWith => (text, value) => text.EndsWith(value, Ignore),
                CallFilterOperator.Contains => (text, value) => text.Contains(value, Ignore),
                _ => throw new FormatException("comparação não aceita nesse campo."),
            };
            return s =>
            {
                var text = read(s);
                return !string.IsNullOrEmpty(text) && Array.Exists(values, value => compare(text, value));
            };
        }

        private static Func<Subject, bool> Address(string[] values, bool network)
        {
            var networks = values.Select(v =>
            {
                var parts = v.Split('/');
                if (parts.Length == (network ? 2 : 1) && IPAddress.TryParse(parts[0], out var address))
                {
                    var size = address.GetAddressBytes().Length * 8;
                    if (!network) return (Bytes: Canonical(address), Bits: Canonical(address).Length * 8);
                    if (int.TryParse(parts[1], out var bits) && bits >= 0 && bits <= size && !address.IsIPv4MappedToIPv6) return (Bytes: address.GetAddressBytes(), Bits: bits);
                }
                throw new FormatException(network ? "rede inválida; use o formato 45.6.116.0/24." : "endereço IP inválido.");
            }).ToArray();
            return s => IPAddress.TryParse(s.Call.Address, out var ip) && Canonical(ip) is var bytes && Array.Exists(networks, n => Inside(bytes, n.Bytes, n.Bits));
        }

        private static byte[] Canonical(IPAddress address)
            => (address.AddressFamily == AddressFamily.InterNetworkV6 && address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address).GetAddressBytes();

        private static bool Inside(byte[] address, byte[] network, int bits)
        {
            if (address.Length != network.Length) return false;
            for (var i = 0; bits > 0; i++, bits -= 8)
            {
                var mask = bits >= 8 ? 0xFF : 0xFF << (8 - bits) & 0xFF;
                if ((address[i] & mask) != (network[i] & mask)) return false;
            }
            return true;
        }
    }
}
#endif
