namespace ArturRios.Billing.Gateway;

/// <summary>A refund's state at the company.</summary>
public enum GatewayRefundStates
{
    /// <summary>The company has not settled the refund yet; a gateway event settles it.</summary>
    Pending,

    /// <summary>The money was returned.</summary>
    Succeeded,

    /// <summary>The refund failed at the company.</summary>
    Failed
}
