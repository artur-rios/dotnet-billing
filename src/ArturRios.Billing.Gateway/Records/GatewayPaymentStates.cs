namespace ArturRios.Billing.Gateway;

/// <summary>A payment's state at the company.</summary>
public enum GatewayPaymentStates
{
    /// <summary>
    /// The company has not settled the payment yet; a gateway event or <see cref="IPaymentGateway.GetPaymentAsync"/>
    /// settles it.
    /// </summary>
    Pending,

    /// <summary>The payment was made.</summary>
    Succeeded,

    /// <summary>The payment failed and will not be made.</summary>
    Failed,

    /// <summary>The payment waits for a step only the customer can take, such as 3-D Secure.</summary>
    NeedsCustomer,

    /// <summary>The payment was canceled, or expired, before it was made.</summary>
    Canceled
}
