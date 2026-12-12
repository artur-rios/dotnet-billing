using System.Security.Cryptography;
using System.Text;

namespace ArturRios.Billing.Tests.References;

[Trait("Category", "Unit")]
public class ReferenceProofTests
{
    private const string Secret = "whsec_test_secret";
    private const string Reference = "account-42";

    // Computed outside .NET, with Python's hmac and hashlib, from the inputs above.
    private const string DefaultLabelProof = "e6de52ab932a695c441c15b2375dceacce52f4c140042a4a56f92af5403cbab6";
    private const string AppLabelProof = "ddaf63696996d8bc91ba519fae1529504c1da67ec7c33e11f4f91d882524df9e";
    private const string Utf8ReferenceProof = "b3fc57b2dc85c78961a4c1380507ec815f408036d8068484f6278a0265e680d8";

    private static readonly ReferenceProofOptions AppOptions = new()
    {
        Label = "heimdall/paddle/reference/v1",
        ReferenceField = "account_id",
        ProofField = "account_sig"
    };

    [Fact]
    public void GivenAReferenceAndASecret_WhenItIsSigned_ThenTheProofIsTheKnownLowercaseHexHmac()
    {
        Assert.Equal(DefaultLabelProof, ReferenceProof.Sign(Reference, Secret));
    }

    [Fact]
    public void GivenAReferenceAndASecret_WhenItIsSigned_ThenTheProofIsTheHmacOfTheReferenceUnderTheDerivedKey()
    {
        // Arrange: the derivation of FR-RF-01, computed here step by step
        var key = HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret),
            Encoding.UTF8.GetBytes("artur-rios/billing/reference-proof/v1"));
        var expected = Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(Reference)));

        // Act and Assert
        Assert.Equal(expected, ReferenceProof.Sign(Reference, Secret, ReferenceProofOptions.Default));
    }

    [Fact]
    public void GivenANonAsciiReference_WhenItIsSigned_ThenItIsSignedAsUtf8()
    {
        Assert.Equal(Utf8ReferenceProof, ReferenceProof.Sign("conta-ção-7", Secret));
    }

    [Fact]
    public void GivenTheAppsOwnLabel_WhenAReferenceIsSigned_ThenTheProofUsesThatLabel()
    {
        Assert.Equal(AppLabelProof, ReferenceProof.Sign(Reference, Secret, AppOptions));
    }

    [Theory]
    [InlineData(null, Secret)]
    [InlineData("", Secret)]
    [InlineData(Reference, null)]
    [InlineData(Reference, "")]
    public void GivenAnEmptyReferenceOrSecret_WhenItIsSigned_ThenItThrows(string? reference, string? secret)
    {
        Assert.Throws<ArgumentException>(() => ReferenceProof.Sign(reference!, secret!));
    }

    [Fact]
    public void GivenTheRightProof_WhenItIsVerified_ThenItVerifies()
    {
        Assert.True(ReferenceProof.Verifies(Reference, DefaultLabelProof, Secret));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("e6de52ab")]
    [InlineData("e6de52ab932a695c441c15b2375dceacce52f4c140042a4a56f92af5403cbab")]
    [InlineData("e6de52ab932a695c441c15b2375dceacce52f4c140042a4a56f92af5403cbab6a")]
    [InlineData("zzde52ab932a695c441c15b2375dceacce52f4c140042a4a56f92af5403cbab6")]
    [InlineData("E6DE52AB932A695C441C15B2375DCEACCE52F4C140042A4A56F92AF5403CBAB6")]
    [InlineData("f6de52ab932a695c441c15b2375dceacce52f4c140042a4a56f92af5403cbab6")]
    [InlineData(AppLabelProof)]
    public void GivenAMissingMalformedOrWrongProof_WhenItIsVerified_ThenItDoesNotVerifyAndNothingThrows(string? proof)
    {
        Assert.False(ReferenceProof.Verifies(Reference, proof, Secret));
    }

    [Theory]
    [InlineData(null, Secret)]
    [InlineData("", Secret)]
    [InlineData(Reference, null)]
    [InlineData(Reference, "")]
    [InlineData("account-43", Secret)]
    [InlineData(Reference, "whsec_other")]
    public void GivenAnEmptyOrOtherReferenceOrSecret_WhenAProofIsVerified_ThenItDoesNotVerifyAndNothingThrows(
        string? reference, string? secret)
    {
        Assert.False(ReferenceProof.Verifies(reference, DefaultLabelProof, secret!));
    }

    [Fact]
    public void GivenAReference_WhenItsFieldsAreAsked_ThenTheyAreTheReferenceAndItsProofUnderTheDefaultNames()
    {
        // Act
        var fields = ReferenceProof.Fields(Reference, Secret);

        // Assert
        Assert.Equal(2, fields.Count);
        Assert.Equal(Reference, fields["billing_reference"]);
        Assert.Equal(DefaultLabelProof, fields["billing_reference_proof"]);
    }

    [Fact]
    public void GivenTheAppsOwnFieldNames_WhenAReferencesFieldsAreAsked_ThenTheyUseThoseNames()
    {
        // Act
        var fields = ReferenceProof.Fields(Reference, Secret, AppOptions);

        // Assert
        Assert.Equal(Reference, fields["account_id"]);
        Assert.Equal(AppLabelProof, fields["account_sig"]);
    }

    [Fact]
    public void GivenMetadataWithTheFieldsAndMore_WhenTheReferenceIsReadVerified_ThenItIsReturned()
    {
        // Arrange
        var metadata = new Dictionary<string, string>(ReferenceProof.Fields(Reference, Secret)) { ["other"] = "x" };

        // Act and Assert
        Assert.Equal(Reference, ReferenceProof.ReadVerified(metadata, Secret));
    }

    [Fact]
    public void GivenAProofIssuedUnderTheAppsOwnLabelAndFields_WhenItIsReadVerified_ThenTheReferenceIsReturned()
    {
        // Arrange: metadata written before the app adopted the library
        var metadata = new Dictionary<string, string> { ["account_id"] = Reference, ["account_sig"] = AppLabelProof };

        // Act and Assert
        Assert.Equal(Reference, ReferenceProof.ReadVerified(metadata, Secret, AppOptions));
        Assert.Null(ReferenceProof.ReadVerified(metadata, Secret));
    }

    [Fact]
    public void GivenMetadataWithoutTheProof_WhenTheReferenceIsReadVerified_ThenItIsNull()
    {
        Assert.Null(ReferenceProof.ReadVerified(new Dictionary<string, string> { ["billing_reference"] = Reference },
            Secret));
    }

    [Fact]
    public void GivenMetadataWithoutTheReference_WhenItIsReadVerified_ThenItIsNull()
    {
        Assert.Null(ReferenceProof.ReadVerified(
            new Dictionary<string, string> { ["billing_reference_proof"] = DefaultLabelProof }, Secret));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-hex")]
    [InlineData(AppLabelProof)]
    public void GivenMetadataWithABadProof_WhenTheReferenceIsReadVerified_ThenItIsNull(string proof)
    {
        // Arrange: a checkout opened by someone else, naming another's reference
        var metadata = new Dictionary<string, string>
        {
            ["billing_reference"] = Reference,
            ["billing_reference_proof"] = proof
        };

        // Act and Assert
        Assert.Null(ReferenceProof.ReadVerified(metadata, Secret));
    }

    [Fact]
    public void GivenNoMetadata_WhenTheReferenceIsReadVerified_ThenItIsNull()
    {
        Assert.Null(ReferenceProof.ReadVerified(null, Secret));
    }
}
