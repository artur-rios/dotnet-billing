namespace ArturRios.Billing;

/// <summary>
/// What reading a webhook found: <see cref="Invalid"/>, <see cref="Unreadable"/>, or one <see cref="Event"/>. The
/// hierarchy is closed: these three are its only cases.
/// </summary>
public abstract class WebhookReading
{
    private WebhookReading()
    {
    }

    /// <summary>The request is not authentic: its signature is missing, wrong, or outside the provider's tolerance.</summary>
    public sealed class Invalid : WebhookReading
    {
        private Invalid()
        {
        }

        /// <summary>The one Invalid reading.</summary>
        public static Invalid Instance { get; } = new();
    }

    /// <summary>The request is authentic, but its body cannot be read as an event the contract knows.</summary>
    public sealed class Unreadable : WebhookReading
    {
        private Unreadable()
        {
        }

        /// <summary>The one Unreadable reading.</summary>
        public static Unreadable Instance { get; } = new();
    }

    /// <summary>The request is authentic and carries one event.</summary>
    public sealed class Event : WebhookReading
    {
        /// <summary>Creates an event reading.</summary>
        /// <param name="billingEvent">The event the request carries.</param>
        /// <exception cref="ArgumentException"><paramref name="billingEvent"/> is null.</exception>
        public Event(BillingProviderEvent billingEvent) =>
            BillingEvent = billingEvent ?? throw new ArgumentException("An event reading needs its event.",
                nameof(billingEvent));

        /// <summary>The event the request carries.</summary>
        public BillingProviderEvent BillingEvent { get; }
    }
}
