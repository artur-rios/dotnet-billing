namespace ArturRios.Billing;

/// <summary>
/// Checks a checkout request before a provider package calls its provider, so every provider refuses the same
/// requests with the same library error codes. A provider package calls it first in
/// <see cref="IBillingProvider.CreateCheckoutAsync"/> and, on an error code, answers Rejected with no provider call.
/// </summary>
public static class CheckoutRequestValidator
{
    /// <summary>The longest reference accepted, in characters.</summary>
    public const int MaxReferenceLength = 200;

    /// <summary>The longest customer email accepted, in characters.</summary>
    public const int MaxEmailLength = 254;

    /// <summary>
    /// Checks a request, in this order, and answers the first check that fails: the reference is set, then at most
    /// 200 characters; the quantity is at least 1; a subscription has a cycle and a purchase none; the plan code and
    /// cycle, or the product code, is in the plan map; the coupon code, when set, is in the coupon map; the style is
    /// supported; the customer's email, when set, is well formed.
    /// </summary>
    /// <param name="request">The request to check.</param>
    /// <param name="planMap">The provider package's plan map.</param>
    /// <param name="couponMap">The provider package's coupon map.</param>
    /// <param name="supportedStyles">The checkout styles the provider supports.</param>
    /// <returns>A <see cref="BillingErrorCodes"/> code, or null when the request passes every check.</returns>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    public static string? Validate(CheckoutRequest request, PlanMap planMap, CouponMap couponMap,
        IReadOnlyCollection<CheckoutStyles> supportedStyles)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(planMap);
        ArgumentNullException.ThrowIfNull(couponMap);
        ArgumentNullException.ThrowIfNull(supportedStyles);

        var isSubscription = request.Kind == CheckoutKinds.Subscription;
        if (string.IsNullOrWhiteSpace(request.Reference))
        {
            return BillingErrorCodes.ReferenceMissing;
        }

        if (request.Reference.Length > MaxReferenceLength)
        {
            return BillingErrorCodes.ReferenceTooLong;
        }

        if (request.Quantity < 1)
        {
            return BillingErrorCodes.QuantityInvalid;
        }

        if (isSubscription != request.Cycle.HasValue)
        {
            return BillingErrorCodes.CycleInvalid;
        }

        if (planMap.IdFor(request.Code, request.Cycle) is null)
        {
            return isSubscription ? BillingErrorCodes.UnknownPlan : BillingErrorCodes.UnknownProduct;
        }

        if (request.CouponCode is not null && couponMap.IdFor(request.CouponCode) is null)
        {
            return BillingErrorCodes.UnknownCoupon;
        }

        if (!supportedStyles.Contains(request.Style))
        {
            return BillingErrorCodes.StyleNotSupported;
        }

        return request.CustomerEmail is not null && !IsWellFormedEmail(request.CustomerEmail)
            ? BillingErrorCodes.EmailInvalid
            : null;
    }

    /// <summary>
    /// Checks a request as <see cref="Validate"/> does, and offers a failure as a Rejected result of any type, for a
    /// provider package to return unchanged before calling its provider.
    /// </summary>
    /// <typeparam name="T">The type of the provider call's result.</typeparam>
    /// <param name="request">The request to check.</param>
    /// <param name="planMap">The provider package's plan map.</param>
    /// <param name="couponMap">The provider package's coupon map.</param>
    /// <param name="supportedStyles">The checkout styles the provider supports.</param>
    /// <returns>A Rejected result carrying the error code, or null when the request passes every check.</returns>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    public static BillingResult<T>? AsResult<T>(CheckoutRequest request, PlanMap planMap, CouponMap couponMap,
        IReadOnlyCollection<CheckoutStyles> supportedStyles) =>
        Validate(request, planMap, couponMap, supportedStyles) is { } errorCode
            ? BillingResult<T>.Rejected(errorCode)
            : null;

    private static bool IsWellFormedEmail(string email)
    {
        if (email.Length is 0 or > MaxEmailLength || email.Any(char.IsWhiteSpace))
        {
            return false;
        }

        var at = email.IndexOf('@');
        return at > 0 && at == email.LastIndexOf('@') && at < email.Length - 1;
    }
}
