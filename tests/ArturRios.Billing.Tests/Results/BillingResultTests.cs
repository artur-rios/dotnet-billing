namespace ArturRios.Billing.Tests.Results;

[Trait("Category", "Unit")]
public class BillingResultTests
{
    [Fact]
    public void GivenAValue_WhenAnOkResultIsCreated_ThenItCarriesTheValueAndNoErrorCode()
    {
        // Act
        var result = BillingResult<string>.Ok("cs_123");

        // Assert
        Assert.Equal(BillingOutcomes.Ok, result.Outcome);
        Assert.Equal("cs_123", result.Value);
        Assert.Null(result.ErrorCode);
    }

    [Fact]
    public void GivenAProviderErrorCode_WhenARejectedResultIsCreated_ThenItCarriesTheCodeAndNoValue()
    {
        // Act
        var result = BillingResult<string>.Rejected("resource_missing");

        // Assert
        Assert.Equal(BillingOutcomes.Rejected, result.Outcome);
        Assert.Equal("resource_missing", result.ErrorCode);
        Assert.Null(result.Value);
    }

    [Fact]
    public void GivenNoProviderErrorCode_WhenARejectedResultIsCreated_ThenItsErrorCodeIsNull()
    {
        // Act
        var result = BillingResult<bool>.Rejected(null);

        // Assert
        Assert.Equal(BillingOutcomes.Rejected, result.Outcome);
        Assert.Null(result.ErrorCode);
        Assert.False(result.Value);
    }

    [Fact]
    public void GivenNothing_WhenAnUnavailableResultIsCreated_ThenItCarriesNoValueAndNoErrorCode()
    {
        // Act
        var result = BillingResult<string>.Unavailable();

        // Assert
        Assert.Equal(BillingOutcomes.Unavailable, result.Outcome);
        Assert.Null(result.Value);
        Assert.Null(result.ErrorCode);
    }

    [Fact]
    public void GivenTheOutcomes_WhenTheirValuesAreListed_ThenTheyAreExactlyOkRejectedAndUnavailable()
    {
        // Act
        var names = Enum.GetNames<BillingOutcomes>();

        // Assert
        Assert.Equal(["Ok", "Rejected", "Unavailable"], names);
    }
}
