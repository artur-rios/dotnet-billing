namespace ArturRios.Billing.Gateway;

/// <summary>What a gateway event reports; each names one object, by kind.</summary>
public enum GatewayEventTypes
{
    /// <summary>A payment was made; the object is the payment.</summary>
    PaymentSucceeded,

    /// <summary>A payment failed or expired unpaid; the object is the payment.</summary>
    PaymentFailed,

    /// <summary>A payment waits for a step only the customer can take; the object is the payment.</summary>
    PaymentNeedsCustomer,

    /// <summary>A refund was made; the object is the refund.</summary>
    RefundSucceeded,

    /// <summary>A refund failed; the object is the refund.</summary>
    RefundFailed,

    /// <summary>A dispute was opened; the object is the disputed payment, the dispute in its own id.</summary>
    DisputeOpened,

    /// <summary>A dispute changed; the object is the disputed payment, the dispute in its own id.</summary>
    DisputeUpdated,

    /// <summary>A dispute was closed; the object is the disputed payment, the dispute in its own id.</summary>
    DisputeClosed,

    /// <summary>A card was saved; the object is the card confirmation.</summary>
    MethodSaved,

    /// <summary>Saving a card failed; the object is the card confirmation.</summary>
    MethodSaveFailed,

    /// <summary>A saved card changed, such as its expiry; the object is the saved method.</summary>
    MethodUpdated,

    /// <summary>A saved card was removed; the object is the saved method.</summary>
    MethodRemoved
}
