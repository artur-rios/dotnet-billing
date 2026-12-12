namespace ArturRios.Billing;

/// <summary>The checks the records make when they are created; each failure is a programming error.</summary>
internal static class Guard
{
    public static string NotBlank(string? value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"{name} must not be empty.", name) : value;

    public static long NotNegative(long value, string name) =>
        value < 0 ? throw new ArgumentException($"{name} must not be negative.", name) : value;

    public static int AtLeastOne(int value, string name) =>
        value < 1 ? throw new ArgumentException($"{name} must be at least 1.", name) : value;

    public static string CurrencyCode(string? value, string name) =>
        value is { Length: 3 } && value.All(char.IsAsciiLetter)
            ? value.ToUpperInvariant()
            : throw new ArgumentException($"{name} must be three ASCII letters (ISO 4217).", name);
}
