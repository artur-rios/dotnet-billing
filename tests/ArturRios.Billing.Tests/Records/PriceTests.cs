namespace ArturRios.Billing.Tests.Records;

[Trait("Category", "Unit")]
public class PriceTests
{
    [Fact]
    public void GivenAPlanSoldInTwoCurrencies_WhenThePriceIsCreated_ThenItCarriesOneAmountPerCurrency()
    {
        // Act
        var price = new Price("pro", BillingCycles.Monthly, [new PriceAmount(4990, "BRL"), new PriceAmount(990, "USD")]);

        // Assert
        Assert.Equal("pro", price.Code);
        Assert.Equal(BillingCycles.Monthly, price.Cycle);
        Assert.Equal([new PriceAmount(4990, "BRL"), new PriceAmount(990, "USD")], price.Amounts);
    }

    [Fact]
    public void GivenAOneOffProduct_WhenThePriceIsCreated_ThenItHasNoCycle()
    {
        // Act
        var price = new Price("ebook", null, [new PriceAmount(1500, "USD")]);

        // Assert
        Assert.Null(price.Cycle);
    }

    [Fact]
    public void GivenNoAmount_WhenThePriceIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new Price("pro", BillingCycles.Monthly, []));
    }

    [Fact]
    public void GivenTwoAmountsInTheSameCurrency_WhenThePriceIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            new Price("pro", BillingCycles.Monthly, [new PriceAmount(990, "usd"), new PriceAmount(1090, "USD")]));
    }

    [Fact]
    public void GivenANullAmountInTheList_WhenThePriceIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new Price("pro", BillingCycles.Monthly, [null!]));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyCode_WhenThePriceIsCreated_ThenItThrows(string code)
    {
        Assert.Throws<ArgumentException>(() => new Price(code, BillingCycles.Monthly, [new PriceAmount(990, "USD")]));
    }

    [Fact]
    public void GivenTheCallersListChangesAfterward_WhenThePriceIsRead_ThenItsAmountsAreUnchanged()
    {
        // Arrange
        var amounts = new List<PriceAmount> { new(990, "USD") };
        var price = new Price("pro", BillingCycles.Monthly, amounts);

        // Act
        amounts.Add(new PriceAmount(4990, "BRL"));

        // Assert
        Assert.Single(price.Amounts);
    }

    [Fact]
    public void GivenTheBillingCycles_WhenTheirValuesAreListed_ThenTheyAreExactlyMonthlyAndYearly()
    {
        Assert.Equal(["Monthly", "Yearly"], Enum.GetNames<BillingCycles>());
    }

    [Fact]
    public void GivenTwoPricesWithTheSameCodeCycleAndAmounts_WhenTheyAreCompared_ThenTheyAreEqual()
    {
        // Arrange
        var first = new Price("pro", BillingCycles.Monthly, [new PriceAmount(4990, "BRL"), new PriceAmount(990, "USD")]);
        var second = new Price("pro", BillingCycles.Monthly, [new PriceAmount(4990, "brl"), new PriceAmount(990, "usd")]);

        // Act and Assert
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void GivenTwoPricesWhoseAmountsDiffer_WhenTheyAreCompared_ThenTheyAreNotEqual()
    {
        // Arrange
        var first = new Price("pro", BillingCycles.Monthly, [new PriceAmount(990, "USD")]);
        var second = new Price("pro", BillingCycles.Monthly, [new PriceAmount(1090, "USD")]);

        // Act and Assert
        Assert.NotEqual(first, second);
    }
}
