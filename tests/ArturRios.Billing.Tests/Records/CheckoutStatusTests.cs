namespace ArturRios.Billing.Tests.Records;

[Trait("Category", "Unit")]
public class CheckoutStatusTests
{
    [Fact]
    public void GivenAStateAndARawStatus_WhenTheStatusIsCreated_ThenItCarriesBoth()
    {
        // Act
        var status = new CheckoutStatus(CheckoutStates.Processing, "processing");

        // Assert
        Assert.Equal(CheckoutStates.Processing, status.State);
        Assert.Equal("processing", status.RawStatus);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyRawStatus_WhenTheStatusIsCreated_ThenItThrows(string rawStatus)
    {
        Assert.Throws<ArgumentException>(() => new CheckoutStatus(CheckoutStates.Open, rawStatus));
    }

    [Fact]
    public void GivenTheCheckoutStates_WhenTheirValuesAreListed_ThenTheyAreExactlyTheSixNeutralStates()
    {
        Assert.Equal(["Open", "Processing", "Paid", "Failed", "Expired", "Canceled"], Enum.GetNames<CheckoutStates>());
    }
}
