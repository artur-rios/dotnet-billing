namespace ArturRios.Billing;

/// <summary>A one-off purchase as the provider reported it, in neutral terms.</summary>
public sealed record ProviderPurchase
{
    /// <summary>The provider's id of the purchase (a transaction, order or session), kept exactly as it gave it.</summary>
    /// <exception cref="ArgumentException">The id is null, empty or white space.</exception>
    public required string Id { get; init => field = Guard.NotBlank(value, nameof(Id)); }

    /// <summary>The provider's customer id, when it reported one.</summary>
    public string? CustomerId { get; init; }

    /// <summary>The app's product code; null when the provider's id is not in the plan map.</summary>
    public string? ProductCode { get; init; }

    /// <summary>The number of units bought, at least 1.</summary>
    /// <exception cref="ArgumentException">The quantity is below 1.</exception>
    public required int Quantity { get; init => field = Guard.AtLeastOne(value, nameof(Quantity)); }

    /// <summary>The amount paid, in the currency's minor units (cents), zero or more.</summary>
    /// <exception cref="ArgumentException">The amount is negative.</exception>
    public required long Amount { get; init => field = Guard.NotNegative(value, nameof(Amount)); }

    /// <summary>The ISO 4217 currency code; given in any case, stored upper-case.</summary>
    /// <exception cref="ArgumentException">The code is not three ASCII letters.</exception>
    public required string CurrencyCode { get; init => field = Guard.CurrencyCode(value, nameof(CurrencyCode)); }

    /// <summary>
    /// The app's reference, set only when the reference's proof verified, and null otherwise: a missing, malformed
    /// or wrong proof reports no reference.
    /// </summary>
    public string? Reference { get; init; }
}
