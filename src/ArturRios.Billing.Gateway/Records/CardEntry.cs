using System.Collections.Frozen;

namespace ArturRios.Billing.Gateway;

/// <summary>
/// What the browser needs to show the company's own card fields. Its <see cref="ClientKey"/> and
/// <see cref="ClientData"/> are safe to send to the browser and never hold a secret key.
/// </summary>
public sealed record CardEntry
{
    /// <summary>The gateway's company name.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string Company
    {
        get;
        init => field = Guard.NotBlank(value, nameof(Company));
    }

    /// <summary>The company's publishable or public key; never a secret key.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string ClientKey
    {
        get;
        init => field = Guard.NotBlank(value, nameof(ClientKey));
    }

    /// <summary>
    /// Anything else the company's browser library needs, such as the amount, the currency and the mode; may be
    /// empty, and never holds a secret. The entry keeps a copy of what it is given.
    /// </summary>
    /// <exception cref="ArgumentNullException">Set to null.</exception>
    public IReadOnlyDictionary<string, string> ClientData
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(ClientData))).ToFrozenDictionary();
    } = FrozenDictionary<string, string>.Empty;
}
