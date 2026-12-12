namespace ArturRios.Billing.Gateway.Tests.Results;

[Trait("Category", "Unit")]
public class MoneyTests
{
    [Fact]
    public void GivenAnAmountAndALowercaseCode_WhenMoneyIsCreated_ThenItKeepsTheAmountAndStoresTheCodeUpperCase()
    {
        // Act
        var money = new Money(1990, "brl");

        // Assert
        Assert.Equal(1990, money.Amount);
        Assert.Equal("BRL", money.CurrencyCode);
    }

    [Fact]
    public void GivenAZeroAmount_WhenMoneyIsCreated_ThenItIsAccepted()
    {
        // Act
        var money = new Money(0, "USD");

        // Assert
        Assert.Equal(0, money.Amount);
    }

    [Fact]
    public void GivenANegativeAmount_WhenMoneyIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Money(-1, "BRL"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("BR")]
    [InlineData("BRLX")]
    [InlineData("B1L")]
    [InlineData("BÇL")]
    public void GivenACodeThatIsNotThreeAsciiLetters_WhenMoneyIsCreated_ThenItThrows(string? currencyCode)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Money(100, currencyCode!));
    }

    [Fact]
    public void GivenMoney_WhenCopiedWithANegativeAmount_ThenItThrows()
    {
        // Arrange
        var money = new Money(100, "BRL");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => money with { Amount = -5 });
    }

    [Fact]
    public void GivenMoney_WhenCopiedWithALowercaseCode_ThenTheCopyStoresItUpperCase()
    {
        // Arrange
        var money = new Money(100, "BRL");

        // Act
        var copy = money with { CurrencyCode = "usd" };

        // Assert
        Assert.Equal("USD", copy.CurrencyCode);
    }

    [Fact]
    public void GivenTheSameAmountInCodesOfDifferentCase_WhenCompared_ThenTheyAreEqual()
    {
        // Act & Assert
        Assert.Equal(new Money(500, "brl"), new Money(500, "BRL"));
    }
}
