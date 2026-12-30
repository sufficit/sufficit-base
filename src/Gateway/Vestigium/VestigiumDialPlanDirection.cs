namespace Sufficit.Gateway.Vestigium
{
    /// <summary>Which side of the customer's telephony a plan describes.</summary>
    public enum VestigiumDialPlanDirection
    {
        /// <summary>How calls that arrive are answered.</summary>
        Inbound = 0,

        /// <summary>How calls made by the extensions leave.</summary>
        Outbound = 1
    }
}
