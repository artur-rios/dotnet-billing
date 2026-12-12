namespace ArturRios.Billing;

/// <summary>The neutral state of a subscription, covering every status the providers document.</summary>
public enum SubscriptionStates
{
    /// <summary>Created, but its first payment has not succeeded yet.</summary>
    Incomplete,

    /// <summary>Its first payment never succeeded, and the provider gave up on it.</summary>
    IncompleteExpired,

    /// <summary>In a trial configured on the provider's price or product.</summary>
    Trialing,

    /// <summary>Its trial ended without the subscription becoming active.</summary>
    TrialEnded,

    /// <summary>Paid and running.</summary>
    Active,

    /// <summary>A renewal payment failed and the provider is retrying it.</summary>
    PastDue,

    /// <summary>The provider stopped retrying a failed payment, and the subscription is left unpaid.</summary>
    Unpaid,

    /// <summary>Paused at the provider.</summary>
    Paused,

    /// <summary>Ended by the provider.</summary>
    Canceled,

    /// <summary>
    /// Reported for a status the provider does not document, and never for a documented one. The provider's raw
    /// status is kept in <see cref="ProviderSubscription.RawStatus"/>.
    /// </summary>
    Unknown
}
