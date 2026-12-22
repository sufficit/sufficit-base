using System.Text.Json.Serialization;

namespace Sufficit.Resources.Fail2Ban;

/// <summary>Liberação pontual de um IP em uma regra SIP de um único nó.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record Fail2BanSipUnbanRequest(string Ip, string Node, string Jail, string Reason);
