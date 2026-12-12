using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class SavedMethodTests
{
    [Fact]
    public void GivenValidFields_WhenAMethodIsCreated_ThenItCarriesThemWithTheCountryUpperCase()
    {
        // Act
        var method = Method() with { IssuerCountry = "br" };

        // Assert
        Assert.Equal("pm_1", method.Token);
        Assert.Equal("cus_1", method.CustomerToken);
        Assert.Equal("visa", method.Brand);
        Assert.Equal("4242", method.Last4);
        Assert.Equal(12, method.ExpiryMonth);
        Assert.Equal(2030, method.ExpiryYear);
        Assert.Equal("BR", method.IssuerCountry);
    }

    [Fact]
    public void GivenNoIssuerCountry_WhenAMethodIsCreated_ThenItsCountryIsNull()
    {
        // Act
        var method = Method() with { IssuerCountry = null };

        // Assert
        Assert.Null(method.IssuerCountry);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("12a4")]
    [InlineData("١٢٣٤")]
    [InlineData("")]
    public void GivenLast4ThatIsNotFourDigits_WhenAMethodIsCreated_ThenItThrows(string last4)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Method() with { Last4 = last4 });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void GivenAnExpiryMonthOutside1To12_WhenAMethodIsCreated_ThenItThrows(int month)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Method() with { ExpiryMonth = month });
    }

    [Theory]
    [InlineData(999)]
    [InlineData(10000)]
    public void GivenAnExpiryYearThatIsNotFourDigits_WhenAMethodIsCreated_ThenItThrows(int year)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Method() with { ExpiryYear = year });
    }

    [Theory]
    [InlineData("")]
    [InlineData("B")]
    [InlineData("BRA")]
    [InlineData("B1")]
    public void GivenAnIssuerCountryThatIsNotTwoAsciiLetters_WhenAMethodIsCreated_ThenItThrows(string country)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Method() with { IssuerCountry = country });
    }

    [Fact]
    public void GivenAnEmptyToken_WhenAMethodIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Method() with { Token = " " });
    }

    [Fact]
    public void GivenAnEmptyCustomerToken_WhenAMethodIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Method() with { CustomerToken = "" });
    }

    [Fact]
    public void GivenAnEmptyBrand_WhenAMethodIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Method() with { Brand = "" });
    }
}
