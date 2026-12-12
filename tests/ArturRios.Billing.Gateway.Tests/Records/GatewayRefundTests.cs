namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class GatewayRefundTests
{
    private static GatewayRefund Refund() => new()
    {
        RefundId = "re_1",
        PaymentId = "pi_1",
        Amount = new Money(990, "BRL"),
        State = GatewayRefundStates.Pending
    };

    [Fact]
    public void GivenTheRefundStates_WhenTheirValuesAreListed_ThenTheyAreExactlyTheThreeStates()
    {
        // Act & Assert
        Assert.Equal(["Pending", "Succeeded", "Failed"], Enum.GetNames<GatewayRefundStates>());
    }

    [Fact]
    public void GivenValidFields_WhenARefundIsCreated_ThenItCarriesThem()
    {
        // Act
        var refund = Refund();

        // Assert
        Assert.Equal("re_1", refund.RefundId);
        Assert.Equal("pi_1", refund.PaymentId);
        Assert.Equal(new Money(990, "BRL"), refund.Amount);
        Assert.Equal(GatewayRefundStates.Pending, refund.State);
    }

    [Fact]
    public void GivenAZeroAmount_WhenARefundIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Refund() with { Amount = new Money(0, "BRL") });
    }

    [Fact]
    public void GivenNoAmount_WhenARefundIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Refund() with { Amount = null! });
    }

    [Fact]
    public void GivenAnEmptyRefundId_WhenARefundIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Refund() with { RefundId = "" });
    }

    [Fact]
    public void GivenAnEmptyPaymentId_WhenARefundIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Refund() with { PaymentId = " " });
    }
}
