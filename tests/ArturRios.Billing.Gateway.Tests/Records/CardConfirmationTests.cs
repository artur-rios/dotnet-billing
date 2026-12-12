using static ArturRios.Billing.Gateway.Tests.Records.GatewayFixtures;

namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class CardConfirmationTests
{
    [Fact]
    public void GivenTheCardEntryModes_WhenTheirValuesAreListed_ThenTheyAreExactlyPayPayAndSaveAndSave()
    {
        // Act & Assert
        Assert.Equal(["Pay", "PayAndSave", "Save"], Enum.GetNames<CardEntryModes>());
    }

    [Fact]
    public void GivenAPayment_WhenACompletePayConfirmationIsCreated_ThenItCarriesThePaymentAndNoMethod()
    {
        // Act
        var confirmation = CardConfirmation.Complete("pi_1", CardEntryModes.Pay, Payment(), null);

        // Assert
        Assert.Equal("pi_1", confirmation.ConfirmationId);
        Assert.Equal(Payment(), confirmation.Payment);
        Assert.Null(confirmation.Method);
    }

    [Fact]
    public void GivenAPaymentAndAMethod_WhenACompletePayAndSaveConfirmationIsCreated_ThenItCarriesBoth()
    {
        // Act
        var confirmation = CardConfirmation.Complete("pi_1", CardEntryModes.PayAndSave, Payment(), Method());

        // Assert
        Assert.Equal(Payment(), confirmation.Payment);
        Assert.Equal(Method(), confirmation.Method);
    }

    [Fact]
    public void GivenAMethod_WhenACompleteSaveConfirmationIsCreated_ThenItCarriesTheMethodAndNoPayment()
    {
        // Act
        var confirmation = CardConfirmation.Complete("seti_1", CardEntryModes.Save, null, Method());

        // Assert
        Assert.Equal("seti_1", confirmation.ConfirmationId);
        Assert.Null(confirmation.Payment);
        Assert.Equal(Method(), confirmation.Method);
    }

    public static TheoryData<CardEntryModes, bool, bool> BrokenCompletions => new()
    {
        { CardEntryModes.Pay, false, false },
        { CardEntryModes.Pay, true, true },
        { CardEntryModes.Pay, false, true },
        { CardEntryModes.PayAndSave, true, false },
        { CardEntryModes.PayAndSave, false, true },
        { CardEntryModes.PayAndSave, false, false },
        { CardEntryModes.Save, true, true },
        { CardEntryModes.Save, false, false },
        { CardEntryModes.Save, true, false }
    };

    [Theory]
    [MemberData(nameof(BrokenCompletions))]
    public void GivenWhatTheModeDoesNotProduce_WhenACompleteConfirmationIsCreated_ThenItThrows(CardEntryModes mode,
        bool withPayment, bool withMethod)
    {
        // Arrange
        var payment = withPayment ? Payment() : null;
        var method = withMethod ? Method() : null;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => CardConfirmation.Complete("pi_1", mode, payment, method));
    }

    [Fact]
    public void GivenAnUndefinedMode_WhenACompleteConfirmationIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CardConfirmation.Complete("pi_1", (CardEntryModes)99, Payment(), null));
    }

    [Fact]
    public void GivenAPaymentWaitingForTheCustomer_WhenAPendingConfirmationIsCreated_ThenItHasNoMethod()
    {
        // Act
        var confirmation = CardConfirmation.Pending("pi_1", Payment(GatewayPaymentStates.NeedsCustomer));

        // Assert
        Assert.Equal("pi_1", confirmation.ConfirmationId);
        Assert.Equal(GatewayPaymentStates.NeedsCustomer, confirmation.Payment!.State);
        Assert.Null(confirmation.Method);
    }

    [Fact]
    public void GivenNoPayment_WhenAPendingConfirmationIsCreated_ThenItHoldsOnlyItsId()
    {
        // Act
        var confirmation = CardConfirmation.Pending("seti_1");

        // Assert
        Assert.Equal("seti_1", confirmation.ConfirmationId);
        Assert.Null(confirmation.Payment);
        Assert.Null(confirmation.Method);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenAnEmptyConfirmationId_WhenAConfirmationIsCreated_ThenItThrows(string? confirmationId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => CardConfirmation.Pending(confirmationId!));
        Assert.Throws<ArgumentException>(() =>
            CardConfirmation.Complete(confirmationId!, CardEntryModes.Pay, Payment(), null));
    }
}
