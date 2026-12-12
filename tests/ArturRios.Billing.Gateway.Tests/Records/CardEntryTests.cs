namespace ArturRios.Billing.Gateway.Tests.Records;

[Trait("Category", "Unit")]
public class CardEntryTests
{
    [Fact]
    public void GivenClientData_WhenAnEntryIsCreated_ThenItKeepsACopy()
    {
        // Arrange
        var data = new Dictionary<string, string> { ["amount"] = "1990", ["currency"] = "brl" };

        // Act
        var entry = new CardEntry { Company = "stripe", ClientKey = "pk_test_1", ClientData = data };
        data["amount"] = "1";

        // Assert
        Assert.Equal("stripe", entry.Company);
        Assert.Equal("pk_test_1", entry.ClientKey);
        Assert.Equal("1990", entry.ClientData["amount"]);
        Assert.Equal(2, entry.ClientData.Count);
    }

    [Fact]
    public void GivenNoClientData_WhenAnEntryIsCreated_ThenItsClientDataIsEmpty()
    {
        // Act
        var entry = new CardEntry { Company = "stripe", ClientKey = "pk_test_1" };

        // Assert
        Assert.Empty(entry.ClientData);
    }

    [Fact]
    public void GivenNullClientData_WhenAnEntryIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new CardEntry { Company = "stripe", ClientKey = "pk_test_1", ClientData = null! });
    }

    [Fact]
    public void GivenAnEmptyCompany_WhenAnEntryIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CardEntry { Company = "", ClientKey = "pk_test_1" });
    }

    [Fact]
    public void GivenAnEmptyClientKey_WhenAnEntryIsCreated_ThenItThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CardEntry { Company = "stripe", ClientKey = " " });
    }
}
