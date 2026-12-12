namespace ArturRios.Billing.Tests.Records;

[Trait("Category", "Unit")]
public class ProviderSubscriptionTests
{
    private static readonly DateTimeOffset PeriodEnd = new(2027, 1, 31, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void GivenAnUndocumentedStatus_WhenTheSubscriptionIsReportedAsUnknown_ThenItKeepsTheRawStatus()
    {
        // Act
        var subscription = new ProviderSubscription
        {
            Id = "sub_1",
            State = SubscriptionStates.Unknown,
            RawStatus = "on_hold_review",
            Quantity = 1
        };

        // Assert
        Assert.Equal(SubscriptionStates.Unknown, subscription.State);
        Assert.Equal("on_hold_review", subscription.RawStatus);
    }

    [Theory]
    [InlineData(SubscriptionStates.Active)]
    [InlineData(SubscriptionStates.PastDue)]
    [InlineData(SubscriptionStates.Trialing)]
    public void GivenASubscriptionSetToCancelAtPeriodEnd_WhenItIsReported_ThenItSaysSoWhateverItsState(
        SubscriptionStates state)
    {
        // Act
        var subscription = new ProviderSubscription
        {
            Id = "sub_1",
            State = state,
            RawStatus = "active",
            Quantity = 1,
            CancelsAtPeriodEnd = true,
            CancelsAt = PeriodEnd
        };

        // Assert
        Assert.Equal(state, subscription.State);
        Assert.True(subscription.CancelsAtPeriodEnd);
        Assert.Equal(PeriodEnd, subscription.CancelsAt);
    }

    [Fact]
    public void GivenEveryOptionalField_WhenTheSubscriptionIsReported_ThenItCarriesThemAsGiven()
    {
        // Act
        var subscription = new ProviderSubscription
        {
            Id = "sub_1",
            CustomerId = "cus_1",
            State = SubscriptionStates.Trialing,
            RawStatus = "trialing",
            PlanCode = "pro",
            Cycle = BillingCycles.Yearly,
            Quantity = 3,
            TrialEndsAt = PeriodEnd,
            PeriodEndsAt = PeriodEnd,
            Reference = "account-42"
        };

        // Assert
        Assert.Equal("cus_1", subscription.CustomerId);
        Assert.Equal("pro", subscription.PlanCode);
        Assert.Equal(BillingCycles.Yearly, subscription.Cycle);
        Assert.Equal(3, subscription.Quantity);
        Assert.Equal(PeriodEnd, subscription.TrialEndsAt);
        Assert.Equal(PeriodEnd, subscription.PeriodEndsAt);
        Assert.False(subscription.CancelsAtPeriodEnd);
        Assert.Null(subscription.CancelsAt);
        Assert.Equal("account-42", subscription.Reference);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenAnEmptyRawStatus_WhenTheSubscriptionIsCreated_ThenItThrows(string rawStatus)
    {
        Assert.Throws<ArgumentException>(() => new ProviderSubscription
        {
            Id = "sub_1",
            State = SubscriptionStates.Active,
            RawStatus = rawStatus,
            Quantity = 1
        });
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyId_WhenTheSubscriptionIsCreated_ThenItThrows(string id)
    {
        Assert.Throws<ArgumentException>(() => new ProviderSubscription
        {
            Id = id,
            State = SubscriptionStates.Active,
            RawStatus = "active",
            Quantity = 1
        });
    }

    [Fact]
    public void GivenQuantityZero_WhenTheSubscriptionIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new ProviderSubscription
        {
            Id = "sub_1",
            State = SubscriptionStates.Active,
            RawStatus = "active",
            Quantity = 0
        });
    }

    [Fact]
    public void GivenTheSubscriptionStates_WhenTheirValuesAreListed_ThenTheyAreExactlyTheTenNeutralStates()
    {
        Assert.Equal(
            ["Incomplete", "IncompleteExpired", "Trialing", "TrialEnded", "Active", "PastDue", "Unpaid", "Paused",
                "Canceled", "Unknown"],
            Enum.GetNames<SubscriptionStates>());
    }

    [Fact]
    public void GivenTheSubscriptionCancellationStates_WhenTheirValuesAreListed_ThenTheyAreExactlyNotCanceledAndCanceled()
    {
        Assert.Equal(["NotCanceled", "Canceled"], Enum.GetNames<SubscriptionCancellationStates>());
    }

    [Fact]
    public void GivenTheSubscriptionCancellationTimings_WhenTheirValuesAreListed_ThenTheyAreExactlyImmediatelyAndAtPeriodEnd()
    {
        Assert.Equal(["Immediately", "AtPeriodEnd"], Enum.GetNames<SubscriptionCancellationTimings>());
    }
}
