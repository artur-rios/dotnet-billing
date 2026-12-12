namespace ArturRios.Billing;

/// <summary>
/// Whether the provider canceled a subscription. Canceled is answered only on the provider's own word: a subscription
/// that cannot be read, or whose status the provider does not document, is answered
/// <see cref="BillingOutcomes.Unavailable"/> instead.
/// </summary>
public enum SubscriptionCancellationStates
{
    /// <summary>The provider has not ended the subscription, including one set to cancel at the end of its period.</summary>
    NotCanceled,

    /// <summary>The provider says the subscription is canceled.</summary>
    Canceled
}
