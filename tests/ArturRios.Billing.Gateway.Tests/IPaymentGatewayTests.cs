using System.Reflection;

namespace ArturRios.Billing.Gateway.Tests;

[Trait("Category", "Unit")]
public class IPaymentGatewayTests
{
    private static string Describe(MethodInfo method) =>
        $"{method.ReturnType} {method.Name}({string.Join(", ", method.GetParameters().Select(p => p.ParameterType))})";

    private static IEnumerable<string> Methods(Type type) =>
        type.GetMethods().Where(method => !method.IsSpecialName).Select(Describe).Order();

    private static IEnumerable<string> Properties(Type type) =>
        type.GetProperties().Select(p => $"{p.PropertyType} {p.Name}").Order();

    [Fact]
    public void GivenTheGatewayContract_WhenItsMembersAreListed_ThenTheyAreTheCompanyCurrenciesAndCalls()
    {
        // Act
        var methods = Methods(typeof(IPaymentGateway));
        var properties = Properties(typeof(IPaymentGateway));

        // Assert
        Assert.Equal(
            new[]
            {
                $"{typeof(IReadOnlySet<string>)} Currencies",
                $"{typeof(string)} Company"
            }.Order(),
            properties);
        Assert.Equal(
            new[]
            {
                $"{typeof(Task<GatewayResult<bool>>)} CheckCredentialsAsync({typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<GatewayPayment>>)} ChargeSavedMethodAsync({typeof(SavedMethodCharge)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<GatewayRefund>>)} RefundAsync({typeof(RefundRequest)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<GatewayPayment>>)} GetPaymentAsync({typeof(string)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<GatewayPayment>>)} FindPaymentAsync({typeof(string)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<SavedMethod>>)} GetSavedMethodAsync({typeof(string)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<bool>>)} RemoveSavedMethodAsync({typeof(string)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<NotificationResult>)} ReadNotificationAsync({typeof(GatewayNotification)}, " +
                $"{typeof(DateTimeOffset)}, {typeof(CancellationToken)})"
            }.Order(),
            methods);
    }

    [Fact]
    public void GivenTheCardContract_WhenItsMembersAreListed_ThenItExtendsTheGatewayWithTheThreeCardCalls()
    {
        // Act
        var methods = Methods(typeof(ICardGateway));

        // Assert
        Assert.Equal([typeof(IPaymentGateway)], typeof(ICardGateway).GetInterfaces());
        Assert.Empty(Properties(typeof(ICardGateway)));
        Assert.Equal(
            new[]
            {
                $"{typeof(Task<GatewayResult<CardEntry>>)} PrepareCardEntryAsync({typeof(CardEntryRequest)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<CardConfirmation>>)} ConfirmCardAsync({typeof(CardConfirmationRequest)}, " +
                $"{typeof(CancellationToken)})",
                $"{typeof(Task<GatewayResult<CardConfirmation>>)} GetCardConfirmationAsync({typeof(string)}, " +
                $"{typeof(CancellationToken)})"
            }.Order(),
            methods);
    }

    [Fact]
    public void GivenThePixContract_WhenItsMembersAreListed_ThenItExtendsTheGatewayWithStartPixPayment()
    {
        // Act
        var methods = Methods(typeof(IPixGateway));

        // Assert
        Assert.Equal([typeof(IPaymentGateway)], typeof(IPixGateway).GetInterfaces());
        Assert.Empty(Properties(typeof(IPixGateway)));
        Assert.Equal(
            [
                $"{typeof(Task<GatewayResult<PixCharge>>)} StartPixPaymentAsync({typeof(PixChargeRequest)}, " +
                $"{typeof(CancellationToken)})"
            ],
            methods);
    }

    [Fact]
    public void GivenTheFactoryContract_WhenItsMembersAreListed_ThenTheyAreTheCompanyFieldsAndCreate()
    {
        // Act
        var methods = Methods(typeof(IPaymentGatewayFactory));
        var properties = Properties(typeof(IPaymentGatewayFactory));

        // Assert
        Assert.Equal(
            new[]
            {
                $"{typeof(IReadOnlyList<GatewayCredentialField>)} CredentialFields",
                $"{typeof(string)} Company"
            }.Order(),
            properties);
        Assert.Equal(
            [$"{typeof(GatewayResult<IPaymentGateway>)} Create({typeof(IReadOnlyDictionary<string, string>)})"],
            methods);
    }
}
