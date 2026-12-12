using System;
using System.Collections.Generic;
using System.Linq;

namespace Sufficit.Finance
{
    /// <summary>
    /// Presents the provider-aware, non-sensitive readiness of a payer before
    /// the durable issuance command is submitted.
    /// </summary>
    public class BankSlipPayerReadiness
    {
        public Guid ContextId { get; set; }
        public string Provider { get; set; } = string.Empty;
        public bool Ready { get; set; }
        /// <summary>Optional navigation hint for issuers authorized to manage the responsible payer.</summary>
        public Guid? FinancialResponsibleContextId { get; set; }
        /// <summary>Non-sensitive tenant UI preferences for authorized issuers.</summary>
        public bool AmountChangeOnWheel { get; set; }
        /// <summary>Allow ArrowUp/ArrowDown changes independently of mouse-wheel changes.</summary>
        public bool AmountChangeOnArrowKeys { get; set; } = true;
        public decimal AmountWheelStep { get; set; } = 1m;
        public IReadOnlyList<BankSlipPayerReadinessCheck> Checks { get; set; }
            = Array.Empty<BankSlipPayerReadinessCheck>();

        /// <summary>Finds the financial restriction separately from missing contact information.</summary>
        public BankSlipPayerReadinessCheck? GetBillingBlock()
            => Checks.FirstOrDefault(check => !check.Valid && check.Code == DirectBillingDisabledException.ErrorCode);

        /// <summary>Applies the same blocking state at preflight and after a late issuance conflict.</summary>
        public void BlockDirectBilling(Guid? responsibleContextId, string guidance)
        {
            Ready = false;
            FinancialResponsibleContextId = responsibleContextId;
            Checks = Checks.Where(check => check.Code != DirectBillingDisabledException.ErrorCode)
                .Prepend(new BankSlipPayerReadinessCheck
                {
                    Code = DirectBillingDisabledException.ErrorCode,
                    Label = "Cobrança direta desabilitada",
                    Valid = false,
                    Guidance = guidance
                }).ToArray();
        }
    }
}
