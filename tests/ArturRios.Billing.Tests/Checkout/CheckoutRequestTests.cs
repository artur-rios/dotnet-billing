namespace ArturRios.Billing.Tests.Checkout;

[Trait("Category", "Unit")]
public class CheckoutRequestTests
{
    [Fact]
    public void GivenAPlanCodeAndCycle_WhenASubscriptionRequestIsCreated_ThenItIsASubscriptionWithThatCycle()
    {
        // Act
        var request = CheckoutRequest.ForSubscription("pro", BillingCycles.Yearly, "account-42", CheckoutStyles.Hosted);

        // Assert
        Assert.Equal(CheckoutKinds.Subscription, request.Kind);
        Assert.Equal("pro", request.Code);
        Assert.Equal(BillingCycles.Yearly, request.Cycle);
        Assert.Equal("account-42", request.Reference);
        Assert.Equal(CheckoutStyles.Hosted, request.Style);
    }

    [Fact]
    public void GivenAProductCode_WhenAPurchaseRequestIsCreated_ThenItIsAPurchaseWithNoCycle()
    {
        // Act
        var request = CheckoutRequest.ForPurchase("ebook", "order-7", CheckoutStyles.Embedded);

        // Assert
        Assert.Equal(CheckoutKinds.Purchase, request.Kind);
        Assert.Equal("ebook", request.Code);
        Assert.Null(request.Cycle);
        Assert.Equal("order-7", request.Reference);
        Assert.Equal(CheckoutStyles.Embedded, request.Style);
    }

    [Fact]
    public void GivenNoOptionalArgument_WhenEitherRequestIsCreated_ThenQuantityIsOneAndTheOptionalFieldsAreUnset()
    {
        // Act
        var subscription = CheckoutRequest.ForSubscription("pro", BillingCycles.Monthly, "r", CheckoutStyles.Hosted);
        var purchase = CheckoutRequest.ForPurchase("ebook", "r", CheckoutStyles.Hosted);

        // Assert
        foreach (var request in new[] { subscription, purchase })
        {
            Assert.Equal(1, request.Quantity);
            Assert.False(request.AllowCustomerCoupons);
            Assert.Null(request.CustomerId);
            Assert.Null(request.CustomerEmail);
            Assert.Null(request.CouponCode);
        }
    }

    [Fact]
    public void GivenEveryOptionalArgument_WhenASubscriptionRequestIsCreated_ThenItCarriesThemAsGiven()
    {
        // Act
        var request = CheckoutRequest.ForSubscription("pro", BillingCycles.Monthly, "account-42", CheckoutStyles.Hosted,
            quantity: 5, customerId: "cus_1", customerEmail: "ana@example.com", couponCode: "launch",
            allowCustomerCoupons: true);

        // Assert
        Assert.Equal(5, request.Quantity);
        Assert.Equal("cus_1", request.CustomerId);
        Assert.Equal("ana@example.com", request.CustomerEmail);
        Assert.Equal("launch", request.CouponCode);
        Assert.True(request.AllowCustomerCoupons);
    }

    [Fact]
    public void GivenEveryOptionalArgument_WhenAPurchaseRequestIsCreated_ThenItCarriesThemAsGiven()
    {
        // Act
        var request = CheckoutRequest.ForPurchase("ebook", "order-7", CheckoutStyles.Embedded, quantity: 2,
            customerId: "cus_1", customerEmail: "ana@example.com", couponCode: "launch", allowCustomerCoupons: true);

        // Assert
        Assert.Equal(2, request.Quantity);
        Assert.Equal("cus_1", request.CustomerId);
        Assert.Equal("ana@example.com", request.CustomerEmail);
        Assert.Equal("launch", request.CouponCode);
        Assert.True(request.AllowCustomerCoupons);
    }

    [Fact]
    public void GivenTheCheckoutKinds_WhenTheirValuesAreListed_ThenTheyAreExactlySubscriptionAndPurchase()
    {
        Assert.Equal(["Subscription", "Purchase"], Enum.GetNames<CheckoutKinds>());
    }

    [Fact]
    public void GivenTheCheckoutStyles_WhenTheirValuesAreListed_ThenTheyAreExactlyHostedAndEmbedded()
    {
        Assert.Equal(["Hosted", "Embedded"], Enum.GetNames<CheckoutStyles>());
    }
}
