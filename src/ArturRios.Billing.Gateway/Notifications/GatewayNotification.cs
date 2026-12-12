namespace ArturRios.Billing.Gateway;

/// <summary>
/// A request the engine received at an account's notification address, handed to the gateway as it arrived.
/// </summary>
public sealed record GatewayNotification
{
    /// <summary>
    /// The request's headers, matched in any case: the notification keeps a copy built with
    /// <see cref="WebhookHeaders.From(IEnumerable{KeyValuePair{string, string}})"/>, which an engine also uses to turn
    /// its framework's multi-value headers into this form.
    /// </summary>
    /// <exception cref="ArgumentNullException">Set to null.</exception>
    public required IReadOnlyDictionary<string, string> Headers
    {
        get;
        init => field = WebhookHeaders.From(value);
    }

    /// <summary>
    /// The request's body, unparsed. An empty body is kept, for the gateway to refuse, so reading a request never
    /// throws.
    /// </summary>
    /// <exception cref="ArgumentNullException">Set to null.</exception>
    public required string Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(Body));
    }
}
