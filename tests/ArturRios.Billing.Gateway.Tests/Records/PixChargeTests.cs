using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class PixChargeTests
{
    private static PixCharge Charge() => new()
    {
        PaymentId = "pi_1",
        QrCodePayload = "00020126580014br.gov.bcb.pix",
        ExpiresAt = PixExpiry
    };

    [Fact]
    public void GivenValidFields_WhenAChargeIsCreated_ThenItCarriesThem()
    {
        // Act
        var charge = Charge() with { QrCodeImage = new Uri("https://qr.example/pi_1.png") };

        // Assert
        Assert.Equal("pi_1", charge.PaymentId);
        Assert.Equal("00020126580014br.gov.bcb.pix", charge.QrCodePayload);
        Assert.Equal(new Uri("https://qr.example/pi_1.png"), charge.QrCodeImage);
        Assert.Equal(PixExpiry, charge.ExpiresAt);
    }

    [Fact]
    public void GivenNoImage_WhenAChargeIsCreated_ThenItsImageIsNull()
    {
        // Act & Assert
        Assert.Null(Charge().QrCodeImage);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyPaymentId_WhenAChargeIsCreated_ThenItThrows(string? paymentId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Charge() with { PaymentId = paymentId! });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyPayload_WhenAChargeIsCreated_ThenItThrows(string? payload)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Charge() with { QrCodePayload = payload! });
    }
}
