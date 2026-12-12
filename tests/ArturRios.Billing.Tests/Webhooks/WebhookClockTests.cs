namespace ArturRios.Billing.Tests.Webhooks;

[Trait("Category", "Unit")]
public class WebhookClockTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(5);

    [Theory]
    [InlineData(0)]
    [InlineData(-299)]
    [InlineData(299)]
    [InlineData(-300)]
    [InlineData(300)]
    public void GivenASigningTimeWithinTheTolerance_WhenItIsChecked_ThenItIsWithin(int secondsFromNow)
    {
        Assert.True(WebhookClock.IsWithin(Now.AddSeconds(secondsFromNow), Now, Tolerance));
    }

    [Theory]
    [InlineData(-301)]
    [InlineData(301)]
    [InlineData(-86400)]
    public void GivenASigningTimeBeyondTheTolerance_WhenItIsChecked_ThenItIsNotWithin(int secondsFromNow)
    {
        Assert.False(WebhookClock.IsWithin(Now.AddSeconds(secondsFromNow), Now, Tolerance));
    }

    [Fact]
    public void GivenTimesInDifferentOffsets_WhenTheyAreChecked_ThenTheInstantsAreCompared()
    {
        // Arrange: 09:00 at UTC-3 is 12:00 UTC
        var signedAt = new DateTimeOffset(2026, 12, 12, 9, 0, 0, TimeSpan.FromHours(-3));

        // Act and Assert
        Assert.True(WebhookClock.IsWithin(signedAt, Now, TimeSpan.FromSeconds(1)));
    }

    [Fact]
    public void GivenTheExtremesOfTime_WhenTheyAreChecked_ThenItAnswersWithoutOverflowing()
    {
        Assert.False(WebhookClock.IsWithin(DateTimeOffset.MinValue, DateTimeOffset.MaxValue, Tolerance));
        Assert.False(WebhookClock.IsWithin(DateTimeOffset.MaxValue, DateTimeOffset.MinValue, Tolerance));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GivenAToleranceOfZeroOrLess_WhenATimeIsChecked_ThenItThrows(int ticks)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WebhookClock.IsWithin(Now, Now, TimeSpan.FromTicks(ticks)));
    }
}
