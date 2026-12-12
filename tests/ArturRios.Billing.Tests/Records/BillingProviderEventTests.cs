namespace ArturRios.Billing.Tests.Records;

[Trait("Category", "Unit")]
public class BillingProviderEventTests
{
    private static readonly DateTimeOffset OccurredAt = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    private static readonly ProviderSubscription Subscription = new()
    {
        Id = "sub_1",
        State = SubscriptionStates.Active,
        RawStatus = "active",
        Quantity = 1
    };

    private static readonly ProviderPurchase Purchase = new()
    {
        Id = "pi_1",
        Quantity = 1,
        Amount = 100,
        CurrencyCode = "USD"
    };

    [Fact]
    public void GivenASubscription_WhenTheEventIsCreated_ThenItCarriesItAndNoPurchase()
    {
        // Act
        var billingEvent = new BillingProviderEvent("evt_1", "customer.subscription.updated", OccurredAt, Subscription);

        // Assert
        Assert.Equal("evt_1", billingEvent.EventId);
        Assert.Equal("customer.subscription.updated", billingEvent.EventType);
        Assert.Equal(OccurredAt, billingEvent.OccurredAt);
        Assert.Same(Subscription, billingEvent.Subscription);
        Assert.Null(billingEvent.Purchase);
    }

    [Fact]
    public void GivenAPurchase_WhenTheEventIsCreated_ThenItCarriesItAndNoSubscription()
    {
        // Act
        var billingEvent = new BillingProviderEvent("evt_2", "checkout.session.completed", OccurredAt, purchase: Purchase);

        // Assert
        Assert.Same(Purchase, billingEvent.Purchase);
        Assert.Null(billingEvent.Subscription);
    }

    [Fact]
    public void GivenBothASubscriptionAndAPurchase_WhenTheEventIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            new BillingProviderEvent("evt_3", "invoice.paid", OccurredAt, Subscription, Purchase));
    }

    [Theory]
    [InlineData("", "invoice.paid")]
    [InlineData("evt_4", " ")]
    public void GivenAnEmptyEventIdOrType_WhenTheEventIsCreated_ThenItThrows(string eventId, string eventType)
    {
        Assert.Throws<ArgumentException>(() => new BillingProviderEvent(eventId, eventType, OccurredAt));
    }
}
