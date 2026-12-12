namespace ArturRios.Billing;

/// <summary>When a cancellation takes effect.</summary>
public enum SubscriptionCancellationTimings
{
    /// <summary>The subscription ends now.</summary>
    Immediately,

    /// <summary>
    /// The subscription is set to cancel at the end of its current period, and keeps its state until the provider
    /// ends it.
    /// </summary>
    AtPeriodEnd
}
