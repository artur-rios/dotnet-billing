using System.Reflection;

namespace ArturRios.Billing.Tests.Checkout;

[Trait("Category", "Unit")]
public class BillingErrorCodesTests
{
    private static string[] AllCodes() =>
        typeof(BillingErrorCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToArray();

    [Fact]
    public void GivenTheErrorCodes_WhenTheyAreListed_ThenTheyAreExactlyTheThirteenLibraryCodes()
    {
        // Act
        var codes = AllCodes();

        // Assert
        Assert.Equal(
            new[]
            {
                "billing.reference_missing", "billing.reference_too_long", "billing.quantity_invalid",
                "billing.cycle_invalid", "billing.unknown_plan", "billing.unknown_product", "billing.unknown_coupon",
                "billing.style_not_supported", "billing.style_not_configured", "billing.email_invalid",
                "billing.idempotency_key_missing", "billing.idempotency_key_too_long", "billing.quantity_not_supported"
            }.Order(),
            codes.Order());
    }

    [Fact]
    public void GivenTheErrorCodes_WhenTheirPrefixIsRead_ThenEveryOneStartsWithBillingDot()
    {
        Assert.All(AllCodes(), code => Assert.StartsWith("billing.", code, StringComparison.Ordinal));
    }

    [Fact]
    public void GivenTheNamedConstants_WhenTheyAreRead_ThenEachHoldsItsCode()
    {
        Assert.Equal("billing.reference_missing", BillingErrorCodes.ReferenceMissing);
        Assert.Equal("billing.reference_too_long", BillingErrorCodes.ReferenceTooLong);
        Assert.Equal("billing.quantity_invalid", BillingErrorCodes.QuantityInvalid);
        Assert.Equal("billing.cycle_invalid", BillingErrorCodes.CycleInvalid);
        Assert.Equal("billing.unknown_plan", BillingErrorCodes.UnknownPlan);
        Assert.Equal("billing.unknown_product", BillingErrorCodes.UnknownProduct);
        Assert.Equal("billing.unknown_coupon", BillingErrorCodes.UnknownCoupon);
        Assert.Equal("billing.style_not_supported", BillingErrorCodes.StyleNotSupported);
        Assert.Equal("billing.style_not_configured", BillingErrorCodes.StyleNotConfigured);
        Assert.Equal("billing.email_invalid", BillingErrorCodes.EmailInvalid);
        Assert.Equal("billing.idempotency_key_missing", BillingErrorCodes.IdempotencyKeyMissing);
        Assert.Equal("billing.idempotency_key_too_long", BillingErrorCodes.IdempotencyKeyTooLong);
        Assert.Equal("billing.quantity_not_supported", BillingErrorCodes.QuantityNotSupported);
    }
}
