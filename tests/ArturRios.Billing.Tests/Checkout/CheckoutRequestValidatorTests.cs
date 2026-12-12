namespace ArturRios.Billing.Tests.Checkout;

[Trait("Category", "Unit")]
public class CheckoutRequestValidatorTests
{
    private static readonly PlanMap Plans = PlanMap.Parse("pro:pri_m:pri_y,ebook:pri_e", "APP_PRICE_IDS");
    private static readonly CouponMap Coupons = CouponMap.Parse("launch:dsc_01", "APP_COUPON_IDS");
    private static readonly CheckoutStyles[] AllStyles = [CheckoutStyles.Hosted, CheckoutStyles.Embedded];

    private static CheckoutRequest Subscription(string reference = "account-42") =>
        CheckoutRequest.ForSubscription("pro", BillingCycles.Monthly, reference, CheckoutStyles.Hosted);

    private static CheckoutRequest Purchase() => CheckoutRequest.ForPurchase("ebook", "order-7", CheckoutStyles.Hosted);

    private static string? Validate(CheckoutRequest request, IReadOnlyCollection<CheckoutStyles>? styles = null) =>
        CheckoutRequestValidator.Validate(request, Plans, Coupons, styles ?? AllStyles);

    [Fact]
    public void GivenAValidSubscriptionRequest_WhenItIsValidated_ThenThereIsNoErrorCode()
    {
        Assert.Null(Validate(Subscription()));
    }

