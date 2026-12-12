namespace ArturRios.Billing;

/// <summary>
/// Checks the idempotency key every creating or changing call carries. A provider package checks the key with
/// <see cref="Validate"/> first, and answers its code Rejected with no provider call.
/// </summary>
public static class IdempotencyKeys
{
    /// <summary>The longest key accepted, in characters.</summary>
    public const int MaxLength = 255;

    /// <summary>Checks an idempotency key.</summary>
    /// <param name="key">The app's key.</param>
    /// <returns>
    /// <see cref="BillingErrorCodes.IdempotencyKeyMissing"/> for a null, empty or white-space key,
    /// <see cref="BillingErrorCodes.IdempotencyKeyTooLong"/> for one longer than 255 characters, and null otherwise.
    /// </returns>
    public static string? Validate(string? key) =>
        string.IsNullOrWhiteSpace(key) ? BillingErrorCodes.IdempotencyKeyMissing
        : key.Length > MaxLength ? BillingErrorCodes.IdempotencyKeyTooLong
        : null;
}
