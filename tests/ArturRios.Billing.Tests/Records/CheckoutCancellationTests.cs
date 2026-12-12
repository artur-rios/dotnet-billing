namespace ArturRios.Billing.Tests.Records;

[Trait("Category", "Unit")]
public class CheckoutCancellationTests
{
    private static readonly DateTimeOffset Expiry = new(2026, 12, 12, 18, 0, 0, TimeSpan.Zero);

    [Fact]
    public void GivenNotCancelableWithItsExpiry_WhenTheCancellationIsCreated_ThenItCarriesTheExpiry()
    {
        // Act
        var cancellation = new CheckoutCancellation(CheckoutCancellationStates.NotCancelable, Expiry);

        // Assert
        Assert.Equal(CheckoutCancellationStates.NotCancelable, cancellation.State);
        Assert.Equal(Expiry, cancellation.ExpiresAt);
    }

    [Fact]
    public void GivenNotCancelableWithoutAnExpiry_WhenTheCancellationIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new CheckoutCancellation(CheckoutCancellationStates.NotCancelable));
    }

    [Theory]
    [InlineData(CheckoutCancellationStates.Canceled)]
    [InlineData(CheckoutCancellationStates.AlreadyExpired)]
    [InlineData(CheckoutCancellationStates.AlreadyPaid)]
    public void GivenAnyOtherStateWithoutAnExpiry_WhenTheCancellationIsCreated_ThenItHasNoExpiry(
        CheckoutCancellationStates state)
    {
        // Act
        var cancellation = new CheckoutCancellation(state);

        // Assert
        Assert.Equal(state, cancellation.State);
        Assert.Null(cancellation.ExpiresAt);
    }

    [Theory]
    [InlineData(CheckoutCancellationStates.Canceled)]
    [InlineData(CheckoutCancellationStates.AlreadyExpired)]
    [InlineData(CheckoutCancellationStates.AlreadyPaid)]
    public void GivenAnyOtherStateWithAnExpiry_WhenTheCancellationIsCreated_ThenItThrows(
        CheckoutCancellationStates state)
    {
        Assert.Throws<ArgumentException>(() => new CheckoutCancellation(state, Expiry));
    }

    [Fact]
    public void GivenTheCheckoutCancellationStates_WhenTheirValuesAreListed_ThenTheyAreExactlyTheFourEndings()
    {
        Assert.Equal(
            ["Canceled", "AlreadyExpired", "AlreadyPaid", "NotCancelable"],
            Enum.GetNames<CheckoutCancellationStates>());
    }
}
