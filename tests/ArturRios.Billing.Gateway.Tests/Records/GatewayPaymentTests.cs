using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class GatewayPaymentTests
{
    [Fact]
    public void GivenThePaymentStates_WhenTheirValuesAreListed_ThenTheyAreExactlyTheFiveStates()
    {
        // Act & Assert
        Assert.Equal(["Pending", "Succeeded", "Failed", "NeedsCustomer", "Canceled"],
            Enum.GetNames<GatewayPaymentStates>());
    }

    [Fact]
    public void GivenValidFields_WhenAPaymentIsCreated_ThenItCarriesThem()
    {
        // Act
        var payment = Payment(GatewayPaymentStates.Pending) with { MethodToken = "pm_1" };

        // Assert
        Assert.Equal("pi_1", payment.PaymentId);
        Assert.Equal(new Money(1990, "BRL"), payment.Amount);
        Assert.Equal(GatewayPaymentStates.Pending, payment.State);
        Assert.Equal("pm_1", payment.MethodToken);
    }

    [Fact]
    public void GivenAZeroAmount_WhenAPaymentIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Payment() with { Amount = new Money(0, "BRL") });
    }

    [Fact]
    public void GivenAnEmptyPaymentId_WhenAPaymentIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Payment() with { PaymentId = "" });
    }
}
