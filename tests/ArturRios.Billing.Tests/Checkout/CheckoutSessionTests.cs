namespace ArturRios.Billing.Tests.Checkout;

[Trait("Category", "Unit")]
public class CheckoutSessionTests
{
    private static readonly Uri PayUrl = new("https://pay.example.com/c/cs_1");
    private static readonly DateTimeOffset Expiry = new(2026, 12, 13, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void GivenAUrl_WhenAHostedSessionIsCreated_ThenItCarriesItsIdUrlAndExpiry()
    {
        // Act
        var session = CheckoutSession.Hosted("cs_1", PayUrl, Expiry);

        // Assert
        Assert.Equal("cs_1", session.Id);
        Assert.Equal(CheckoutStyles.Hosted, session.Style);
        Assert.Equal(PayUrl, session.Url);
        Assert.Null(session.ClientSecret);
        Assert.Equal(Expiry, session.ExpiresAt);
    }

    [Fact]
    public void GivenNoUrl_WhenAHostedSessionIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => CheckoutSession.Hosted("cs_1", null!));
    }

    [Fact]
    public void GivenAClientSecretOnly_WhenAnEmbeddedSessionIsCreated_ThenItCarriesTheSecretAndNoUrl()
    {
        // Act
        var session = CheckoutSession.Embedded("cs_1", clientSecret: "cs_1_secret");

        // Assert
        Assert.Equal(CheckoutStyles.Embedded, session.Style);
        Assert.Equal("cs_1_secret", session.ClientSecret);
        Assert.Null(session.Url);
        Assert.Null(session.ExpiresAt);
    }

    [Fact]
    public void GivenAUrlOnly_WhenAnEmbeddedSessionIsCreated_ThenItCarriesTheUrl()
    {
        // Act
        var session = CheckoutSession.Embedded("cs_1", url: PayUrl);

        // Assert
        Assert.Equal(PayUrl, session.Url);
        Assert.Null(session.ClientSecret);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenNeitherAUrlNorAClientSecret_WhenAnEmbeddedSessionIsCreated_ThenItThrows(string? clientSecret)
    {
        Assert.Throws<ArgumentException>(() => CheckoutSession.Embedded("cs_1", url: null, clientSecret: clientSecret));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenAnEmptyId_WhenEitherSessionIsCreated_ThenItThrows(string id)
    {
        Assert.Throws<ArgumentException>(() => CheckoutSession.Hosted(id, PayUrl));
        Assert.Throws<ArgumentException>(() => CheckoutSession.Embedded(id, clientSecret: "secret"));
    }
}
