namespace Sufficit.Resources.Fail2Ban;

/// <summary>Nó SIP com identidade SSH previamente verificada.</summary>
public sealed class Fail2BanSipNode
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string HostKeySha256 { get; set; } = "";
}
