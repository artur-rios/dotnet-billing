namespace ArturRios.Billing.Tests.References;

[Trait("Category", "Unit")]
public class ReferenceProofOptionsTests
{
    [Fact]
    public void GivenNoValue_WhenTheOptionsAreCreated_ThenTheyHoldTheLibrarysDefaults()
    {
        // Act
        var options = new ReferenceProofOptions();

        // Assert
        Assert.Equal("artur-rios/billing/reference-proof/v1", options.Label);
        Assert.Equal("billing_reference", options.ReferenceField);
        Assert.Equal("billing_reference_proof", options.ProofField);
        Assert.Equal(options, ReferenceProofOptions.Default);
    }

    [Fact]
    public void GivenTheAppsOwnValues_WhenTheOptionsAreCreated_ThenTheyHoldThem()
    {
        // Act
        var options = new ReferenceProofOptions { Label = "app/v1", ReferenceField = "ref", ProofField = "sig" };

        // Assert
        Assert.Equal("app/v1", options.Label);
        Assert.Equal("ref", options.ReferenceField);
        Assert.Equal("sig", options.ProofField);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenABlankValue_WhenAnOptionIsSet_ThenItThrows(string? value)
    {
        Assert.Throws<ArgumentException>(() => new ReferenceProofOptions { Label = value! });
        Assert.Throws<ArgumentException>(() => new ReferenceProofOptions { ReferenceField = value! });
        Assert.Throws<ArgumentException>(() => new ReferenceProofOptions { ProofField = value! });
    }

    [Fact]
    public void GivenTheSameNameForBothFields_WhenTheOptionsAreCreated_ThenItThrows()
    {
        Assert.Throws<ArgumentException>(() => new ReferenceProofOptions { ReferenceField = "ref", ProofField = "ref" });
    }
}
