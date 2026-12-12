namespace ArturRios.Billing;

/// <summary>
/// How a reference's proof is made and where it travels in a checkout's metadata. The defaults suit a new app; an
/// app that issued proofs before adopting the library sets its own label and field names, so those proofs stay
/// valid.
/// </summary>
public sealed record ReferenceProofOptions
{
    /// <summary>The library's own versioned label.</summary>
    public const string DefaultLabel = "artur-rios/billing/reference-proof/v1";

    /// <summary>The default metadata field of the reference.</summary>
    public const string DefaultReferenceField = "billing_reference";

    /// <summary>The default metadata field of the proof.</summary>
    public const string DefaultProofField = "billing_reference_proof";

    /// <summary>The options with every default.</summary>
    public static ReferenceProofOptions Default { get; } = new();

    /// <summary>The label the proof's key is derived from, with the webhook secret.</summary>
    /// <exception cref="ArgumentException">The value is null, empty or white space.</exception>
    public string Label { get; init => field = Guard.NotBlank(value, nameof(Label)); } = DefaultLabel;

    /// <summary>The metadata field that carries the reference.</summary>
    /// <exception cref="ArgumentException">
    /// The value is null, empty or white space, or the same as <see cref="ProofField"/>.
    /// </exception>
    public string ReferenceField
    {
        get;
        init => field = Distinct(Guard.NotBlank(value, nameof(ReferenceField)), ProofField, nameof(ReferenceField));
    } = DefaultReferenceField;

    /// <summary>The metadata field that carries the proof.</summary>
    /// <exception cref="ArgumentException">
    /// The value is null, empty or white space, or the same as <see cref="ReferenceField"/>.
    /// </exception>
    public string ProofField
    {
        get;
        init => field = Distinct(Guard.NotBlank(value, nameof(ProofField)), ReferenceField, nameof(ProofField));
    } = DefaultProofField;

    private static string Distinct(string value, string other, string name) =>
        value == other ? throw new ArgumentException("The reference and proof fields must differ.", name) : value;
}
