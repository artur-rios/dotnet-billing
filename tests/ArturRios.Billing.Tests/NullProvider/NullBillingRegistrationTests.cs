using Microsoft.Extensions.DependencyInjection;

namespace ArturRios.Billing.Tests.NullProvider;

[Trait("Category", "Unit")]
public class NullBillingRegistrationTests
{
    [Fact]
    public void GivenAnAppWithNoSettings_WhenItAddsNullBilling_ThenTheProviderIsTheNullOneAsASingleton()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var returned = services.AddNullBilling();

        // Assert
        Assert.Same(services, returned);
        var descriptor = Assert.Single(services);
        Assert.Equal(typeof(IBillingProvider), descriptor.ServiceType);
        Assert.Equal(typeof(NullBillingProvider), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
    }

    [Fact]
    public void GivenNoServiceCollection_WhenNullBillingIsAdded_ThenItThrows()
    {
        Assert.Throws<ArgumentNullException>(() => NullBillingRegistration.AddNullBilling(null!));
    }
}
