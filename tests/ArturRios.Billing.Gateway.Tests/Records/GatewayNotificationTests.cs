namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class GatewayNotificationTests
{
    [Fact]
    public void GivenHeadersInAnyCase_WhenANotificationIsCreated_ThenTheyMatchCaseInsensitively()
    {
        // Arrange
        var headers = new Dictionary<string, string> { ["Stripe-Signature"] = "t=1,v1=abc" };

        // Act
        var notification = new GatewayNotification { Headers = headers, Body = "{}" };

        // Assert
        Assert.Equal("t=1,v1=abc", notification.Headers["stripe-signature"]);
        Assert.Equal("{}", notification.Body);
    }

    [Fact]
    public void GivenHeaders_WhenTheSourceChangesAfterwards_ThenTheNotificationKeepsItsCopy()
    {
        // Arrange
        var headers = new Dictionary<string, string> { ["Stripe-Signature"] = "t=1,v1=abc" };

        // Act
        var notification = new GatewayNotification { Headers = headers, Body = "{}" };
        headers["Stripe-Signature"] = "forged";

        // Assert
        Assert.Equal("t=1,v1=abc", notification.Headers["Stripe-Signature"]);
    }

    [Fact]
    public void GivenAnEmptyBody_WhenANotificationIsCreated_ThenItIsKeptForTheGatewayToRefuse()
    {
        // Act
        var notification = new GatewayNotification { Headers = new Dictionary<string, string>(), Body = "" };

        // Assert
        Assert.Equal("", notification.Body);
        Assert.Empty(notification.Headers);
    }

    [Fact]
    public void GivenANullBody_WhenANotificationIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new GatewayNotification { Headers = new Dictionary<string, string>(), Body = null! });
    }

    [Fact]
    public void GivenNullHeaders_WhenANotificationIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new GatewayNotification { Headers = null!, Body = "{}" });
    }
}
