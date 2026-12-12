namespace ArturRios.Billing;

/// <summary>
/// A provider package's settings, read as <c>{PREFIX}_{NAME}</c> through the app's read function, with the prefix
/// the app chooses. A wrong setting fails start-up with an <see cref="InvalidOperationException"/> naming the setting
/// in full, and never its value.
/// </summary>
public sealed class PrefixedSettings
{
    private readonly Func<string, string?> _read;

    /// <summary>Creates the settings reader.</summary>
    /// <param name="read">The app's read function: a setting's value by its full name, or null when it is not set.</param>
    /// <param name="prefix">The app's prefix, such as <c>FORTUNA</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="read"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="prefix"/> is null, empty or white space.</exception>
    public PrefixedSettings(Func<string, string?> read, string prefix)
    {
        ArgumentNullException.ThrowIfNull(read);
        _read = read;
        Prefix = Guard.NotBlank(prefix, nameof(prefix));
    }

    /// <summary>The app's prefix.</summary>
    public string Prefix { get; }

    /// <summary>The full name of a setting: the prefix, an underscore, then <paramref name="name"/>.</summary>
    /// <param name="name">The setting's name under the prefix, such as <c>PADDLE_API_KEY</c>.</param>
    /// <returns>The full name, such as <c>FORTUNA_PADDLE_API_KEY</c>.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null, empty or white space.</exception>
    public string FullName(string name) => $"{Prefix}_{Guard.NotBlank(name, nameof(name))}";

    /// <summary>Reads a setting that must be set.</summary>
    /// <param name="name">The setting's name under the prefix.</param>
    /// <returns>The setting's value, trimmed.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null, empty or white space.</exception>
    /// <exception cref="InvalidOperationException">
    /// The start-up failure: the setting is missing, empty or white space. The message names the setting in full.
    /// </exception>
    public string Required(string name) =>
        Optional(name) ?? throw new InvalidOperationException($"The setting {FullName(name)} is required and is not set.");

    /// <summary>Reads a setting that may be absent.</summary>
    /// <param name="name">The setting's name under the prefix.</param>
    /// <returns>The setting's value, trimmed; null when it is missing, empty or white space.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null, empty or white space.</exception>
    public string? Optional(string name)
    {
        var value = _read(FullName(name));
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    /// <summary>
    /// Creates the start-up failure for a setting that is set but malformed, for the provider package to throw. It
    /// names the setting in full and the form expected, and never the setting's value.
    /// </summary>
    /// <param name="name">The setting's name under the prefix.</param>
    /// <param name="expected">The form the setting should have, such as <c>code:monthlyId:yearlyId entries</c>.</param>
    /// <returns>The failure, to throw.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null, empty or white space.</exception>
    public InvalidOperationException Invalid(string name, string expected) =>
        new($"The setting {FullName(name)} is invalid: expected {expected}.");
}
