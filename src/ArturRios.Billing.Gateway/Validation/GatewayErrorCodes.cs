namespace ArturRios.Billing.Gateway;

/// <summary>
/// The library error codes the gateway contract uses, each starting with <c>billing.</c>: the system's own, never a
/// company's. A gateway answers each Declined; the codes the provider contract shares equal
/// <see cref="BillingErrorCodes"/>' constants of the same name.
/// </summary>
public static class GatewayErrorCodes
{
    /// <summary>A credential field is missing, empty or malformed; the message names the field, never its value.</summary>
    public const string CredentialsInvalid = "billing.credentials_invalid";

    /// <summary>The request has no reference.</summary>
    public const string ReferenceMissing = BillingErrorCodes.ReferenceMissing;

    /// <summary>The reference is longer than 200 characters.</summary>
    public const string ReferenceTooLong = BillingErrorCodes.ReferenceTooLong;

    /// <summary>An entry, method, customer or payment token the request requires is empty.</summary>
    public const string TokenMissing = "billing.token_missing";

    /// <summary>The request has no idempotency key.</summary>
    public const string IdempotencyKeyMissing = BillingErrorCodes.IdempotencyKeyMissing;

    /// <summary>The idempotency key is longer than 255 characters.</summary>
    public const string IdempotencyKeyTooLong = BillingErrorCodes.IdempotencyKeyTooLong;

    /// <summary>
    /// The amount is not what the request allows: zero for a charge, a payment, a refund or a card that pays, or above
    /// zero for a card only being saved.
    /// </summary>
    public const string AmountInvalid = "billing.amount_invalid";

    /// <summary>The currency is not one the gateway's account can charge.</summary>
    public const string CurrencyNotSupported = "billing.currency_not_supported";

    /// <summary>A Pix request is in a currency other than BRL.</summary>
    public const string PixCurrencyInvalid = "billing.pix_currency_invalid";

    /// <summary>
    /// A card issued in Brazil is confirmed or charged in a currency other than BRL. The library cannot know a card's
    /// country, so the gateway package answers it, from the issuing country the company reports, before it asks the
    /// company to charge the card.
    /// </summary>
    public const string CardCurrencyMismatch = "billing.card_currency_mismatch";
}
