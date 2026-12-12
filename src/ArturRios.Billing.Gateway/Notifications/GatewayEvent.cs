namespace ArturRios.Billing.Gateway;

/// <summary>
/// One neutral event a company's notification reports: the company's own event id, so the engine applies each at most
/// once, what happened, the object it names, the reference the engine set on that object, and when it occurred.
/// </summary>
/// <remarks>
/// The object is, by type: the payment's id (Payment events); the refund's id (Refund events); the disputed payment's
/// id, with the dispute's in <see cref="DisputeId"/> (Dispute events); the card confirmation's
/// <see cref="CardConfirmation.ConfirmationId"/> (MethodSaved, MethodSaveFailed); or the saved method's token
/// (MethodUpdated, MethodRemoved).
/// </remarks>
public sealed record GatewayEvent
{
    /// <summary>Creates a gateway event.</summary>
    /// <param name="eventId">The company's event id.</param>
    /// <param name="type">What happened.</param>
    /// <param name="objectId">The id of the object the event names, by type.</param>
    /// <param name="occurredAt">When the company says it occurred.</param>
    /// <param name="reference">The reference the engine set on the object, when there is one.</param>
    /// <param name="disputeId">The company's dispute id: set on Dispute events, and only there.</param>
    /// <exception cref="ArgumentException">
    /// The event id or the object id is empty, or the dispute id is missing on a Dispute event or set on another.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="type"/> is not a defined type.</exception>
    public GatewayEvent(string eventId, GatewayEventTypes type, string objectId, DateTimeOffset occurredAt,
        string? reference = null, string? disputeId = null)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Not a defined gateway event type.");
        }

        var isDispute = type is GatewayEventTypes.DisputeOpened or GatewayEventTypes.DisputeUpdated
            or GatewayEventTypes.DisputeClosed;
        if (isDispute)
        {
            Guard.NotBlank(disputeId, nameof(disputeId));
        }
        else if (disputeId is not null)
        {
            throw new ArgumentException($"A {type} event carries no dispute id.", nameof(disputeId));
        }

        EventId = Guard.NotBlank(eventId, nameof(eventId));
        Type = type;
        ObjectId = Guard.NotBlank(objectId, nameof(objectId));
        OccurredAt = occurredAt;
        Reference = reference;
        DisputeId = disputeId;
    }

    /// <summary>The company's event id, for applying each event at most once.</summary>
    public string EventId { get; }

    /// <summary>What happened.</summary>
    public GatewayEventTypes Type { get; }

    /// <summary>
    /// The object the event names, by type: a payment, a refund, the disputed payment, a card confirmation or a saved
    /// method.
    /// </summary>
    public string ObjectId { get; }

    /// <summary>The company's dispute id, on Dispute events only.</summary>
    public string? DisputeId { get; }

    /// <summary>The reference the engine set on the object, when there is one.</summary>
    public string? Reference { get; }

    /// <summary>When the company says the event occurred.</summary>
    public DateTimeOffset OccurredAt { get; }
}
