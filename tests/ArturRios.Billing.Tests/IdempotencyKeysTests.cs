namespace ArturRios.Billing.Tests;

[Trait("Category", "Unit")]
public class IdempotencyKeysTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void GivenAMissingKey_WhenItIsValidated_ThenItIsAnsweredMissing(string? key)
    {
        Assert.Equal(BillingErrorCodes.IdempotencyKeyMissing, IdempotencyKeys.Validate(key));
    }

    [Fact]
    public void GivenAKeyOf256Characters_WhenItIsValidated_ThenItIsAnsweredTooLong()
    {
        Assert.Equal(BillingErrorCodes.IdempotencyKeyTooLong, IdempotencyKeys.Validate(new string('k', 256)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(255)]
    public void GivenAKeyOfOneTo255Characters_WhenItIsValidated_ThenItHasNoErrorCode(int length)
    {
        Assert.Null(IdempotencyKeys.Validate(new string('k', length)));
    }
}
