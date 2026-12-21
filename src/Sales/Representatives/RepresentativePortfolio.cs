using System;
using System.Collections.Generic;

namespace Sufficit.Sales
{
    /// <summary>Resolves customer roles for the service statement and its presentation.</summary>
    public static class RepresentativePortfolio
    {
        /// <summary>Author of referrals inferred by the commission worker from old sale marks.</summary>
        public static readonly Guid AutomaticAssignmentActor = new Guid("00000000-0000-0000-0000-00000000f002");

        /// <summary>
        /// A payer copied to the commissioned field could also get an automatic referral.
        /// While the payer covers the customer, only an explicit commercial role qualifies.
        /// Evaluate at the charge time for billing and at the current time for the active portfolio.
        /// </summary>
        public static RepresentativeRoles RolesAt(IEnumerable<RepresentativeAssignment> assignments,
            Guid customerId, Guid representativeId, DateTime atUtc)
        {
            var roles = RepresentativeRoles.None;
            var inferred = false;
            foreach (var row in assignments)
            {
                if (row.CustomerId != customerId || row.RepresentativeId != representativeId || !row.IsActiveAt(atUtc))
                    continue;
                if (row.Roles == RepresentativeRoles.Referral && row.CreatedBy == AutomaticAssignmentActor)
                    inferred = true;
                else
                    roles |= row.Roles;
            }
            if (inferred && !roles.HasFlag(RepresentativeRoles.FinancialResponsible))
                roles |= RepresentativeRoles.Referral;
            return roles;
        }
    }
}
