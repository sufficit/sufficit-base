using System;

namespace Sufficit.Resources.Fail2Ban;

/// <summary>Operadores autorizados e nós disponíveis para o atendimento de telefonia.</summary>
public sealed class Fail2BanSipOptions
{
    public Guid[] Operators { get; set; } = Array.Empty<Guid>();
    public Fail2BanSipNode[] Nodes { get; set; } = Array.Empty<Fail2BanSipNode>();
}
