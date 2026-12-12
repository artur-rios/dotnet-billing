using System.Security.Cryptography;

namespace ArturRios.Billing;

/// <summary>Compares webhook signatures in constant time, so a forger learns nothing from how long a check takes.</summary>
public static class SignatureComparison
{
    /// <summary>
    /// Compares two byte sequences in time that does not depend on where they differ; sequences of different
    /// lengths are not equal.
    /// </summary>
    /// <param name="expected">The signature computed from the request.</param>
    /// <param name="candidate">The signature the request carries.</param>
    /// <returns>True when the sequences are equal.</returns>
    public static bool FixedTimeEquals(ReadOnlySpan<byte> expected, ReadOnlySpan<byte> candidate) =>
        CryptographicOperations.FixedTimeEquals(expected, candidate);

    /// <summary>
    /// Compares expected bytes with a hexadecimal candidate, in either case, in constant time. Never throws: a null,
    /// odd-length or non-hexadecimal candidate does not match.
    /// </summary>
    /// <param name="expected">The signature computed from the request.</param>
    /// <param name="candidateHex">The hexadecimal signature the request carries.</param>
    /// <returns>True when the candidate decodes to <paramref name="expected"/>.</returns>
    public static bool FixedTimeEqualsHex(ReadOnlySpan<byte> expected, string? candidateHex)
    {
        if (candidateHex is null || candidateHex.Length % 2 != 0 || !candidateHex.All(char.IsAsciiHexDigit))
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(expected, Convert.FromHexString(candidateHex));
    }
}
