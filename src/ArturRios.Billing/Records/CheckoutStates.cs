namespace ArturRios.Billing;

/// <summary>Where a checkout stands.</summary>
public enum CheckoutStates
{
    /// <summary>The customer can still pay.</summary>
    Open,

    /// <summary>The customer has paid, and the provider has not confirmed the payment yet.</summary>
    Processing,

    /// <summary>Paid and confirmed.</summary>
    Paid,

    /// <summary>The payment failed.</summary>
    Failed,

    /// <summary>The checkout expired before it was paid.</summary>
    Expired,

    /// <summary>The checkout was canceled before it was paid.</summary>
    Canceled
}
