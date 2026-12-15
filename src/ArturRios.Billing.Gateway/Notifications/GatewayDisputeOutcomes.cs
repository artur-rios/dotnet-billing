namespace ArturRios.Billing.Gateway;

/// <summary>How a dispute ended, as a DisputeClosed event reports it.</summary>
public enum GatewayDisputeOutcomes
{
    /// <summary>The seller keeps the money: the dispute was decided for the seller, or closed without a chargeback.</summary>
    Won,

    /// <summary>The money was returned to the customer's bank.</summary>
    Lost
}
