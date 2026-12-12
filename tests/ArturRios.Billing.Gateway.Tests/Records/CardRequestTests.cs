using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class CardRequestTests
{
    [Fact]
    public void GivenAReturningCustomer_WhenAnEntryRequestIsCreated_ThenItCarriesTheCustomerToken()
    {
        // Act
        var request = Entry() with { CustomerToken = "cus_1" };

        // Assert
        Assert.Equal("cus_1", request.CustomerToken);
        Assert.Null(GatewayRequestValidator.Validate(request, Currencies));
    }

    [Fact]
    public void GivenAReturningCustomer_WhenAConfirmationRequestIsCreated_ThenItCarriesTheCustomerToken()
    {
        // Act
        var request = Confirmation() with { CustomerToken = "cus_1" };

        // Assert
        Assert.Equal("cus_1", request.CustomerToken);
        Assert.Null(GatewayRequestValidator.Validate(request, Currencies));
    }

    [Fact]
    public void GivenANewCustomer_WhenTheRequestsAreCreated_ThenTheyHaveNoCustomerToken()
    {
        // Act & Assert
        Assert.Null(Entry().CustomerToken);
        Assert.Null(Confirmation().CustomerToken);
    }
}
