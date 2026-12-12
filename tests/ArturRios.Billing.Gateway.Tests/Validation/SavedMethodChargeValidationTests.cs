using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Validation;

[Trait("Category", "Unit")]
public class SavedMethodChargeValidationTests
{
    [Fact]
    public void GivenAValidCharge_WhenValidated_ThenThereIsNoCode()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.Validate(Charge(), Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GivenAChargeWithoutAReference_WhenValidated_ThenItIsReferenceMissing(string? reference)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.ReferenceMissing,
            GatewayRequestValidator.Validate(Charge() with { Reference = reference! }, Currencies));
    }

    [Fact]
    public void GivenAChargeReferenceOf201Characters_WhenValidated_ThenItIsReferenceTooLong()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.ReferenceTooLong,
            GatewayRequestValidator.Validate(Charge() with { Reference = new string('r', 201) }, Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenAChargeWithoutAMethodToken_WhenValidated_ThenItIsTokenMissing(string? methodToken)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.TokenMissing,
            GatewayRequestValidator.Validate(Charge() with { MethodToken = methodToken! }, Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenAChargeWithoutACustomerToken_WhenValidated_ThenItIsTokenMissing(string? customerToken)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.TokenMissing,
            GatewayRequestValidator.Validate(Charge() with { CustomerToken = customerToken! }, Currencies));
    }

    [Fact]
    public void GivenAChargeWithoutAnIdempotencyKey_WhenValidated_ThenItIsKeyMissing()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyMissing,
            GatewayRequestValidator.Validate(Charge() with { IdempotencyKey = "" }, Currencies));
    }

    [Fact]
    public void GivenAChargeKeyOf256Characters_WhenValidated_ThenItIsKeyTooLong()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyTooLong,
            GatewayRequestValidator.Validate(Charge() with { IdempotencyKey = new string('k', 256) }, Currencies));
    }

    [Fact]
    public void GivenAZeroCharge_WhenValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Charge(amount: 0), Currencies));
    }

    [Fact]
    public void GivenAChargeWithNoAmount_WhenValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Charge() with { Amount = null! }, Currencies));
    }

    [Fact]
    public void GivenAChargeInACurrencyTheGatewayDoesNotCharge_WhenValidated_ThenItIsCurrencyNotSupported()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.CurrencyNotSupported,
            GatewayRequestValidator.Validate(Charge(currency: "EUR"), Currencies));
    }

    [Fact]
    public void GivenAChargeFailingEveryCheck_WhenValidated_ThenTheChecksAreAnsweredInOrder()
    {
        // Arrange
        var broken = Charge(amount: 0, currency: "EUR") with
        {
            Reference = "",
            MethodToken = "",
            CustomerToken = "",
            IdempotencyKey = ""
        };
        var withReference = broken with { Reference = "bill-42" };
        var withTokens = withReference with { MethodToken = "pm_1", CustomerToken = "cus_1" };
        var withKey = withTokens with { IdempotencyKey = "key" };
        var withAmount = withKey with { Amount = new Money(5, "EUR") };

        // Act
        var codes = new[] { broken, withReference, withTokens, withKey, withAmount }
            .Select(charge => GatewayRequestValidator.Validate(charge, Currencies));

        // Assert
        Assert.Equal(
            [
                GatewayErrorCodes.ReferenceMissing, GatewayErrorCodes.TokenMissing,
                GatewayErrorCodes.IdempotencyKeyMissing, GatewayErrorCodes.AmountInvalid,
                GatewayErrorCodes.CurrencyNotSupported
            ],
            codes);
    }

    [Fact]
    public void GivenAnInvalidCharge_WhenOfferedAsAResult_ThenItIsDeclinedWithTheCode()
    {
        // Act
        var result = GatewayRequestValidator.AsResult<GatewayPayment>(Charge(amount: 0), Currencies);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(GatewayOutcomes.Declined, result.Outcome);
        Assert.Equal(GatewayErrorCodes.AmountInvalid, result.Code);
    }

    [Fact]
    public void GivenAValidCharge_WhenOfferedAsAResult_ThenThereIsNone()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.AsResult<GatewayPayment>(Charge(), Currencies));
    }
}
