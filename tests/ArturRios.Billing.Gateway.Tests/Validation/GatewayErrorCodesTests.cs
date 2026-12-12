using System.Reflection;

namespace ArturRios.Billing.Gateway.Tests.Validation;

[Trait("Category", "Unit")]
public class GatewayErrorCodesTests
{
    [Fact]
    public void GivenTheGatewayErrorCodes_WhenListed_ThenTheyAreExactlyTheTenLibraryCodes()
    {
        // Act
        var codes = typeof(GatewayErrorCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => (string)field.GetValue(null)!).Order();

        // Assert
        Assert.Equal(
            new[]
            {
                "billing.credentials_invalid", "billing.reference_missing", "billing.reference_too_long",
                "billing.token_missing", "billing.idempotency_key_missing", "billing.idempotency_key_too_long",
                "billing.amount_invalid", "billing.currency_not_supported", "billing.pix_currency_invalid",
                "billing.card_currency_mismatch"
            }.Order(),
            codes);
    }

    [Fact]
    public void GivenTheCodesTheProviderContractShares_WhenCompared_ThenTheyEqualTheBillingErrorCodes()
    {
        // Act & Assert
        Assert.Equal(BillingErrorCodes.ReferenceMissing, GatewayErrorCodes.ReferenceMissing);
        Assert.Equal(BillingErrorCodes.ReferenceTooLong, GatewayErrorCodes.ReferenceTooLong);
        Assert.Equal(BillingErrorCodes.IdempotencyKeyMissing, GatewayErrorCodes.IdempotencyKeyMissing);
        Assert.Equal(BillingErrorCodes.IdempotencyKeyTooLong, GatewayErrorCodes.IdempotencyKeyTooLong);
    }
}
