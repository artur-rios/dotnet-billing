namespace ArturRios.Billing.Gateway;

/// <summary>
/// Checks a gateway request against the gateway's currencies before the gateway package calls its company. It answers
/// the first check that fails, in this order: the reference, a token the request requires, the idempotency key, the
/// amount, Pix's BRL, the currency.
/// </summary>
public static class GatewayRequestValidator
{
    /// <summary>The most characters a request's reference may have.</summary>
    public const int MaxReferenceLength = CheckoutRequestValidator.MaxReferenceLength;

    private const string PixCurrency = "BRL";

    /// <summary>Checks a card entry request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>The first failing check's <see cref="GatewayErrorCodes"/> code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static string? Validate(CardEntryRequest request, IReadOnlySet<string> currencies)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(currencies);

        return Reference(request.Reference)
               ?? CardAmount(request.Amount, request.Mode)
               ?? Currency(request.Amount, currencies);
    }

    /// <summary>Checks a card confirmation request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>The first failing check's <see cref="GatewayErrorCodes"/> code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static string? Validate(CardConfirmationRequest request, IReadOnlySet<string> currencies)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(currencies);

        return Reference(request.Reference)
               ?? Token(request.EntryToken)
               ?? IdempotencyKeys.Validate(request.IdempotencyKey)
               ?? CardAmount(request.Amount, request.Mode)
               ?? Currency(request.Amount, currencies);
    }

    /// <summary>Checks a charge of a saved method.</summary>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>The first failing check's <see cref="GatewayErrorCodes"/> code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static string? Validate(SavedMethodCharge request, IReadOnlySet<string> currencies)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(currencies);

        return Reference(request.Reference)
               ?? Token(request.MethodToken)
               ?? Token(request.CustomerToken)
               ?? IdempotencyKeys.Validate(request.IdempotencyKey)
               ?? PositiveAmount(request.Amount)
               ?? Currency(request.Amount, currencies);
    }

    /// <summary>Checks a Pix payment request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>The first failing check's <see cref="GatewayErrorCodes"/> code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static string? Validate(PixChargeRequest request, IReadOnlySet<string> currencies)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(currencies);

        return Reference(request.Reference)
               ?? IdempotencyKeys.Validate(request.IdempotencyKey)
               ?? PositiveAmount(request.Amount)
               ?? (request.Amount.CurrencyCode == PixCurrency ? null : GatewayErrorCodes.PixCurrencyInvalid)
               ?? Currency(request.Amount, currencies);
    }

    /// <summary>Checks a refund request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>The first failing check's <see cref="GatewayErrorCodes"/> code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static string? Validate(RefundRequest request, IReadOnlySet<string> currencies)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(currencies);

        return Token(request.PaymentId)
               ?? IdempotencyKeys.Validate(request.IdempotencyKey)
               ?? PositiveAmount(request.Amount)
               ?? Currency(request.Amount, currencies);
    }

    /// <summary>Checks a card entry request, offering a failure as a result the gateway package returns unchanged.</summary>
    /// <typeparam name="T">The value type of the call's result.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>Declined with the first failing check's code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static GatewayResult<T>? AsResult<T>(CardEntryRequest request, IReadOnlySet<string> currencies) =>
        Declined<T>(Validate(request, currencies));

    /// <summary>
    /// Checks a card confirmation request, offering a failure as a result the gateway package returns unchanged.
    /// </summary>
    /// <typeparam name="T">The value type of the call's result.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>Declined with the first failing check's code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static GatewayResult<T>? AsResult<T>(CardConfirmationRequest request, IReadOnlySet<string> currencies) =>
        Declined<T>(Validate(request, currencies));

    /// <summary>
    /// Checks a charge of a saved method, offering a failure as a result the gateway package returns unchanged.
    /// </summary>
    /// <typeparam name="T">The value type of the call's result.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>Declined with the first failing check's code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static GatewayResult<T>? AsResult<T>(SavedMethodCharge request, IReadOnlySet<string> currencies) =>
        Declined<T>(Validate(request, currencies));

    /// <summary>Checks a Pix payment request, offering a failure as a result the gateway package returns unchanged.</summary>
    /// <typeparam name="T">The value type of the call's result.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>Declined with the first failing check's code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static GatewayResult<T>? AsResult<T>(PixChargeRequest request, IReadOnlySet<string> currencies) =>
        Declined<T>(Validate(request, currencies));

    /// <summary>Checks a refund request, offering a failure as a result the gateway package returns unchanged.</summary>
    /// <typeparam name="T">The value type of the call's result.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="currencies">The gateway's <see cref="IPaymentGateway.Currencies"/>.</param>
    /// <returns>Declined with the first failing check's code, or null when the request is valid.</returns>
    /// <exception cref="ArgumentNullException">The request or the currencies are null.</exception>
    public static GatewayResult<T>? AsResult<T>(RefundRequest request, IReadOnlySet<string> currencies) =>
        Declined<T>(Validate(request, currencies));

    private static GatewayResult<T>? Declined<T>(string? code) =>
        code is null ? null : GatewayResult<T>.Declined(code);

    private static string? Reference(string? reference) =>
        string.IsNullOrWhiteSpace(reference) ? GatewayErrorCodes.ReferenceMissing
        : reference.Length > MaxReferenceLength ? GatewayErrorCodes.ReferenceTooLong
        : null;

    private static string? Token(string? token) =>
        string.IsNullOrWhiteSpace(token) ? GatewayErrorCodes.TokenMissing : null;

    private static string? CardAmount(Money? amount, CardEntryModes mode) =>
        amount is null || (mode == CardEntryModes.Save ? amount.Amount != 0 : amount.Amount <= 0)
            ? GatewayErrorCodes.AmountInvalid
            : null;

    private static string? PositiveAmount(Money? amount) =>
        amount is null || amount.Amount <= 0 ? GatewayErrorCodes.AmountInvalid : null;

    private static string? Currency(Money amount, IReadOnlySet<string> currencies) =>
        currencies.Contains(amount.CurrencyCode) ? null : GatewayErrorCodes.CurrencyNotSupported;
}
