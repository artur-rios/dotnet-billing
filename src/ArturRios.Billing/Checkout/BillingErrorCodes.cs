namespace ArturRios.Billing;

/// <summary>
/// Every error code the library itself answers, in a Rejected <see cref="BillingResult{T}"/>. Each starts with
/// <c>billing.</c>, a prefix no provider's error code uses, so an app tells the library's refusals from the provider's.
/// </summary>
public static class BillingErrorCodes
{
    /// <summary>The request's reference is null, empty or white space.</summary>
    public const string ReferenceMissing = "billing.reference_missing";

    /// <summary>The request's reference is longer than 200 characters.</summary>
    public const string ReferenceTooLong = "billing.reference_too_long";

    /// <summary>The request's quantity is below 1.</summary>
    public const string QuantityInvalid = "billing.quantity_invalid";

    /// <summary>A subscription request has no cycle, or a purchase request has one.</summary>
    public const string CycleInvalid = "billing.cycle_invalid";

    /// <summary>The plan code and cycle are not in the provider package's plan map.</summary>
    public const string UnknownPlan = "billing.unknown_plan";

    /// <summary>The product code is not in the provider package's plan map.</summary>
    public const string UnknownProduct = "billing.unknown_product";

    /// <summary>The coupon code is empty or not in the provider package's coupon map.</summary>
    public const string UnknownCoupon = "billing.unknown_coupon";

    /// <summary>The checkout style is not one the provider supports.</summary>
    public const string StyleNotSupported = "billing.style_not_supported";

    /// <summary>The checkout style is supported by the provider but not configured in the provider package.</summary>
    public const string StyleNotConfigured = "billing.style_not_configured";

    /// <summary>The customer's email is set but malformed or longer than 254 characters.</summary>
    public const string EmailInvalid = "billing.email_invalid";

    /// <summary>The idempotency key is null, empty or white space.</summary>
    public const string IdempotencyKeyMissing = "billing.idempotency_key_missing";

    /// <summary>The idempotency key is longer than 255 characters.</summary>
    public const string IdempotencyKeyTooLong = "billing.idempotency_key_too_long";

    /// <summary>The provider cannot sell the requested quantity for this plan or product.</summary>
    public const string QuantityNotSupported = "billing.quantity_not_supported";
}
