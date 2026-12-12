namespace ArturRios.Billing;

/// <summary>How the customer reaches a checkout.</summary>
public enum CheckoutStyles
{
    /// <summary>The app sends the customer to the provider's own checkout page.</summary>
    Hosted,

    /// <summary>The app's own page opens the provider's checkout inside it.</summary>
    Embedded
}
