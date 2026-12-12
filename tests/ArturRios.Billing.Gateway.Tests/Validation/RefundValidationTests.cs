using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Validation;

[Trait("Category", "Unit")]
public class RefundValidationTests
{
    [Fact]
    public void GivenAValidRefund_WhenValidated_ThenThereIsNoCode()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.Validate(Refund(), Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenARefundWithoutAPaymentId_WhenValidated_ThenItIsTokenMissing(string? paymentId)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.TokenMissing,
            GatewayRequestValidator.Validate(Refund() with { PaymentId = paymentId! }, Currencies));
    }

    [Fact]
    public void GivenARefundWithoutAnIdempotencyKey_WhenValidated_ThenItIsKeyMissing()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyMissing,
            GatewayRequestValidator.Validate(Refund() with { IdempotencyKey = "" }, Currencies));
    }

    [Fact]
    public void GivenARefundKeyOf256Characters_WhenValidated_ThenItIsKeyTooLong()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyTooLong,
            GatewayRequestValidator.Validate(Refund() with { IdempotencyKey = new string('k', 256) }, Currencies));
    }

    [Fact]
    public void GivenAZeroRefund_WhenValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid, GatewayRequestValidator.Validate(Refund(0), Currencies));
    }

    [Fact]
    public void GivenARefundWithNoAmount_WhenValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Refund() with { Amount = null! }, Currencies));
    }

    [Fact]
    public void GivenARefundInACurrencyTheGatewayDoesNotCharge_WhenValidated_ThenItIsCurrencyNotSupported()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.CurrencyNotSupported,
            GatewayRequestValidator.Validate(Refund(currency: "EUR"), Currencies));
    }

    [Fact]
    public void GivenARefundFailingEveryCheck_WhenValidated_ThenTheChecksAreAnsweredInOrder()
    {
        // Arrange
        var broken = Refund(0, "EUR") with { PaymentId = "", IdempotencyKey = "" };
        var withPayment = broken with { PaymentId = "pi_1" };
        var withKey = withPayment with { IdempotencyKey = "key" };
        var withAmount = withKey with { Amount = new Money(5, "EUR") };

        // Act
        var codes = new[] { broken, withPayment, withKey, withAmount }
            .Select(refund => GatewayRequestValidator.Validate(refund, Currencies));

        // Assert
        Assert.Equal(
            [
                GatewayErrorCodes.TokenMissing, GatewayErrorCodes.IdempotencyKeyMissing,
                GatewayErrorCodes.AmountInvalid, GatewayErrorCodes.CurrencyNotSupported
            ],
            codes);
    }

    [Fact]
    public void GivenAnInvalidRefund_WhenOfferedAsAResult_ThenItIsDeclinedWithTheCode()
    {
        // Act
        var result = GatewayRequestValidator.AsResult<GatewayRefund>(Refund(0), Currencies);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(GatewayOutcomes.Declined, result.Outcome);
        Assert.Equal(GatewayErrorCodes.AmountInvalid, result.Code);
    }

    [Fact]
    public void GivenAValidRefund_WhenOfferedAsAResult_ThenThereIsNone()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.AsResult<GatewayRefund>(Refund(), Currencies));
    }
}
