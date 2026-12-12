namespace ArturRios.Billing.Gateway;

/// <summary>What reading a company's notification answered: the outcome, and the event exactly when Accepted.</summary>
public sealed record NotificationResult
{
    /// <summary>Creates a notification result.</summary>
    /// <param name="outcome">How reading the notification ended.</param>
    /// <param name="event">The event: set when <paramref name="outcome"/> is Accepted, and only then.</param>
    /// <exception cref="ArgumentException">The event is missing for Accepted, or set for another outcome.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="outcome"/> is not a defined outcome.</exception>
    public NotificationResult(NotificationOutcomes outcome, GatewayEvent? @event = null)
    {
        if (!Enum.IsDefined(outcome))
        {
            throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Not a defined notification outcome.");
        }

        if ((outcome == NotificationOutcomes.Accepted) != @event is not null)
        {
            throw new ArgumentException("A notification result carries an event exactly when it is Accepted.",
                nameof(@event));
        }

        Outcome = outcome;
        Event = @event;
    }

    /// <summary>A Refused result.</summary>
    public static NotificationResult Refused { get; } = new(NotificationOutcomes.Refused);

    /// <summary>An Ignored result.</summary>
    public static NotificationResult Ignored { get; } = new(NotificationOutcomes.Ignored);

    /// <summary>An Unavailable result.</summary>
    public static NotificationResult Unavailable { get; } = new(NotificationOutcomes.Unavailable);

    /// <summary>How reading the notification ended.</summary>
    public NotificationOutcomes Outcome { get; }

    /// <summary>The neutral event, set exactly when the outcome is Accepted.</summary>
    public GatewayEvent? Event { get; }

    /// <summary>An Accepted result carrying <paramref name="event"/>.</summary>
    /// <param name="event">The event the notification reads as.</param>
    /// <exception cref="ArgumentException"><paramref name="event"/> is null.</exception>
    public static NotificationResult Accepted(GatewayEvent @event) => new(NotificationOutcomes.Accepted, @event);
}
