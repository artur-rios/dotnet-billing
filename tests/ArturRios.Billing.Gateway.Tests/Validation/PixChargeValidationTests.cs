using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Validation;

[Trait("Category", "Unit")]
public class PixChargeValidationTests
{
    [Fact]
    public void GivenAValidPixRequest_WhenValidated_ThenThereIsNoCode()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.Validate(Pix(), Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GivenAPixRequestWithoutAReference_WhenValidated_ThenItIsReferenceMissing(string? reference)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.ReferenceMissing,
            GatewayRequestValidator.Validate(Pix() with { Reference = reference! }, Currencies));
    }

    [Fact]
    public void GivenAPixReferenceOf201Characters_WhenValidated_ThenItIsReferenceTooLong()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.ReferenceTooLong,
            GatewayRequestValidator.Validate(Pix() with { Reference = new string('r', 201) }, Currencies));
    }

    [Fact]
    public void GivenAPixRequestWithoutAnIdempotencyKey_WhenValidated_ThenItIsKeyMissing()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyMissing,
            GatewayRequestValidator.Validate(Pix() with { IdempotencyKey = " " }, Currencies));
    }

    [Fact]
    public void GivenAPixKeyOf256Characters_WhenValidated_ThenItIsKeyTooLong()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyTooLong,
            GatewayRequestValidator.Validate(Pix() with { IdempotencyKey = new string('k', 256) }, Currencies));
    }

    [Fact]
    public void GivenAZeroPixAmount_WhenValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid, GatewayRequestValidator.Validate(Pix(amount: 0), Currencies));
    }

    [Fact]
    public void GivenAPixRequestWithNoAmount_WhenValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Pix() with { Amount = null! }, Currencies));
    }

    [Fact]
    public void GivenAPixRequestInUsd_WhenValidated_ThenItIsPixCurrencyInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.PixCurrencyInvalid,
            GatewayRequestValidator.Validate(Pix(currency: "USD"), Currencies));
    }

    [Fact]
    public void GivenAPixRequestInACurrencyTheGatewayDoesNotCharge_WhenValidated_ThenThePixCodeIsAnsweredFirst()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.PixCurrencyInvalid,
            GatewayRequestValidator.Validate(Pix(currency: "EUR"), Currencies));
    }

    [Fact]
    public void GivenAGatewayThatDoesNotChargeBrl_WhenAPixRequestIsValidated_ThenItIsCurrencyNotSupported()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.CurrencyNotSupported,
            GatewayRequestValidator.Validate(Pix(), new HashSet<string> { "USD" }));
    }

    [Fact]
    public void GivenAZeroPixAmountInUsd_WhenValidated_ThenTheAmountIsAnsweredFirst()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Pix(amount: 0, currency: "USD"), Currencies));
    }

    [Fact]
    public void GivenAnInvalidPixRequest_WhenOfferedAsAResult_ThenItIsDeclinedWithTheCode()
    {
        // Act
        var result = GatewayRequestValidator.AsResult<PixCharge>(Pix(currency: "USD"), Currencies);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(GatewayOutcomes.Declined, result.Outcome);
        Assert.Equal(GatewayErrorCodes.PixCurrencyInvalid, result.Code);
    }

    [Fact]
    public void GivenAValidPixRequest_WhenOfferedAsAResult_ThenThereIsNone()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.AsResult<PixCharge>(Pix(), Currencies));
    }
}
