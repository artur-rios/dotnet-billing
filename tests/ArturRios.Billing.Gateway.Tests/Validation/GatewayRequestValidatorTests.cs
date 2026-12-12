using ArturRios.Billing.Gateway.Tests.Records;
using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Validation;

[Trait("Category", "Unit")]
public class GatewayRequestValidatorTests
{
    // Card entry requests

    [Theory]
    [InlineData(CardEntryModes.Pay, 1990)]
    [InlineData(CardEntryModes.PayAndSave, 1)]
    [InlineData(CardEntryModes.Save, 0)]
    public void GivenAValidEntryRequest_WhenValidated_ThenThereIsNoCode(CardEntryModes mode, long amount)
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.Validate(Entry(mode, amount), Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GivenAnEntryRequestWithoutAReference_WhenValidated_ThenItIsReferenceMissing(string? reference)
    {
        // Act
        var code = GatewayRequestValidator.Validate(Entry() with { Reference = reference! }, Currencies);

        // Assert
        Assert.Equal(GatewayErrorCodes.ReferenceMissing, code);
    }

    [Fact]
    public void GivenAnEntryReferenceOf201Characters_WhenValidated_ThenItIsReferenceTooLong()
    {
        // Act
        var code = GatewayRequestValidator.Validate(Entry() with { Reference = new string('r', 201) }, Currencies);

        // Assert
        Assert.Equal(GatewayErrorCodes.ReferenceTooLong, code);
    }

    [Fact]
    public void GivenAnEntryReferenceOf200Characters_WhenValidated_ThenThereIsNoCode()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.Validate(Entry() with { Reference = new string('r', 200) }, Currencies));
    }

    [Theory]
    [InlineData(CardEntryModes.Pay, 0)]
    [InlineData(CardEntryModes.PayAndSave, 0)]
    [InlineData(CardEntryModes.Save, 100)]
    public void GivenAnAmountTheModeDoesNotAllow_WhenAnEntryIsValidated_ThenItIsAmountInvalid(CardEntryModes mode,
        long amount)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Entry(mode, amount), Currencies));
    }

    [Fact]
    public void GivenNoAmount_WhenAnEntryIsValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Entry() with { Amount = null! }, Currencies));
    }

    [Fact]
    public void GivenACurrencyTheGatewayDoesNotCharge_WhenAnEntryIsValidated_ThenItIsCurrencyNotSupported()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.CurrencyNotSupported,
            GatewayRequestValidator.Validate(Entry(currency: "eur"), Currencies));
    }

    [Fact]
    public void GivenAMissingReferenceAndAZeroAmount_WhenAnEntryIsValidated_ThenTheReferenceIsAnsweredFirst()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.ReferenceMissing,
            GatewayRequestValidator.Validate(Entry(amount: 0) with { Reference = "" }, Currencies));
    }

    [Fact]
    public void GivenAZeroAmountInAnUnsupportedCurrency_WhenAnEntryIsValidated_ThenTheAmountIsAnsweredFirst()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Entry(amount: 0, currency: "EUR"), Currencies));
    }

    // Card confirmation requests

    [Theory]
    [InlineData(CardEntryModes.Pay, 1990)]
    [InlineData(CardEntryModes.PayAndSave, 1990)]
    [InlineData(CardEntryModes.Save, 0)]
    public void GivenAValidConfirmationRequest_WhenValidated_ThenThereIsNoCode(CardEntryModes mode, long amount)
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.Validate(Confirmation(mode, amount), Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenAConfirmationWithoutAnEntryToken_WhenValidated_ThenItIsTokenMissing(string? entryToken)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.TokenMissing,
            GatewayRequestValidator.Validate(Confirmation() with { EntryToken = entryToken! }, Currencies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GivenAConfirmationWithoutAnIdempotencyKey_WhenValidated_ThenItIsKeyMissing(string? key)
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyMissing,
            GatewayRequestValidator.Validate(Confirmation() with { IdempotencyKey = key! }, Currencies));
    }

    [Fact]
    public void GivenAConfirmationKeyOf256Characters_WhenValidated_ThenItIsKeyTooLong()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.IdempotencyKeyTooLong,
            GatewayRequestValidator.Validate(Confirmation() with { IdempotencyKey = new string('k', 256) },
                Currencies));
    }

    [Fact]
    public void GivenAConfirmationKeyOf255Characters_WhenValidated_ThenThereIsNoCode()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.Validate(Confirmation() with { IdempotencyKey = new string('k', 255) },
            Currencies));
    }

    [Fact]
    public void GivenAConfirmationInSaveModeWithAnAmount_WhenValidated_ThenItIsAmountInvalid()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.AmountInvalid,
            GatewayRequestValidator.Validate(Confirmation(CardEntryModes.Save, 100), Currencies));
    }

    [Fact]
    public void GivenAConfirmationInAnUnsupportedCurrency_WhenValidated_ThenItIsCurrencyNotSupported()
    {
        // Act & Assert
        Assert.Equal(GatewayErrorCodes.CurrencyNotSupported,
            GatewayRequestValidator.Validate(Confirmation(currency: "GBP"), Currencies));
    }

    [Fact]
    public void GivenAConfirmationFailingEveryCheck_WhenValidated_ThenTheChecksAreAnsweredInOrder()
    {
        // Arrange
        var broken = Confirmation(amount: 0, currency: "GBP") with
        {
            Reference = "",
            EntryToken = "",
            IdempotencyKey = ""
        };

        // Act
        var codes = new[]
        {
            GatewayRequestValidator.Validate(broken, Currencies),
            GatewayRequestValidator.Validate(broken with { Reference = "bill-42" }, Currencies),
            GatewayRequestValidator.Validate(broken with { Reference = "bill-42", EntryToken = "tok" }, Currencies),
            GatewayRequestValidator.Validate(
                broken with { Reference = "bill-42", EntryToken = "tok", IdempotencyKey = "key" }, Currencies),
            GatewayRequestValidator.Validate(
                broken with
                {
                    Reference = "bill-42", EntryToken = "tok", IdempotencyKey = "key", Amount = new Money(5, "GBP")
                }, Currencies)
        };

        // Assert
        Assert.Equal(
            [
                GatewayErrorCodes.ReferenceMissing, GatewayErrorCodes.TokenMissing,
                GatewayErrorCodes.IdempotencyKeyMissing, GatewayErrorCodes.AmountInvalid,
                GatewayErrorCodes.CurrencyNotSupported
            ],
            codes);
    }

    // As results

    [Fact]
    public void GivenAnInvalidEntryRequest_WhenOfferedAsAResult_ThenItIsDeclinedWithTheCode()
    {
        // Act
        var result = GatewayRequestValidator.AsResult<CardEntry>(Entry(amount: 0), Currencies);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(GatewayOutcomes.Declined, result.Outcome);
        Assert.Equal(GatewayErrorCodes.AmountInvalid, result.Code);
    }

    [Fact]
    public void GivenAValidEntryRequest_WhenOfferedAsAResult_ThenThereIsNone()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.AsResult<CardEntry>(Entry(), Currencies));
    }

    [Fact]
    public void GivenAnInvalidConfirmationRequest_WhenOfferedAsAResult_ThenItIsDeclinedWithTheCode()
    {
        // Act
        var result = GatewayRequestValidator.AsResult<CardConfirmation>(
            Confirmation() with { EntryToken = "" }, Currencies);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(GatewayOutcomes.Declined, result.Outcome);
        Assert.Equal(GatewayErrorCodes.TokenMissing, result.Code);
    }

    [Fact]
    public void GivenAValidConfirmationRequest_WhenOfferedAsAResult_ThenThereIsNone()
    {
        // Act & Assert
        Assert.Null(GatewayRequestValidator.AsResult<CardConfirmation>(Confirmation(), Currencies));
    }
}
