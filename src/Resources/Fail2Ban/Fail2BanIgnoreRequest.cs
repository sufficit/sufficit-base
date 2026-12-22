namespace Sufficit.Resources.Fail2Ban;

/// <summary>New fail2ban allowlist entry. <see cref="Server"/> empty or null = every voice node.</summary>
public sealed class Fail2BanIgnoreRequest
{
    /// <summary>IPv4/IPv6 address or CIDR (at least /16 IPv4, /32 IPv6).</summary>
    public string? Address { get; set; }

    /// <summary>Node system name (e.g. <c>eveo-alpha</c>); empty applies to every node.</summary>
    public string? Server { get; set; }

    /// <summary>Why it is never banned (carrier, customer provider).</summary>
    public string? Reason { get; set; }
}
