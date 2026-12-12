using System.Security.Cryptography;
using System.Text;

namespace ArturRios.Billing;

/// <summary>
/// Signs the app's reference into a checkout's metadata, and reads it back from an event only when its proof
/// verifies, so a checkout opened by someone else is never credited to another reference. The proof is the
/// lowercase hexadecimal HMAC-SHA256 of the UTF-8 reference, keyed by the HMAC-SHA256 of the UTF-8 label under the
/// UTF-8 webhook secret; no extra secret is needed.
/// </summary>
public static class ReferenceProof
{
    /// <summary>Computes a reference's proof.</summary>
    /// <param name="reference">The app's reference.</param>
    /// <param name="webhookSecret">The provider's webhook secret.</param>
    /// <param name="options">The label to use; <see cref="ReferenceProofOptions.Default"/> when null.</param>
    /// <returns>The proof, 64 lowercase hexadecimal characters.</returns>
    /// <exception cref="ArgumentException"><paramref name="reference"/> or <paramref name="webhookSecret"/> is empty.</exception>
    public static string Sign(string reference, string webhookSecret, ReferenceProofOptions? options = null)
    {
        if (string.IsNullOrEmpty(reference))
        {
            throw new ArgumentException("A reference to sign must not be empty.", nameof(reference));
        }

        if (string.IsNullOrEmpty(webhookSecret))
        {
            throw new ArgumentException("The webhook secret must not be empty.", nameof(webhookSecret));
        }

        var label = (options ?? ReferenceProofOptions.Default).Label;
        var key = HMACSHA256.HashData(Encoding.UTF8.GetBytes(webhookSecret), Encoding.UTF8.GetBytes(label));
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(reference)));
    }

    /// <summary>
    /// Whether <paramref name="proof"/> is the proof <see cref="Sign"/> computes, compared in constant time. Never
    /// throws: a null, empty, wrong-length, non-hexadecimal or wrong proof, or an empty reference or secret, does not
    /// verify.
    /// </summary>
    /// <param name="reference">The reference the proof claims.</param>
    /// <param name="proof">The proof to check.</param>
    /// <param name="webhookSecret">The provider's webhook secret.</param>
    /// <param name="options">The label to use; <see cref="ReferenceProofOptions.Default"/> when null.</param>
    /// <returns>True only when the proof verifies.</returns>
    public static bool Verifies(string? reference, string? proof, string webhookSecret,
        ReferenceProofOptions? options = null)
    {
        if (string.IsNullOrEmpty(reference) || string.IsNullOrEmpty(proof) || string.IsNullOrEmpty(webhookSecret))
        {
            return false;
        }

        var expected = Encoding.UTF8.GetBytes(Sign(reference, webhookSecret, options));
        var given = Encoding.UTF8.GetBytes(proof);
        return CryptographicOperations.FixedTimeEquals(expected, given);
    }

    /// <summary>The two metadata entries a provider package puts on a checkout: the reference and its proof.</summary>
    /// <param name="reference">The app's reference.</param>
    /// <param name="webhookSecret">The provider's webhook secret.</param>
    /// <param name="options">The label and field names; <see cref="ReferenceProofOptions.Default"/> when null.</param>
    /// <returns>The reference under the reference field, and its proof under the proof field.</returns>
    /// <exception cref="ArgumentException"><paramref name="reference"/> or <paramref name="webhookSecret"/> is empty.</exception>
    public static IReadOnlyDictionary<string, string> Fields(string reference, string webhookSecret,
        ReferenceProofOptions? options = null)
    {
        var resolved = options ?? ReferenceProofOptions.Default;
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [resolved.ReferenceField] = reference,
            [resolved.ProofField] = Sign(reference, webhookSecret, resolved)
        };
    }

    /// <summary>
    /// Reads the reference from an event's metadata, only when the proof beside it verifies. Never throws for
    /// anything in the metadata.
    /// </summary>
    /// <param name="metadata">The metadata the provider returned; null when it sent none.</param>
    /// <param name="webhookSecret">The provider's webhook secret.</param>
    /// <param name="options">The label and field names; <see cref="ReferenceProofOptions.Default"/> when null.</param>
    /// <returns>The verified reference, or null when either field is missing or the proof does not verify.</returns>
    public static string? ReadVerified(IReadOnlyDictionary<string, string>? metadata, string webhookSecret,
        ReferenceProofOptions? options = null)
    {
        var resolved = options ?? ReferenceProofOptions.Default;
        if (metadata is null ||
            !metadata.TryGetValue(resolved.ReferenceField, out var reference) ||
            !metadata.TryGetValue(resolved.ProofField, out var proof))
        {
            return null;
        }

        return Verifies(reference, proof, webhookSecret, resolved) ? reference : null;
    }
}
