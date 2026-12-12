namespace ArturRios.Billing.Tests.Records;

[Trait("Category", "Unit")]
public class PriceAmountTests
{
    [Fact]
    public void GivenAnAmountAndALowerCaseCurrency_WhenThePriceAmountIsCreated_ThenTheCurrencyIsStoredUpperCase()
    {
        // Act
        var amount = new PriceAmount(4990, "brl");

        // Assert
        Assert.Equal(4990, amount.Amount);
        Assert.Equal("BRL", amount.CurrencyCode);
    }

    [Fact]
    public void GivenAZeroAmount_WhenThePriceAmountIsCreated_ThenItIsAccepted()
    {
        Assert.Equal(0, new PriceAmount(0, "USD").Amount);
    }

    [Fact]
    public void GivenANegativeAmount_WhenThePriceAmountIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new PriceAmount(-1, "USD"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("US")]
    [InlineData("USDT")]
    [InlineData("U5D")]
    [InlineData("US ")]
    [InlineData("ÉUR")]
    public void GivenACurrencyThatIsNotThreeAsciiLetters_WhenThePriceAmountIsCreated_ThenItThrows(string currency)
    {
        Assert.Throws<ArgumentException>(() => new PriceAmount(100, currency));
    }

    [Fact]
    public void GivenANullCurrency_WhenThePriceAmountIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new PriceAmount(100, null!));
    }
}
