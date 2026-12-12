namespace ArturRios.Billing.Tests.Settings;

[Trait("Category", "Unit")]
public class PrefixedSettingsTests
{
    private const string Secret = "pdl_live_SECRET_9f8e7d";

    private static Func<string, string?> Reader(params (string Name, string? Value)[] settings)
    {
        var values = settings.ToDictionary(setting => setting.Name, setting => setting.Value);
        return name => values.GetValueOrDefault(name);
    }

    [Fact]
    public void GivenASettingUnderThePrefix_WhenItIsReadAsRequired_ThenItsTrimmedValueIsReturned()
    {
        // Arrange
        var settings = new PrefixedSettings(Reader(("FORTUNA_PADDLE_API_KEY", "  " + Secret + "\n")), "FORTUNA");

        // Act
        var value = settings.Required("PADDLE_API_KEY");

        // Assert
        Assert.Equal(Secret, value);
    }

    [Fact]
    public void GivenTheSameNameWithoutThePrefix_WhenItIsReadAsRequired_ThenItIsNotFound()
    {
        // Arrange
        var settings = new PrefixedSettings(Reader(("PADDLE_API_KEY", Secret)), "FORTUNA");

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => settings.Required("PADDLE_API_KEY"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GivenAMissingOrBlankSetting_WhenItIsReadAsRequired_ThenTheStartUpFailureNamesTheFullSetting(
        string? value)
    {
        // Arrange
        var settings = new PrefixedSettings(Reader(("FORTUNA_PADDLE_API_KEY", value)), "FORTUNA");

        // Act
        var failure = Assert.Throws<InvalidOperationException>(() => settings.Required("PADDLE_API_KEY"));

        // Assert
        Assert.Contains("FORTUNA_PADDLE_API_KEY", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenASettingUnderThePrefix_WhenItIsReadAsOptional_ThenItsTrimmedValueIsReturned()
    {
        // Arrange
        var settings = new PrefixedSettings(Reader(("FORTUNA_PADDLE_PLANS", " pro:pri_1:pri_2 ")), "FORTUNA");

        // Act and Assert
        Assert.Equal("pro:pri_1:pri_2", settings.Optional("PADDLE_PLANS"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    public void GivenAMissingOrBlankSetting_WhenItIsReadAsOptional_ThenItIsNull(string? value)
    {
        // Arrange
        var settings = new PrefixedSettings(Reader(("FORTUNA_PADDLE_COUPONS", value)), "FORTUNA");

        // Act and Assert
        Assert.Null(settings.Optional("PADDLE_COUPONS"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenABlankPrefix_WhenTheSettingsAreCreated_ThenItThrows(string? prefix)
    {
        Assert.Throws<ArgumentException>(() => new PrefixedSettings(Reader(), prefix!));
    }

    [Fact]
    public void GivenNoReadFunction_WhenTheSettingsAreCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentNullException>(() => new PrefixedSettings(null!, "FORTUNA"));
    }

    [Fact]
    public void GivenAMalformedSetting_WhenItIsReportedInvalid_ThenTheFailureNamesTheSettingAndTheFormButNotTheValue()
    {
        // Arrange
        var settings = new PrefixedSettings(Reader(("FORTUNA_PADDLE_API_KEY", Secret)), "FORTUNA");
        _ = settings.Required("PADDLE_API_KEY");

        // Act
        var failure = settings.Invalid("PADDLE_API_KEY", "a live key starting with pdl_live_ for the live environment");

        // Assert
        Assert.IsType<InvalidOperationException>(failure);
        Assert.Contains("FORTUNA_PADDLE_API_KEY", failure.Message, StringComparison.Ordinal);
        Assert.Contains("a live key starting with pdl_live_ for the live environment", failure.Message,
            StringComparison.Ordinal);
        Assert.DoesNotContain(Secret, failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenARequiredSettingThatIsMissing_WhenItFails_ThenTheMessageHoldsNoOtherSettingsValue()
    {
        // Arrange
        var settings = new PrefixedSettings(
            Reader(("FORTUNA_PADDLE_API_KEY", Secret), ("FORTUNA_PADDLE_WEBHOOK_SECRET", null)), "FORTUNA");

        // Act
        var failure = Assert.Throws<InvalidOperationException>(() => settings.Required("PADDLE_WEBHOOK_SECRET"));

        // Assert
        Assert.Contains("FORTUNA_PADDLE_WEBHOOK_SECRET", failure.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(Secret, failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenAPrefixAndAName_WhenTheFullNameIsAsked_ThenItIsJoinedWithAnUnderscore()
    {
        Assert.Equal("FORTUNA_PADDLE_API_KEY", new PrefixedSettings(Reader(), "FORTUNA").FullName("PADDLE_API_KEY"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenABlankName_WhenASettingIsRead_ThenItThrows(string? name)
    {
        // Arrange
        var settings = new PrefixedSettings(Reader(), "FORTUNA");

        // Act and Assert
        Assert.Throws<ArgumentException>(() => settings.Required(name!));
        Assert.Throws<ArgumentException>(() => settings.Optional(name!));
        Assert.Throws<ArgumentException>(() => settings.Invalid(name!, "anything"));
    }
}
