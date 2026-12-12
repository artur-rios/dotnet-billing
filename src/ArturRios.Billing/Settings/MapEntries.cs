namespace ArturRios.Billing;

/// <summary>Splits a map setting into its entries: comma-separated, colon-separated parts, each trimmed.</summary>
internal static class MapEntries
{
    /// <summary>The entries of <paramref name="value"/>, each as its trimmed parts; empty entries are skipped.</summary>
    public static IEnumerable<string[]> Split(string? value) =>
        (value ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
        .Select(entry => entry.Split(':', StringSplitOptions.TrimEntries));

    /// <summary>Whether every part of an entry holds something.</summary>
    public static bool AllPartsSet(string[] parts) => parts.All(part => part.Length > 0);

    /// <summary>A code as the maps hold it: lower-cased.</summary>
    public static string Code(string code) => code.ToLowerInvariant();

    /// <summary>The start-up failure for a code or id that appears twice.</summary>
    public static InvalidOperationException Duplicate(string setting, string what, string value) =>
        new($"The setting {setting} holds the {what} '{value}' more than once.");
}
