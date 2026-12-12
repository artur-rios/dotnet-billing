namespace ArturRios.Billing.Gateway;

/// <summary>The checks the gateway's records make when they are created; each failure is a programming error.</summary>
internal static class Guard
{
    public static string NotBlank(string? value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"{name} must not be empty.", name) : value;

    public static long NotNegative(long value, string name) =>
        value < 0 ? throw new ArgumentException($"{name} must not be negative.", name) : value;

    public static string CurrencyCode(string? value, string name) =>
        value is { Length: 3 } && value.All(char.IsAsciiLetter)
            ? value.ToUpperInvariant()
            : throw new ArgumentException($"{name} must be three ASCII letters (ISO 4217).", name);

    public static Money PositiveAmount(Money? value, string name)
    {
        ArgumentNullException.ThrowIfNull(value, name);
        return value.Amount > 0 ? value : throw new ArgumentException($"{name} must be greater than zero.", name);
    }

    public static string Digits(string? value, int count, string name) =>
        value is not null && value.Length == count && value.All(char.IsAsciiDigit)
            ? value
            : throw new ArgumentException($"{name} must be {count} digits.", name);

    public static int Between(int value, int minimum, int maximum, string name) =>
        value >= minimum && value <= maximum
            ? value
            : throw new ArgumentException($"{name} must be from {minimum} to {maximum}.", name);

    public static string? CountryCode(string? value, string name) =>
        value is null || (value.Length == 2 && value.All(char.IsAsciiLetter))
            ? value?.ToUpperInvariant()
            : throw new ArgumentException($"{name} must be two ASCII letters (ISO 3166-1) when set.", name);
}
