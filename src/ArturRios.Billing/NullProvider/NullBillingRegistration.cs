using Microsoft.Extensions.DependencyInjection;

namespace ArturRios.Billing;

/// <summary>Registers billing off in an app's services.</summary>
public static class NullBillingRegistration
{
    /// <summary>
    /// Registers <see cref="NullBillingProvider"/> as the <see cref="IBillingProvider"/> service, as a singleton. It
    /// needs no setting.
    /// </summary>
    /// <param name="services">The app's services.</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="services"/> is null.</exception>
    public static IServiceCollection AddNullBilling(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.AddSingleton<IBillingProvider, NullBillingProvider>();
    }
}
