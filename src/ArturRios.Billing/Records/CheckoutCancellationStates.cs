namespace ArturRios.Billing;

/// <summary>How cancelling a checkout ended.</summary>
public enum CheckoutCancellationStates
{
    /// <summary>The checkout is canceled; the customer can no longer pay it.</summary>
    Canceled,

    /// <summary>The checkout had already expired.</summary>
    AlreadyExpired,

    /// <summary>The checkout had already been paid.</summary>
    AlreadyPaid,

    /// <summary>
    /// The provider cannot cancel the checkout; it stays payable until it expires on its own, at
    /// <see cref="CheckoutCancellation.ExpiresAt"/>.
    /// </summary>
    NotCancelable
}
