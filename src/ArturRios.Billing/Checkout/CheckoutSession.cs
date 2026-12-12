namespace ArturRios.Billing;

/// <summary>An open checkout: where to send the customer, or what the app's page needs to open it.</summary>
public sealed record CheckoutSession
{
    private CheckoutSession(string id, CheckoutStyles style, Uri? url, string? clientSecret, DateTimeOffset? expiresAt)
    {
        Id = Guard.NotBlank(id, nameof(id));
        Style = style;
        Url = url;
        ClientSecret = clientSecret;
        ExpiresAt = expiresAt;
    }

    /// <summary>The provider's checkout id.</summary>
    public string Id { get; }

    /// <summary>The style the session was opened in.</summary>
    public CheckoutStyles Style { get; }

    /// <summary>Where to send the customer (Hosted), or what the app's page opens (Embedded, when the provider uses one).</summary>
    public Uri? Url { get; }

    /// <summary>What an embedded checkout needs, when the provider uses one; never set for Hosted.</summary>
    public string? ClientSecret { get; }

    /// <summary>When the provider expires the checkout, when it said.</summary>
    public DateTimeOffset? ExpiresAt { get; }

    /// <summary>Creates a hosted session: the customer is sent to <paramref name="url"/>.</summary>
    /// <param name="id">The provider's checkout id.</param>
    /// <param name="url">The provider's checkout page.</param>
    /// <param name="expiresAt">When the provider expires the checkout.</param>
    /// <exception cref="ArgumentException"><paramref name="id"/> is empty, or <paramref name="url"/> is null.</exception>
    public static CheckoutSession Hosted(string id, Uri url, DateTimeOffset? expiresAt = null) =>
        new(id, CheckoutStyles.Hosted,
            url ?? throw new ArgumentException("A hosted checkout needs its URL.", nameof(url)), null, expiresAt);

    /// <summary>Creates an embedded session, opened by the app's own page with a URL, a client secret, or both.</summary>
    /// <param name="id">The provider's checkout id.</param>
    /// <param name="url">What the app's page opens, when the provider uses a URL.</param>
    /// <param name="clientSecret">What the embedded checkout needs, when the provider uses one.</param>
    /// <param name="expiresAt">When the provider expires the checkout.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="id"/> is empty, or neither a URL nor a non-empty client secret is given.
    /// </exception>
    public static CheckoutSession Embedded(string id, Uri? url = null, string? clientSecret = null,
        DateTimeOffset? expiresAt = null)
    {
        var secret = string.IsNullOrWhiteSpace(clientSecret) ? null : clientSecret;
        if (url is null && secret is null)
        {
            throw new ArgumentException("An embedded checkout needs a URL or a client secret.", nameof(clientSecret));
        }

        return new CheckoutSession(id, CheckoutStyles.Embedded, url, secret, expiresAt);
    }
}
