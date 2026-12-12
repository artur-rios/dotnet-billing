namespace ArturRios.Billing;

/// <summary>An amount in one currency, in the currency's minor units.</summary>
public sealed record PriceAmount
{
    /// <summary>Creates a price amount.</summary>
    /// <param name="amount">The amount in minor units (cents), zero or more.</param>
    /// <param name="currencyCode">The ISO 4217 code, three ASCII letters in any case; stored upper-case.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="amount"/> is negative, or <paramref name="currencyCode"/> is not three ASCII letters.
    /// </exception>
    public PriceAmount(long amount, string currencyCode)
    {
        Amount = Guard.NotNegative(amount, nameof(amount));
        CurrencyCode = Guard.CurrencyCode(currencyCode, nameof(currencyCode));
    }

    /// <summary>The amount in minor units (cents), zero or more.</summary>
    public long Amount { get; }

    /// <summary>The ISO 4217 currency code, upper-case.</summary>
    public string CurrencyCode { get; }
}
