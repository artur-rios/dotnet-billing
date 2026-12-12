using System.Reflection;

namespace ArturRios.Billing.Tests;

[Trait("Category", "Unit")]
public class IBillingProviderTests
{
    private static string Describe(MethodInfo method) =>
        $"{method.ReturnType} {method.Name}({string.Join(", ", method.GetParameters().Select(p => p.ParameterType))})";

    [Fact]
    public void GivenTheProviderContract_WhenItsMembersAreListed_ThenTheyAreExactlyTheTenCallsAndTheName()
    {
        // Act
        var methods = typeof(IBillingProvider).GetMethods().Where(method => !method.IsSpecialName).Select(Describe)
            .Order();
        var properties = typeof(IBillingProvider).GetProperties().Select(p => $"{p.PropertyType} {p.Name}");

        // Assert
        Assert.Equal(["System.String Name"], properties);
        Assert.Equal(
            new[]
            {
                Expected<CheckoutSession>("CreateCheckoutAsync", typeof(CheckoutRequest), typeof(string),
                    typeof(CancellationToken)),
                Expected<CheckoutStatus>("GetCheckoutStateAsync", typeof(string), typeof(CancellationToken)),
                Expected<CheckoutCancellation>("CancelCheckoutAsync", typeof(string), typeof(string),
                    typeof(CancellationToken)),
                Expected<bool>("ChangePlanAsync", typeof(string), typeof(string), typeof(BillingCycles), typeof(string),
                    typeof(CancellationToken)),
                Expected<bool>("ChangeQuantityAsync", typeof(string), typeof(int), typeof(string),
                    typeof(CancellationToken)),
                Expected<bool>("CancelSubscriptionAsync", typeof(string), typeof(SubscriptionCancellationTimings),
                    typeof(string), typeof(CancellationToken)),
                Expected<SubscriptionCancellationStates>("GetSubscriptionStateAsync", typeof(string),
                    typeof(CancellationToken)),
                Expected<Uri>("CreatePortalSessionAsync", typeof(string), typeof(string), typeof(CancellationToken)),
                Expected<IReadOnlyList<Price>>("GetPricesAsync", typeof(CancellationToken)),
                $"{typeof(WebhookReading)} ReadWebhook({typeof(IReadOnlyDictionary<string, string>)}, " +
                $"{typeof(string)}, {typeof(DateTimeOffset)})"
            }.Order(),
            methods);
    }

    private static string Expected<T>(string name, params Type[] parameters) =>
        $"{typeof(Task<BillingResult<T>>)} {name}({string.Join(", ", parameters.Select(p => p.ToString()))})";
}