    [Fact]
    public void GivenAValidPurchaseRequestWithEveryOptionalField_WhenItIsValidated_ThenThereIsNoErrorCode()
    {
        // Arrange
        var request = CheckoutRequest.ForPurchase("EBook", "order-7", CheckoutStyles.Embedded, quantity: 2,
            customerId: "cus_1", customerEmail: "ana@example.com", couponCode: "LAUNCH", allowCustomerCoupons: true);

        // Act and Assert
        Assert.Null(Validate(request));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GivenAMissingReference_WhenTheRequestIsValidated_ThenItIsRejectedAsMissing(string? reference)
    {
        Assert.Equal(BillingErrorCodes.ReferenceMissing, Validate(Subscription(reference!)));
    }

    [Fact]
    public void GivenAReferenceLongerThan200Characters_WhenTheRequestIsValidated_ThenItIsRejectedAsTooLong()
    {
        Assert.Equal(BillingErrorCodes.ReferenceTooLong, Validate(Subscription(new string('r', 201))));
    }

    [Fact]
    public void GivenAReferenceOf200Characters_WhenTheRequestIsValidated_ThenThereIsNoErrorCode()
    {
        Assert.Null(Validate(Subscription(new string('r', 200))));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GivenAQuantityBelowOne_WhenTheRequestIsValidated_ThenItIsRejectedAsInvalid(int quantity)
    {
        Assert.Equal(BillingErrorCodes.QuantityInvalid, Validate(Subscription() with { Quantity = quantity }));
    }

    [Fact]
    public void GivenAQuantityOfOne_WhenTheRequestIsValidated_ThenThereIsNoErrorCode()
    {
        Assert.Null(Validate(Subscription() with { Quantity = 1 }));
    }

    [Fact]
    public void GivenASubscriptionWithoutACycle_WhenItIsValidated_ThenItIsRejectedAsCycleInvalid()
    {
        Assert.Equal(BillingErrorCodes.CycleInvalid, Validate(Subscription() with { Cycle = null }));
    }

    [Fact]
    public void GivenAPurchaseWithACycle_WhenItIsValidated_ThenItIsRejectedAsCycleInvalid()
    {
        Assert.Equal(BillingErrorCodes.CycleInvalid, Validate(Purchase() with { Cycle = BillingCycles.Yearly }));
    }

    [Fact]
    public void GivenAPlanCodeNotInThePlanMap_WhenTheRequestIsValidated_ThenItIsRejectedAsUnknownPlan()
    {
        Assert.Equal(BillingErrorCodes.UnknownPlan, Validate(Subscription() with { Code = "team" }));
    }

    [Fact]
    public void GivenAProductCodeUsedAsAPlan_WhenTheRequestIsValidated_ThenItIsRejectedAsUnknownPlan()
    {
        Assert.Equal(BillingErrorCodes.UnknownPlan, Validate(Subscription() with { Code = "ebook" }));
    }

    [Fact]
    public void GivenAProductCodeNotInThePlanMap_WhenTheRequestIsValidated_ThenItIsRejectedAsUnknownProduct()
    {
        Assert.Equal(BillingErrorCodes.UnknownProduct, Validate(Purchase() with { Code = "course" }));
    }

    [Fact]
    public void GivenAPlanCodeUsedAsAProduct_WhenTheRequestIsValidated_ThenItIsRejectedAsUnknownProduct()
    {
        Assert.Equal(BillingErrorCodes.UnknownProduct, Validate(Purchase() with { Code = "pro" }));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("friends")]
    public void GivenACouponCodeEmptyOrNotInTheCouponMap_WhenTheRequestIsValidated_ThenItIsRejectedAsUnknownCoupon(
        string couponCode)
    {
        Assert.Equal(BillingErrorCodes.UnknownCoupon, Validate(Subscription() with { CouponCode = couponCode }));
    }

    [Fact]
    public void GivenAStyleTheProviderDoesNotSupport_WhenTheRequestIsValidated_ThenItIsRejectedAsStyleNotSupported()
    {
        Assert.Equal(BillingErrorCodes.StyleNotSupported,
            Validate(Subscription() with { Style = CheckoutStyles.Embedded }, [CheckoutStyles.Hosted]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("ana example.com")]
    [InlineData("ana@exa mple.com")]
    [InlineData(" ana@example.com")]
    [InlineData("ana.example.com")]
    [InlineData("ana@@example.com")]
    [InlineData("ana@b@example.com")]
    [InlineData("@example.com")]
    [InlineData("ana@")]
    public void GivenAMalformedEmail_WhenTheRequestIsValidated_ThenItIsRejectedAsEmailInvalid(string email)
    {
        Assert.Equal(BillingErrorCodes.EmailInvalid, Validate(Subscription() with { CustomerEmail = email }));
    }

    [Fact]
    public void GivenAnEmailOf254Characters_WhenTheRequestIsValidated_ThenThereIsNoErrorCode()
    {
        // Arrange: 64 + 1 + 189 = 254 characters
        var email = new string('a', 64) + "@" + new string('b', 185) + ".com";

        // Act and Assert
        Assert.Equal(254, email.Length);
        Assert.Null(Validate(Subscription() with { CustomerEmail = email }));
    }

    [Fact]
    public void GivenAnEmailOf255Characters_WhenTheRequestIsValidated_ThenItIsRejectedAsEmailInvalid()
    {
        // Arrange
        var email = new string('a', 64) + "@" + new string('b', 186) + ".com";

        // Act and Assert
        Assert.Equal(255, email.Length);
        Assert.Equal(BillingErrorCodes.EmailInvalid, Validate(Subscription() with { CustomerEmail = email }));
    }

    [Fact]
    public void GivenEveryCheckFailing_WhenTheRequestIsValidated_ThenTheReferenceIsAnsweredFirst()
    {
        // Arrange
        var request = Subscription("") with
        {
            Quantity = 0,
            Cycle = null,
            Code = "team",
            CouponCode = "x",
            Style = CheckoutStyles.Embedded,
            CustomerEmail = "bad"
        };

        // Act and Assert
        Assert.Equal(BillingErrorCodes.ReferenceMissing, Validate(request, [CheckoutStyles.Hosted]));
    }

    [Fact]
    public void GivenEachCheckFixedInTurn_WhenTheRequestIsValidated_ThenTheChecksAreAnsweredInTheirOrder()
    {
        // Arrange
        var hosted = new[] { CheckoutStyles.Hosted };
        var request = Subscription(new string('r', 201)) with
        {
            Quantity = 0,
            Cycle = null,
            Code = "team",
            CouponCode = "x",
            Style = CheckoutStyles.Embedded,
            CustomerEmail = "bad"
        };

        // Act and Assert
        Assert.Equal(BillingErrorCodes.ReferenceTooLong, Validate(request, hosted));
        request = request with { Reference = "account-42" };
        Assert.Equal(BillingErrorCodes.QuantityInvalid, Validate(request, hosted));
        request = request with { Quantity = 1 };
        Assert.Equal(BillingErrorCodes.CycleInvalid, Validate(request, hosted));
        request = request with { Cycle = BillingCycles.Monthly };
        Assert.Equal(BillingErrorCodes.UnknownPlan, Validate(request, hosted));
        request = request with { Code = "pro" };
        Assert.Equal(BillingErrorCodes.UnknownCoupon, Validate(request, hosted));
        request = request with { CouponCode = "launch" };
        Assert.Equal(BillingErrorCodes.StyleNotSupported, Validate(request, hosted));
        request = request with { Style = CheckoutStyles.Hosted };
        Assert.Equal(BillingErrorCodes.EmailInvalid, Validate(request, hosted));
        request = request with { CustomerEmail = "ana@example.com" };
        Assert.Null(Validate(request, hosted));
    }

    [Fact]
    public void GivenAnInvalidRequest_WhenItIsAskedAsAResult_ThenItIsRejectedWithTheCodeForAnyType()
    {
        // Arrange
        var request = Subscription() with { Quantity = 0 };

        // Act
        var session = CheckoutRequestValidator.AsResult<CheckoutSession>(request, Plans, Coupons, AllStyles);
        var flag = CheckoutRequestValidator.AsResult<bool>(request, Plans, Coupons, AllStyles);

        // Assert
        Assert.Equal(BillingResult<CheckoutSession>.Rejected(BillingErrorCodes.QuantityInvalid), session);
        Assert.Equal(BillingResult<bool>.Rejected(BillingErrorCodes.QuantityInvalid), flag);
    }

    [Fact]
    public void GivenAValidRequest_WhenItIsAskedAsAResult_ThenThereIsNoResult()
    {
        Assert.Null(CheckoutRequestValidator.AsResult<CheckoutSession>(Subscription(), Plans, Coupons, AllStyles));
    }

    [Fact]
    public void GivenAMissingArgument_WhenTheRequestIsValidated_ThenItThrows()
    {
        Assert.Throws<ArgumentNullException>(() => CheckoutRequestValidator.Validate(null!, Plans, Coupons, AllStyles));
        Assert.Throws<ArgumentNullException>(() =>
            CheckoutRequestValidator.Validate(Subscription(), null!, Coupons, AllStyles));
        Assert.Throws<ArgumentNullException>(() =>
            CheckoutRequestValidator.Validate(Subscription(), Plans, null!, AllStyles));
        Assert.Throws<ArgumentNullException>(() => CheckoutRequestValidator.Validate(Subscription(), Plans, Coupons, null!));
    }
}
