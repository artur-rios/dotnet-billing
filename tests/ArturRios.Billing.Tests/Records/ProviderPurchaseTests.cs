namespace ArturRios.Billing.Tests.Records;

[Trait("Category", "Unit")]
public class ProviderPurchaseTests
{
    [Fact]
    public void GivenAPaidPurchase_WhenItIsReported_ThenItCarriesItsFieldsWithTheCurrencyUpperCase()
    {
        // Act
        var purchase = new ProviderPurchase
        {
            Id = "pi_1",
            CustomerId = "cus_1",
            ProductCode = "ebook",
            Quantity = 2,
            Amount = 3000,
            CurrencyCode = "usd",
            Reference = "order-7"
        };

        // Assert
        Assert.Equal("pi_1", purchase.Id);
        Assert.Equal("cus_1", purchase.CustomerId);
        Assert.Equal("ebook", purchase.ProductCode);
        Assert.Equal(2, purchase.Quantity);
        Assert.Equal(3000, purchase.Amount);
        Assert.Equal("USD", purchase.CurrencyCode);
        Assert.Equal("order-7", purchase.Reference);
    }

    [Fact]
    public void GivenAZeroAmount_WhenThePurchaseIsCreated_ThenItIsAccepted()
    {
        Assert.Equal(0, new ProviderPurchase { Id = "pi_1", Quantity = 1, Amount = 0, CurrencyCode = "BRL" }.Amount);
    }

    [Fact]
    public void GivenANegativeAmount_WhenThePurchaseIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            new ProviderPurchase { Id = "pi_1", Quantity = 1, Amount = -1, CurrencyCode = "BRL" });
    }

    [Theory]
    [InlineData("BR")]
    [InlineData("B1L")]
    [InlineData("")]
    public void GivenAMalformedCurrency_WhenThePurchaseIsCreated_ThenItThrows(string currency)
    {
        Assert.Throws<ArgumentException>(() =>
            new ProviderPurchase { Id = "pi_1", Quantity = 1, Amount = 100, CurrencyCode = currency });
    }

    [Fact]
    public void GivenQuantityZero_WhenThePurchaseIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            new ProviderPurchase { Id = "pi_1", Quantity = 0, Amount = 100, CurrencyCode = "BRL" });
    }

    [Fact]
    public void GivenAnEmptyId_WhenThePurchaseIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            new ProviderPurchase { Id = " ", Quantity = 1, Amount = 100, CurrencyCode = "BRL" });
    }
}
