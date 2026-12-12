namespace ArturRios.Billing.Gateway.Tests.Results;

[Trait("Category", "Unit")]
public class GatewayResultTests
{
    [Fact]
    public void GivenTheGatewayOutcomes_WhenTheirValuesAreListed_ThenTheyAreExactlyTheFourOutcomes()
    {
        // Act
        var names = Enum.GetNames<GatewayOutcomes>();

        // Assert
        Assert.Equal(["Succeeded", "Declined", "NeedsCustomer", "Unavailable"], names);
    }

    [Fact]
    public void GivenAValue_WhenASucceededResultIsCreated_ThenItCarriesTheValueAndNothingElse()
    {
        // Act
        var result = GatewayResult<string>.Succeeded("pi_123");

        // Assert
        Assert.Equal(GatewayOutcomes.Succeeded, result.Outcome);
        Assert.Equal("pi_123", result.Value);
        Assert.Null(result.Code);
        Assert.Null(result.Message);
        Assert.Null(result.CustomerAction);
        Assert.False(result.OutcomeUnknown);
    }

    [Fact]
    public void GivenANullValue_WhenASucceededResultIsCreated_ThenItCarriesNoValue()
    {
        // Act
        var result = GatewayResult<string?>.Succeeded(null);

        // Assert
        Assert.Equal(GatewayOutcomes.Succeeded, result.Outcome);
        Assert.Null(result.Value);
    }

    [Fact]
    public void GivenACodeAndAMessage_WhenADeclinedResultIsCreated_ThenItCarriesThemAndNoValue()
    {
        // Act
        var result = GatewayResult<string>.Declined("card_declined", "insufficient_funds");

        // Assert
        Assert.Equal(GatewayOutcomes.Declined, result.Outcome);
        Assert.Equal("card_declined", result.Code);
        Assert.Equal("insufficient_funds", result.Message);
        Assert.Null(result.Value);
        Assert.Null(result.CustomerAction);
        Assert.False(result.OutcomeUnknown);
    }

    [Fact]
    public void GivenACodeAlone_WhenADeclinedResultIsCreated_ThenItsMessageIsNull()
    {
        // Act
        var result = GatewayResult<bool>.Declined("billing.credentials_invalid");

        // Assert
        Assert.Equal("billing.credentials_invalid", result.Code);
        Assert.Null(result.Message);
        Assert.False(result.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GivenAnEmptyCode_WhenADeclinedResultIsCreated_ThenItThrows(string? code)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => GatewayResult<string>.Declined(code!));
    }

    [Fact]
    public void GivenACustomerActionAndAValue_WhenANeedsCustomerResultIsCreated_ThenItCarriesBoth()
    {
        // Act
        var result = GatewayResult<string>.NeedsCustomer("pi_123_secret_456", "pi_123");

        // Assert
        Assert.Equal(GatewayOutcomes.NeedsCustomer, result.Outcome);
        Assert.Equal("pi_123_secret_456", result.CustomerAction);
        Assert.Equal("pi_123", result.Value);
        Assert.Null(result.Code);
        Assert.Null(result.Message);
        Assert.False(result.OutcomeUnknown);
    }

    [Fact]
    public void GivenACustomerActionAlone_WhenANeedsCustomerResultIsCreated_ThenItCarriesNoValue()
    {
        // Act
        var result = GatewayResult<string>.NeedsCustomer("pi_123_secret_456");

        // Assert
        Assert.Equal("pi_123_secret_456", result.CustomerAction);
        Assert.Null(result.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GivenAnEmptyCustomerAction_WhenANeedsCustomerResultIsCreated_ThenItThrows(string? customerAction)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => GatewayResult<string>.NeedsCustomer(customerAction!));
    }

    [Fact]
    public void GivenNothing_WhenAnUnavailableResultIsCreated_ThenItsOutcomeIsUnknownAndItCarriesNothingElse()
    {
        // Act
        var result = GatewayResult<string>.Unavailable();

        // Assert
        Assert.Equal(GatewayOutcomes.Unavailable, result.Outcome);
        Assert.True(result.OutcomeUnknown);
        Assert.Null(result.Message);
        Assert.Null(result.Value);
        Assert.Null(result.Code);
        Assert.Null(result.CustomerAction);
    }

    [Fact]
    public void GivenAMessageAndAKnownOutcome_WhenAnUnavailableResultIsCreated_ThenItCarriesThem()
    {
        // Act
        var result = GatewayResult<string>.Unavailable("rate limited", outcomeUnknown: false);

        // Assert
        Assert.Equal(GatewayOutcomes.Unavailable, result.Outcome);
        Assert.Equal("rate limited", result.Message);
        Assert.False(result.OutcomeUnknown);
    }

    [Fact]
    public void GivenTwoResultsWithTheSameContents_WhenCompared_ThenTheyAreEqual()
    {
        // Act
        var first = GatewayResult<string>.Declined("card_declined", "do_not_honor");
        var second = GatewayResult<string>.Declined("card_declined", "do_not_honor");

        // Assert
        Assert.Equal(first, second);
    }
}
