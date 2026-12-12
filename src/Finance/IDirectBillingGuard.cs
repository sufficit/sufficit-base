using System;
using System.Threading;
using System.Threading.Tasks;
namespace Sufficit.Finance;
public interface IDirectBillingGuard
{
    Task<IDisposable> AcquireDirectBilling(Guid payer, CancellationToken cancellationToken);
}

/// <summary>Direct charging was denied before a payment was requested.</summary>
public sealed class DirectBillingDisabledException : InvalidOperationException
{
    public const string ErrorCode = "direct_billing_disabled";
    public const string RepresentedMessage = "A cobrança direta está desabilitada para este cliente. Selecione o responsável financeiro cadastrado como pagador e confira os dados antes de emitir.";
    public const string PolicyMessage = "A cobrança direta está desabilitada para este cliente. Peça à equipe financeira que confira a configuração de cobrança e o vínculo com o responsável financeiro.";

    /// <summary>Internal routing hint. Verify access to the other context before disclosing it.</summary>
    public Guid? FinancialResponsibleContextId { get; }

    public DirectBillingDisabledException() : this(null) { }

    public DirectBillingDisabledException(Guid? financialResponsibleContextId)
        : base(financialResponsibleContextId.HasValue ? RepresentedMessage : PolicyMessage)
        => FinancialResponsibleContextId = financialResponsibleContextId;
}
