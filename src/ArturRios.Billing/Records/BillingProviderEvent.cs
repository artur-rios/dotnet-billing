namespace ArturRios.Billing;

/// <summary>One authentic event from a provider, about a subscription, a one-off purchase, or neither.</summary>
public sealed record BillingProviderEvent
{
    /// <summary>Creates an event.</summary>
    /// <param name="eventId">The provider's event id, for the app's de-duplication.</param>
    /// <param name="eventType">The provider's event type, as sent.</param>
    /// <param name="occurredAt">When the provider says the event occurred.</param>
    /// <param name="subscription">The subscription the event is about; not with <paramref name="purchase"/>.</param>
    /// <param name="purchase">The one-off purchase the event is about; not with <paramref name="subscription"/>.</param>
    /// <exception cref="ArgumentException">
    /// The id or type is empty, or the event carries both a subscription and a purchase.
    /// </exception>
    public BillingProviderEvent(string eventId, string eventType, DateTimeOffset occurredAt,
        ProviderSubscription? subscription = null, ProviderPurchase? purchase = null)
    {
        if (subscription is not null && purchase is not null)
        {
            throw new ArgumentException("An event is about a subscription or a purchase, not both.", nameof(purchase));
        }

        EventId = Guard.NotBlank(eventId, nameof(eventId));
        EventType = Guard.NotBlank(eventType, nameof(eventType));
        OccurredAt = occurredAt;
        Subscription = subscription;
        Purchase = purchase;
    }

    /// <summary>The provider's event id, for the app's de-duplication.</summary>
    public string EventId { get; }

    /// <summary>The provider's event type, as sent.</summary>
    public string EventType { get; }

    /// <summary>When the provider says the event occurred.</summary>
    public DateTimeOffset OccurredAt { get; }

    /// <summary>The subscription the event is about, if any; never set together with <see cref="Purchase"/>.</summary>
    public ProviderSubscription? Subscription { get; }

    /// <summary>The one-off purchase the event is about, if any; never set together with <see cref="Subscription"/>.</summary>
    public ProviderPurchase? Purchase { get; }
}
