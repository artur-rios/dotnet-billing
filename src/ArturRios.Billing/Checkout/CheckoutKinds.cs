namespace ArturRios.Billing;

/// <summary>What a checkout sells.</summary>
public enum CheckoutKinds
{
    /// <summary>A subscription to a plan, billed every cycle.</summary>
    Subscription,

    /// <summary>A one-off purchase of a product.</summary>
    Purchase
}
