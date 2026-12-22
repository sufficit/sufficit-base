using System;

namespace Sufficit.Resources.Fail2Ban;

/// <summary>Active entry of the fail2ban allowlist of the voice nodes; null <see cref="Server"/> = every node.</summary>
public sealed record Fail2BanIgnoreEntry(Guid Id, string Address, string? Server, string Reason, Guid? CreatedBy, DateTime CreatedAtUtc);
