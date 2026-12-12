namespace ArturRios.Billing.Tests.Webhooks;

[Trait("Category", "Unit")]
public class WebhookHeadersTests
{
    [Fact]
    public void GivenHeaders_WhenTheDictionaryIsBuilt_ThenNamesMatchInAnyCase()
    {
        // Act
        var headers = WebhookHeaders.From([KeyValuePair.Create("Paddle-Signature", "ts=1;h1=abc")]);

        // Assert
        Assert.Equal("ts=1;h1=abc", headers["paddle-signature"]);
        Assert.Equal("ts=1;h1=abc", headers["PADDLE-SIGNATURE"]);
        Assert.True(headers.ContainsKey("Paddle-signature"));
    }

    [Fact]
    public void GivenANameTwiceInAnyCase_WhenTheDictionaryIsBuilt_ThenTheFirstValueIsKept()
    {
        // Act
        var headers = WebhookHeaders.From([
            KeyValuePair.Create("Stripe-Signature", "first"), KeyValuePair.Create("stripe-signature", "second")
        ]);

        // Assert
        Assert.Single(headers);
        Assert.Equal("first", headers["Stripe-Signature"]);
    }

    [Fact]
    public void GivenTheSourceChangesAfterward_WhenTheDictionaryIsRead_ThenItIsUnchanged()
    {
        // Arrange
        var source = new List<KeyValuePair<string, string>> { KeyValuePair.Create("A", "1") };
        var headers = WebhookHeaders.From(source);

        // Act
        source.Add(KeyValuePair.Create("B", "2"));

        // Assert
        Assert.Single(headers);
        Assert.IsNotType<Dictionary<string, string>>(headers);
    }

    [Fact]
    public void GivenMultiValueHeaders_WhenTheDictionaryIsBuilt_ThenValuesAreJoinedAndTheFirstNameIsKept()
    {
        // Act
        var headers = WebhookHeaders.From<IEnumerable<string>>([
            KeyValuePair.Create<string, IEnumerable<string>>("Webhook-Signature", ["v1,abc", "v1,def"]),
            KeyValuePair.Create<string, IEnumerable<string>>("webhook-signature", ["v1,zzz"]),
            KeyValuePair.Create<string, IEnumerable<string>>("Webhook-Id", ["msg_1"])
        ]);

        // Assert
        Assert.Equal(2, headers.Count);
        Assert.Equal("v1,abc,v1,def", headers["WEBHOOK-SIGNATURE"]);
        Assert.Equal("msg_1", headers["webhook-id"]);
    }

    [Fact]
    public void GivenNoHeaders_WhenTheDictionaryIsBuilt_ThenItIsEmpty()
    {
        Assert.Empty(WebhookHeaders.From(Array.Empty<KeyValuePair<string, string>>()));
    }

    [Fact]
    public void GivenANullSource_WhenTheDictionaryIsBuilt_ThenItThrows()
    {
        Assert.Throws<ArgumentNullException>(() => WebhookHeaders.From((IEnumerable<KeyValuePair<string, string>>)null!));
        Assert.Throws<ArgumentNullException>(() =>
            WebhookHeaders.From((IEnumerable<KeyValuePair<string, IEnumerable<string>>>)null!));
    }
}
