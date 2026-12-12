namespace ArturRios.Billing.Gateway;

/// <summary>An amount of money in whole minor units (cents, centavos), with its currency.</summary>
public sealed record Money
{
    /// <summary>Creates an amount of money.</summary>
    /// <param name="amount">The amount in minor units; zero or more.</param>
    /// <param name="currencyCode">The ISO 4217 code: three ASCII letters, stored upper-case.</param>
    /// <exception cref="ArgumentException">The amount is negative, or the code is not three ASCII letters.</exception>
    public Money(long amount, string currencyCode)
    {
        Amount = amount;
        CurrencyCode = currencyCode;
    }

    /// <summary>The amount in whole minor units; zero or more.</summary>
    /// <exception cref="ArgumentException">Set to a negative amount.</exception>
    public long Amount
    {
        get;
        init => field = Guard.NotNegative(value, nameof(Amount));
    }

    /// <summary>The upper-case ISO 4217 currency code.</summary>
    /// <exception cref="ArgumentException">Set to anything but three ASCII letters.</exception>
    public string CurrencyCode
    {
        get;
        init => field = Guard.CurrencyCode(value, nameof(CurrencyCode));
    }
}
