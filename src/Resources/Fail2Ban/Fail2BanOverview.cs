using System;

namespace Sufficit.Resources.Fail2Ban;

/// <summary>Resultado administrativo, distinguindo servidores sem bloqueios dos que não responderam.</summary>
public sealed class Fail2BanOverview
{
    public Fail2BanBlockedAddress[] Items { get; set; } = Array.Empty<Fail2BanBlockedAddress>();
    public string[] ReadServers { get; set; } = Array.Empty<string>();
    public string[] UnavailableServers { get; set; } = Array.Empty<string>();
    /// <summary>Centrais consultadas pelo acesso restrito de voz, sem ações administrativas.</summary>
    public string[] SipOnlyServers { get; set; } = Array.Empty<string>();
}
