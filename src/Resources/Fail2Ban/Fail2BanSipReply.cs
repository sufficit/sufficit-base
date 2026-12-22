namespace Sufficit.Resources.Fail2Ban;

/// <summary>Estado confirmado pelo nó de telefonia após a operação solicitada.</summary>
public sealed record Fail2BanSipReply(string Ip, string[] Jails, bool? Released);
