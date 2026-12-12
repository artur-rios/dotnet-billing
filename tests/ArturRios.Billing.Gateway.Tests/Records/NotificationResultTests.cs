namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class NotificationResultTests
{
    private static readonly GatewayEvent Event = new("evt_1", GatewayEventTypes.PaymentSucceeded, "pi_1",
        new DateTimeOffset(2026, 12, 12, 15, 30, 0, TimeSpan.Zero), "bill-42");

    [Fact]
    public void GivenTheNotificationOutcomes_WhenTheirValuesAreListed_ThenTheyAreExactlyTheFourOutcomes()
    {
        // Act & Assert
        Assert.Equal(["Accepted", "Refused", "Ignored", "Unavailable"], Enum.GetNames<NotificationOutcomes>());
    }

    [Fact]
    public void GivenAnEvent_WhenAnAcceptedResultIsCreated_ThenItCarriesTheEvent()
    {
        // Act
        var result = new NotificationResult(NotificationOutcomes.Accepted, Event);

        // Assert
        Assert.Equal(NotificationOutcomes.Accepted, result.Outcome);
        Assert.Equal(Event, result.Event);
    }

    [Fact]
    public void GivenNoEvent_WhenAnAcceptedResultIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new NotificationResult(NotificationOutcomes.Accepted, null));
    }

    [Theory]
    [InlineData(NotificationOutcomes.Refused)]
    [InlineData(NotificationOutcomes.Ignored)]
    [InlineData(NotificationOutcomes.Unavailable)]
    public void GivenAnEvent_WhenAResultOtherThanAcceptedIsCreated_ThenItThrows(NotificationOutcomes outcome)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new NotificationResult(outcome, Event));
    }

    [Theory]
    [InlineData(NotificationOutcomes.Refused)]
    [InlineData(NotificationOutcomes.Ignored)]
    [InlineData(NotificationOutcomes.Unavailable)]
    public void GivenNoEvent_WhenAResultOtherThanAcceptedIsCreated_ThenItCarriesNoEvent(NotificationOutcomes outcome)
    {
        // Act
        var result = new NotificationResult(outcome);

        // Assert
        Assert.Equal(outcome, result.Outcome);
        Assert.Null(result.Event);
    }

    [Fact]
    public void GivenAnUndefinedOutcome_WhenAResultIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new NotificationResult((NotificationOutcomes)99));
    }

    [Fact]
    public void GivenTheShortcuts_WhenUsed_ThenTheyMatchTheConstructor()
    {
        // Act & Assert
        Assert.Equal(new NotificationResult(NotificationOutcomes.Accepted, Event), NotificationResult.Accepted(Event));
        Assert.Equal(new NotificationResult(NotificationOutcomes.Refused), NotificationResult.Refused);
        Assert.Equal(new NotificationResult(NotificationOutcomes.Ignored), NotificationResult.Ignored);
        Assert.Equal(new NotificationResult(NotificationOutcomes.Unavailable), NotificationResult.Unavailable);
    }
}
