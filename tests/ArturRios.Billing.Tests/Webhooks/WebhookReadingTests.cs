using System.Reflection;

namespace ArturRios.Billing.Tests.Webhooks;

[Trait("Category", "Unit")]
public class WebhookReadingTests
{
    [Fact]
    public void GivenAnAuthenticEvent_WhenItIsRead_ThenTheEventReadingCarriesIt()
    {
        // Arrange
        var billingEvent = new BillingProviderEvent("evt_1", "invoice.paid", DateTimeOffset.UnixEpoch);

        // Act
        WebhookReading reading = new WebhookReading.Event(billingEvent);

        // Assert
        var eventReading = Assert.IsType<WebhookReading.Event>(reading);
        Assert.Same(billingEvent, eventReading.BillingEvent);
    }

    [Fact]
    public void GivenNoEvent_WhenAnEventReadingIsCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new WebhookReading.Event(null!));
    }

    [Fact]
    public void GivenTheReadingHierarchy_WhenItsCasesAreListed_ThenTheyAreExactlyInvalidUnreadableAndEvent()
    {
        // Act
        var cases = typeof(WebhookReading).Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(WebhookReading)))
            .Select(type => type.Name)
            .Order();

        // Assert
        Assert.Equal(["Event", "Invalid", "Unreadable"], cases);
        Assert.All(typeof(WebhookReading).GetNestedTypes(), type => Assert.True(type.IsSealed));
    }

    [Fact]
    public void GivenTheReadingBase_WhenItsConstructorsAreListed_ThenNoneCanBeReachedOutsideTheLibrary()
    {
        // Act
        var constructors = typeof(WebhookReading).GetConstructors(BindingFlags.Instance | BindingFlags.Public |
                                                                    BindingFlags.NonPublic);

        // Assert
        Assert.All(constructors, constructor => Assert.True(constructor.IsPrivate || constructor.IsAssembly));
    }

    [Fact]
    public void GivenTheParameterlessCases_WhenTheyAreRead_ThenEachIsOneSharedInstance()
    {
        Assert.Same(WebhookReading.Invalid.Instance, WebhookReading.Invalid.Instance);
        Assert.Same(WebhookReading.Unreadable.Instance, WebhookReading.Unreadable.Instance);
    }
}
