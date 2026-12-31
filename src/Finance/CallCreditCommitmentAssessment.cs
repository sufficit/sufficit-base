using System;

namespace Sufficit.Finance
{
    /// <summary>Read-only assessment. An incomplete result cannot authorize a tariff reset.</summary>
    public class CallCreditCommitmentAssessment
    {
        public Guid ContextId { get; set; }
        public DateTime? CycleStartUtc { get; set; }
        public DateTime? CycleEndUtc { get; set; }
        public decimal RequiredAmount { get; set; }
        public decimal? EligibleAmount { get; set; }
        /// <summary>Delivered 0800 credit for incoming special rates only. Null means the evidence is incomplete.</summary>
        public decimal? IncomingEligibleAmount { get; set; }
        /// <summary>Delivered metered top-ups for outbound special rates only. Never includes the 0800 amount.</summary>
        public decimal? OutboundEligibleAmount { get; set; }
        public decimal? MissingAmount { get; set; }
        public CallCreditCommitmentStatus Status { get; set; }
    }
}
