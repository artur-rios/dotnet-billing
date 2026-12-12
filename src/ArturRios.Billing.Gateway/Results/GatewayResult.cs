namespace ArturRios.Billing.Gateway;

/// <summary>
/// The result of a gateway call: its outcome, what it produced, and, by outcome, the refuser's code, the customer's
/// next step, or whether the company may have acted. It means the same whatever the company.
/// </summary>
/// <typeparam name="T">The type of the value the call produces.</typeparam>
public sealed record GatewayResult<T>
{
    private GatewayResult(GatewayOutcomes outcome, T? value, string? code, string? message, string? customerAction,
        bool outcomeUnknown)
    {
        Outcome = outcome;
        Value = value;
        Code = code;
        Message = message;
        CustomerAction = customerAction;
        OutcomeUnknown = outcomeUnknown;
    }

    /// <summary>How the call ended.</summary>
    public GatewayOutcomes Outcome { get; }

    /// <summary>
    /// What the call produced: set when the outcome is Succeeded, optional with NeedsCustomer (such as the payment
    /// waiting for the customer), and the type's default otherwise.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// The refuser's code when the outcome is Declined: the company's, the issuer's, or a library code starting with
    /// <c>billing.</c>. Null for every other outcome.
    /// </summary>
    public string? Code { get; }

    /// <summary>The company's message, for the engine's records; never shown to customers as it is.</summary>
    public string? Message { get; }

    /// <summary>
    /// What the company's browser library needs to run the customer's step, when the outcome is NeedsCustomer. Null
    /// for every other outcome.
    /// </summary>
    public string? CustomerAction { get; }

    /// <summary>
    /// Whether the company may have acted, true only with Unavailable: the engine then settles what happened before it
    /// charges the bill anywhere else.
    /// </summary>
    public bool OutcomeUnknown { get; }

    /// <summary>A Succeeded result carrying <paramref name="value"/>, and no code, message or customer action.</summary>
    /// <param name="value">What the call produced.</param>
    public static GatewayResult<T> Succeeded(T value) =>
        new(GatewayOutcomes.Succeeded, value, null, null, null, false);

    /// <summary>A Declined result carrying the refuser's code and message, and no value.</summary>
    /// <param name="code">The refuser's code; required.</param>
    /// <param name="message">The company's message, when it gave one.</param>
    /// <exception cref="ArgumentException"><paramref name="code"/> is null, empty or white space.</exception>
    public static GatewayResult<T> Declined(string code, string? message = null) =>
        new(GatewayOutcomes.Declined, default, Guard.NotBlank(code, nameof(code)), message, null, false);

    /// <summary>A NeedsCustomer result carrying the customer's step and, optionally, the value waiting on it.</summary>
    /// <param name="customerAction">What the company's browser library needs to run the step; required.</param>
    /// <param name="value">What the call produced so far, such as the payment waiting for the customer.</param>
    /// <exception cref="ArgumentException"><paramref name="customerAction"/> is null, empty or white space.</exception>
    public static GatewayResult<T> NeedsCustomer(string customerAction, T? value = default) =>
        new(GatewayOutcomes.NeedsCustomer, value, null, null, Guard.NotBlank(customerAction, nameof(customerAction)),
            false);

    /// <summary>An Unavailable result, carrying no value, code or customer action.</summary>
    /// <param name="message">What went wrong, for the engine's records.</param>
    /// <param name="outcomeUnknown">
    /// Whether the company may have acted; true unless the gateway knows the request never reached the company or was
    /// refused before it acted (a refused connection, a rate limit, rejected credentials).
    /// </param>
    public static GatewayResult<T> Unavailable(string? message = null, bool outcomeUnknown = true) =>
        new(GatewayOutcomes.Unavailable, default, null, message, null, outcomeUnknown);
}
