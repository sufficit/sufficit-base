using System;
using System.Text.Json.Serialization;

namespace Sufficit.Resources.Fail2Ban;

/// <summary>Null blocked means the node could not be verified. Released counts only a confirmed removal.</summary>
public sealed record Fail2BanSipStatus(string Node, string Ip, DateTimeOffset CheckedAtUtc,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] bool Read,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] bool? Blocked,
    string[]? Jails,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] bool? Released);
