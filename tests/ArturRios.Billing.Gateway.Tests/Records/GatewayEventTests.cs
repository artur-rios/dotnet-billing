namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class GatewayEventTests
{
    private static readonly DateTimeOffset OccurredAt = new(2026, 12, 12, 15, 30, 0, TimeSpan.Zero);

    [Fact]
    public void GivenTheEventTypes_WhenTheirValuesAreListed_ThenTheyAreExactlyTheTwelveTypes()
    {
        // Act & Assert
        Assert.Equal(
            [
                "PaymentSucceeded", "PaymentFailed", "PaymentNeedsCustomer", "RefundSucceeded", "RefundFailed",
                "DisputeOpened", "DisputeUpdated", "DisputeClosed", "MethodSaved", "MethodSaveFailed", "MethodUpdated",
                "MethodRemoved"
            ],
            Enum.GetNames<GatewayEventTypes>());
    }

    [Fact]
    public void GivenAPaymentEvent_WhenCreated_ThenItCarriesItsFields()
    {
        // Act
        var gatewayEvent = new GatewayEvent("evt_1", GatewayEventTypes.PaymentSucceeded, "pi_1", OccurredAt,
            "bill-42");

        // Assert
        Assert.Equal("evt_1", gatewayEvent.EventId);
        Assert.Equal(GatewayEventTypes.PaymentSucceeded, gatewayEvent.Type);
        Assert.Equal("pi_1", gatewayEvent.ObjectId);
        Assert.Equal(OccurredAt, gatewayEvent.OccurredAt);
        Assert.Equal("bill-42", gatewayEvent.Reference);
        Assert.Null(gatewayEvent.DisputeId);
    }

    [Fact]
    public void GivenNoReference_WhenAnEventIsCreated_ThenItsReferenceIsNull()
    {
        // Act
        var gatewayEvent = new GatewayEvent("evt_1", GatewayEventTypes.MethodRemoved, "pm_1", OccurredAt);

        // Assert
        Assert.Null(gatewayEvent.Reference);
    }

    [Theory]
    [InlineData(GatewayEventTypes.DisputeOpened)]
    [InlineData(GatewayEventTypes.DisputeUpdated)]
    public void GivenADisputeEventWithItsDisputeId_WhenCreated_ThenItNamesThePaymentAndTheDispute(
        GatewayEventTypes type)
    {
        // Act
        var gatewayEvent = new GatewayEvent("evt_1", type, "pi_1", OccurredAt, "bill-42", "dp_1");

        // Assert
        Assert.Equal("pi_1", gatewayEvent.ObjectId);
        Assert.Equal("dp_1", gatewayEvent.DisputeId);
        Assert.Null(gatewayEvent.DisputeOutcome);
    }

    [Fact]
    public void GivenTheDisputeOutcomes_WhenTheirValuesAreListed_ThenTheyAreWonAndLost()
    {
        // Act & Assert
        Assert.Equal(["Won", "Lost"], Enum.GetNames<GatewayDisputeOutcomes>());
    }

    [Theory]
    [InlineData(GatewayDisputeOutcomes.Won)]
    [InlineData(GatewayDisputeOutcomes.Lost)]
    public void GivenAClosedDisputeWithItsOutcome_WhenCreated_ThenItCarriesTheDisputeAndItsOutcome(
        GatewayDisputeOutcomes outcome)
    {
        // Act
        var gatewayEvent = new GatewayEvent("evt_1", GatewayEventTypes.DisputeClosed, "pi_1", OccurredAt, "bill-42",
            "dp_1", outcome);

        // Assert
        Assert.Equal("pi_1", gatewayEvent.ObjectId);
        Assert.Equal("dp_1", gatewayEvent.DisputeId);
        Assert.Equal(outcome, gatewayEvent.DisputeOutcome);
    }

    [Fact]
    public void GivenAClosedDisputeWithoutAnOutcome_WhenCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new GatewayEvent("evt_1", GatewayEventTypes.DisputeClosed, "pi_1", OccurredAt, null, "dp_1"));
    }

    [Theory]
    [InlineData(GatewayEventTypes.DisputeOpened, "dp_1")]
    [InlineData(GatewayEventTypes.DisputeUpdated, "dp_1")]
    [InlineData(GatewayEventTypes.PaymentSucceeded, null)]
    [InlineData(GatewayEventTypes.RefundFailed, null)]
    public void GivenAnotherEventWithAnOutcome_WhenCreated_ThenItThrows(GatewayEventTypes type, string? disputeId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new GatewayEvent("evt_1", type, "pi_1", OccurredAt, null, disputeId, GatewayDisputeOutcomes.Lost));
    }

    [Fact]
    public void GivenAnUndefinedOutcome_WhenAClosedDisputeIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GatewayEvent("evt_1", GatewayEventTypes.DisputeClosed, "pi_1", OccurredAt, null, "dp_1",
                (GatewayDisputeOutcomes)7));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenADisputeEventWithoutADisputeId_WhenCreated_ThenItThrows(string? disputeId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new GatewayEvent("evt_1", GatewayEventTypes.DisputeOpened, "pi_1", OccurredAt, null, disputeId));
    }

    [Theory]
    [InlineData(GatewayEventTypes.PaymentFailed)]
    [InlineData(GatewayEventTypes.RefundSucceeded)]
    [InlineData(GatewayEventTypes.MethodSaved)]
    public void GivenAnotherEventWithADisputeId_WhenCreated_ThenItThrows(GatewayEventTypes type)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new GatewayEvent("evt_1", type, "pi_1", OccurredAt, null, "dp_1"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyEventId_WhenAnEventIsCreated_ThenItThrows(string? eventId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new GatewayEvent(eventId!, GatewayEventTypes.PaymentSucceeded, "pi_1", OccurredAt));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyObjectId_WhenAnEventIsCreated_ThenItThrows(string? objectId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new GatewayEvent("evt_1", GatewayEventTypes.PaymentSucceeded, objectId!, OccurredAt));
    }

    [Fact]
    public void GivenAnUndefinedType_WhenAnEventIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GatewayEvent("evt_1", (GatewayEventTypes)99, "pi_1", OccurredAt));
    }
}
