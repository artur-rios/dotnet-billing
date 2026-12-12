namespace ArturRios.Billing;

/// <summary>
/// The result of a provider call: its outcome, the value when it is <see cref="BillingOutcomes.Ok"/>, and the error
/// code when it is <see cref="BillingOutcomes.Rejected"/>. It means the same whatever the provider.
/// </summary>
/// <typeparam name="T">The type of the value an Ok result carries.</typeparam>
public sealed record BillingResult<T>
{
    private BillingResult(BillingOutcomes outcome, T? value, string? errorCode)
    {
        Outcome = outcome;
        Value = value;
        ErrorCode = errorCode;
    }

    /// <summary>How the call ended.</summary>
    public BillingOutcomes Outcome { get; }

    /// <summary>The call's value when the outcome is Ok; the type's default otherwise.</summary>
    public T? Value { get; }

    /// <summary>
    /// The error code when the outcome is Rejected: the provider's own, a library code starting with
    /// <c>billing.</c>, or null when the provider gave none. Always null for Ok and Unavailable.
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>An Ok result carrying <paramref name="value"/> and no error code.</summary>
    /// <param name="value">The call's value.</param>
    public static BillingResult<T> Ok(T value) => new(BillingOutcomes.Ok, value, null);

    /// <summary>A Rejected result carrying <paramref name="errorCode"/> and no value.</summary>
    /// <param name="errorCode">The provider's error code, a library code, or null when the provider gave none.</param>
    public static BillingResult<T> Rejected(string? errorCode) => new(BillingOutcomes.Rejected, default, errorCode);

    /// <summary>An Unavailable result, carrying neither a value nor an error code.</summary>
    public static BillingResult<T> Unavailable() => new(BillingOutcomes.Unavailable, default, null);
}
