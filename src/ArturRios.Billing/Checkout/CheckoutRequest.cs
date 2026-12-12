namespace ArturRios.Billing;

/// <summary>
/// A request to open a checkout, for a subscription or a one-off purchase. Create one with
/// <see cref="ForSubscription"/> or <see cref="ForPurchase"/>; a provider package checks it with the library before
/// calling its provider.
/// </summary>
public sealed record CheckoutRequest
{
    private CheckoutRequest()
    {
    }

    /// <summary>Subscription or Purchase.</summary>
    public CheckoutKinds Kind { get; init; }

    /// <summary>The app's plan code for a subscription, or its product code for a purchase.</summary>
    public string Code { get; init; } = "";

    /// <summary>The plan's cycle: required for a subscription, absent for a purchase.</summary>
    public BillingCycles? Cycle { get; init; }

    /// <summary>The number of seats or units; 1 unless the caller sets it.</summary>
    public int Quantity { get; init; } = 1;

    /// <summary>The app's reference, 1 to 200 characters, signed into the checkout and reported back in its events.</summary>
    public string Reference { get; init; } = "";

    /// <summary>The provider's id of a returning customer, when the app has one.</summary>
    public string? CustomerId { get; init; }

    /// <summary>
    /// The customer's email, when the app has it. A provider package uses it to find or create its customer and to
    /// fill the email on its checkout page; when <see cref="CustomerId"/> is also set, the customer id wins.
    /// </summary>
    public string? CustomerEmail { get; init; }

    /// <summary>The app's coupon code to apply, when there is one; it must be in the provider package's coupon map.</summary>
    public string? CouponCode { get; init; }

    /// <summary>
    /// Asks the provider to let the customer enter a coupon code on its checkout page; false unless the caller sets it.
    /// </summary>
    public bool AllowCustomerCoupons { get; init; }

    /// <summary>Hosted or Embedded; there is no default, since not every provider supports both.</summary>
    public CheckoutStyles Style { get; init; }

    /// <summary>Creates a request for a subscription to a plan.</summary>
    /// <param name="planCode">The app's plan code.</param>
    /// <param name="cycle">The plan's cycle.</param>
    /// <param name="reference">The app's reference, 1 to 200 characters.</param>
    /// <param name="style">Hosted or Embedded.</param>
    /// <param name="quantity">The number of seats; 1 by default.</param>
    /// <param name="customerId">The provider's id of a returning customer.</param>
    /// <param name="customerEmail">The customer's email.</param>
    /// <param name="couponCode">The app's coupon code to apply.</param>
    /// <param name="allowCustomerCoupons">Whether the customer may enter a coupon code on the provider's page.</param>
    /// <returns>The request.</returns>
    public static CheckoutRequest ForSubscription(string planCode, BillingCycles cycle, string reference,
        CheckoutStyles style, int quantity = 1, string? customerId = null, string? customerEmail = null,
        string? couponCode = null, bool allowCustomerCoupons = false) =>
        new()
        {
            Kind = CheckoutKinds.Subscription,
            Code = planCode,
            Cycle = cycle,
            Reference = reference,
            Style = style,
            Quantity = quantity,
            CustomerId = customerId,
            CustomerEmail = customerEmail,
            CouponCode = couponCode,
            AllowCustomerCoupons = allowCustomerCoupons
        };

    /// <summary>Creates a request for a one-off purchase of a product; it carries no cycle.</summary>
    /// <param name="productCode">The app's product code.</param>
    /// <param name="reference">The app's reference, 1 to 200 characters.</param>
    /// <param name="style">Hosted or Embedded.</param>
    /// <param name="quantity">The number of units; 1 by default.</param>
    /// <param name="customerId">The provider's id of a returning customer.</param>
    /// <param name="customerEmail">The customer's email.</param>
    /// <param name="couponCode">The app's coupon code to apply.</param>
    /// <param name="allowCustomerCoupons">Whether the customer may enter a coupon code on the provider's page.</param>
    /// <returns>The request.</returns>
    public static CheckoutRequest ForPurchase(string productCode, string reference, CheckoutStyles style,
        int quantity = 1, string? customerId = null, string? customerEmail = null, string? couponCode = null,
        bool allowCustomerCoupons = false) =>
        new()
        {
            Kind = CheckoutKinds.Purchase,
            Code = productCode,
            Cycle = null,
            Reference = reference,
            Style = style,
            Quantity = quantity,
            CustomerId = customerId,
            CustomerEmail = customerEmail,
            CouponCode = couponCode,
            AllowCustomerCoupons = allowCustomerCoupons
        };
}
