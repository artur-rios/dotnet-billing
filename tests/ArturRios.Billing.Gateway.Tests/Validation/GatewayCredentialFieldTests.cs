namespace ArturRios.Billing.Gateway.Tests.Validation;

[Trait("Category", "Unit")]
public class GatewayCredentialFieldTests
{
    [Fact]
    public void GivenANameALabelAndSecrecy_WhenAFieldIsCreated_ThenItCarriesThem()
    {
        // Act
        var field = new GatewayCredentialField("secret_key", "Secret key", true);

        // Assert
        Assert.Equal("secret_key", field.Name);
        Assert.Equal("Secret key", field.Label);
        Assert.True(field.IsSecret);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GivenAnEmptyName_WhenAFieldIsCreated_ThenItThrows(string? name)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new GatewayCredentialField(name!, "Secret key", true));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GivenAnEmptyLabel_WhenAFieldIsCreated_ThenItThrows(string? label)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new GatewayCredentialField("secret_key", label!, true));
    }

    [Fact]
    public void GivenTheCredentialsCode_WhenRead_ThenItIsTheLibraryCode()
    {
        // Act & Assert
        Assert.Equal("billing.credentials_invalid", GatewayErrorCodes.CredentialsInvalid);
    }
}
