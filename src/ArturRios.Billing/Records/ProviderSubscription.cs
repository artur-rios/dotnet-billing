namespace ArturRios.Billing;

/// <summary>A subscription as the provider reported it, in neutral terms.</summary>
public sealed record ProviderSubscription
{
    /// <summary>The provider's subscription id, kept exactly as the provider gave it.</summary>
    /// <exception cref="ArgumentException">The id is null, empty or white space.</exception>
    public required string Id { get; init => field = Guard.NotBlank(value, nameof(Id)); }

    /// <summary>The provider's customer id, when it reported one.</summary>
    public string? CustomerId { get; init; }

    /// <summary>The neutral state; <see cref="SubscriptionStates.Unknown"/> for a status the provider does not document.</summary>
    public required SubscriptionStates State { get; init; }

    /// <summary>The status exactly as the provider reported it.</summary>
    /// <exception cref="ArgumentException">The status is null, empty or white space.</exception>
    public required string RawStatus { get; init => field = Guard.NotBlank(value, nameof(RawStatus)); }

    /// <summary>The app's plan code; null when the provider's id is not in the plan map.</summary>
    public string? PlanCode { get; init; }

    /// <summary>The plan's cycle; null when <see cref="PlanCode"/> is.</summary>
    public BillingCycles? Cycle { get; init; }

    /// <summary>The number of seats, at least 1.</summary>
    /// <exception cref="ArgumentException">The quantity is below 1.</exception>
    public required int Quantity { get; init => field = Guard.AtLeastOne(value, nameof(Quantity)); }

    /// <summary>The end of the trial configured at the provider, when there is one.</summary>
    public DateTimeOffset? TrialEndsAt { get; init; }

    /// <summary>The end of the current billing period, when the provider reported it.</summary>
    public DateTimeOffset? PeriodEndsAt { get; init; }

    /// <summary>
    /// Whether the subscription is set to cancel when its period ends, whatever its <see cref="State"/>: some
    /// providers still report a canceling subscription as active.
    /// </summary>
    public bool CancelsAtPeriodEnd { get; init; }

    /// <summary>When a scheduled cancellation takes effect, when there is one.</summary>
    public DateTimeOffset? CancelsAt { get; init; }

    /// <summary>
    /// The app's reference, set only when the reference's proof verified, and null otherwise: a missing, malformed
    /// or wrong proof reports no reference.
    /// </summary>
    public string? Reference { get; init; }
}
