using System.Security.Cryptography;
using System.Text;

namespace ArturRios.Billing.Tests.Webhooks;

[Trait("Category", "Unit")]
public class SignatureComparisonTests
{
    // HMAC-SHA256 of "payload" under "secret", computed with Python's hmac.
    private const string KnownHex = "b82fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42ba4";

    private static readonly byte[] Expected =
        HMACSHA256.HashData(Encoding.UTF8.GetBytes("secret"), Encoding.UTF8.GetBytes("payload"));

    [Fact]
    public void GivenEqualByteSequences_WhenTheyAreCompared_ThenTheyAreEqual()
    {
        Assert.True(SignatureComparison.FixedTimeEquals(Expected, Expected.ToArray()));
    }

    [Fact]
    public void GivenSequencesDifferingInTheLastByte_WhenTheyAreCompared_ThenTheyAreNotEqual()
    {
        // Arrange
        var other = Expected.ToArray();
        other[^1] ^= 0x01;

        // Act and Assert
        Assert.False(SignatureComparison.FixedTimeEquals(Expected, other));
    }

    [Fact]
    public void GivenSequencesOfDifferentLengths_WhenTheyAreCompared_ThenTheyAreNotEqual()
    {
        Assert.False(SignatureComparison.FixedTimeEquals(Expected, Expected.AsSpan(0, Expected.Length - 1)));
        Assert.True(SignatureComparison.FixedTimeEquals([], []));
    }

    [Theory]
    [InlineData(KnownHex)]
    [InlineData("B82FCB791ACEC57859B989B430A826488CE2E479FDF92326BD0A2E8375A42BA4")]
    public void GivenTheRightHexCandidateInAnyCase_WhenItIsCompared_ThenItMatches(string candidate)
    {
        Assert.True(SignatureComparison.FixedTimeEqualsHex(Expected, candidate));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("b82")]
    [InlineData("b82fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42ba")]
    [InlineData("zz2fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42ba4")]
    [InlineData(" 82fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42ba4")]
    [InlineData("0x2fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42ba4")]
    public void GivenANullOddLengthOrNonHexCandidate_WhenItIsCompared_ThenItDoesNotMatchAndNothingThrows(
        string? candidate)
    {
        Assert.False(SignatureComparison.FixedTimeEqualsHex(Expected, candidate));
    }

    [Theory]
    [InlineData("b82fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42ba5")]
    [InlineData("b82fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42b")]
    [InlineData("b82fcb791acec57859b989b430a826488ce2e479fdf92326bd0a2e8375a42ba400")]
    public void GivenAWrongOrDifferentLengthHexCandidate_WhenItIsCompared_ThenItDoesNotMatch(string candidate)
    {
        Assert.False(SignatureComparison.FixedTimeEqualsHex(Expected, candidate));
    }
}
