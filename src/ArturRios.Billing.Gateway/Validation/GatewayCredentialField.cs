namespace ArturRios.Billing.Gateway;

/// <summary>
/// One credential field a company's gateway needs for an account, so an engine can ask the account's owner for it
/// without knowing the company.
/// </summary>
public sealed record GatewayCredentialField
{
    /// <summary>Describes a credential field.</summary>
    /// <param name="name">The key the field's value goes under in the credentials passed to the factory.</param>
    /// <param name="label">A short, human-readable name for the field, to show the account's owner.</param>
    /// <param name="isSecret">Whether the value is a secret, to be stored encrypted and never shown back.</param>
    /// <exception cref="ArgumentException">The name or the label is null, empty or white space.</exception>
    public GatewayCredentialField(string name, string label, bool isSecret)
    {
        Name = name;
        Label = label;
        IsSecret = isSecret;
    }

    /// <summary>The key the field's value goes under in the credentials passed to the factory.</summary>
    public string Name
    {
        get;
        init => field = Guard.NotBlank(value, nameof(Name));
    }

    /// <summary>A short, human-readable name for the field.</summary>
    public string Label
    {
        get;
        init => field = Guard.NotBlank(value, nameof(Label));
    }

    /// <summary>Whether the value is a secret, to be stored encrypted and never shown back.</summary>
    public bool IsSecret { get; init; }
}
