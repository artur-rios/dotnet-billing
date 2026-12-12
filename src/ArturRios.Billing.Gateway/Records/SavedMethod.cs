namespace ArturRios.Billing.Gateway;

/// <summary>
/// A card saved at the company, as the engine may hold it: the company's tokens, the brand, the last four digits, the
/// expiry and the issuing country, and never any other card data.
/// </summary>
public sealed record SavedMethod
{
    /// <summary>The company's token for the card.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string Token
    {
        get;
        init => field = Guard.NotBlank(value, nameof(Token));
    }

    /// <summary>The company's customer the card is saved to.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string CustomerToken
    {
        get;
        init => field = Guard.NotBlank(value, nameof(CustomerToken));
    }

    /// <summary>The card brand, as the company names it.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string Brand
    {
        get;
        init => field = Guard.NotBlank(value, nameof(Brand));
    }

    /// <summary>The card's last four digits.</summary>
    /// <exception cref="ArgumentException">Set to anything but four ASCII digits.</exception>
    public required string Last4
    {
        get;
        init => field = Guard.Digits(value, 4, nameof(Last4));
    }

    /// <summary>The expiry month, 1 to 12.</summary>
    /// <exception cref="ArgumentException">Set outside 1 to 12.</exception>
    public required int ExpiryMonth
    {
        get;
        init => field = Guard.Between(value, 1, 12, nameof(ExpiryMonth));
    }

    /// <summary>The expiry year, four digits.</summary>
    /// <exception cref="ArgumentException">Set outside 1000 to 9999.</exception>
    public required int ExpiryYear
    {
        get;
        init => field = Guard.Between(value, 1000, 9999, nameof(ExpiryYear));
    }

    /// <summary>
    /// The card issuer's ISO 3166-1 country, upper-case, when the company reports it. A gateway package checks it
    /// against a charge's currency (<see cref="GatewayErrorCodes.CardCurrencyMismatch"/>).
    /// </summary>
    /// <exception cref="ArgumentException">Set to anything but null or two ASCII letters.</exception>
    public string? IssuerCountry
    {
        get;
        init => field = Guard.CountryCode(value, nameof(IssuerCountry));
    }
}
