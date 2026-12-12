namespace ArturRios.Billing;

/// <summary>
/// The optional setting that maps the app's coupon codes to the provider's discount ids: comma-separated
/// <c>code:id</c> entries. Every code and every discount id appears once. Codes match in any case and are held
/// lower-cased; discount ids are compared exactly.
/// </summary>
public sealed class CouponMap
{
    private readonly Dictionary<string, string> _ids;

    private CouponMap(Dictionary<string, string> ids) => _ids = ids;

    /// <summary>The map that holds no coupon, as an unset setting gives.</summary>
    public static CouponMap Empty { get; } = new(new Dictionary<string, string>(StringComparer.Ordinal));

    /// <summary>Reads a coupon map setting.</summary>
    /// <param name="value">The setting's value; null, empty or white space gives an empty map.</param>
    /// <param name="settingName">The setting's full name, which every failure names.</param>
    /// <returns>The map.</returns>
    /// <exception cref="ArgumentException"><paramref name="settingName"/> is null, empty or white space.</exception>
    /// <exception cref="InvalidOperationException">
    /// The start-up failure: an entry is not two non-empty parts (naming the setting and the expected form), or a code
    /// or a discount id appears twice (naming it).
    /// </exception>
    public static CouponMap Parse(string? value, string settingName)
    {
        Guard.NotBlank(settingName, nameof(settingName));
        var ids = new Dictionary<string, string>(StringComparer.Ordinal);
        var discountIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var parts in MapEntries.Split(value))
        {
            if (parts.Length != 2 || !MapEntries.AllPartsSet(parts))
            {
                throw new InvalidOperationException(
                    $"The setting {settingName} is invalid: expected comma-separated code:id entries.");
            }

            var code = MapEntries.Code(parts[0]);
            if (!ids.TryAdd(code, parts[1]))
            {
                throw MapEntries.Duplicate(settingName, "code", code);
            }

            if (!discountIds.Add(parts[1]))
            {
                throw MapEntries.Duplicate(settingName, "discount id", parts[1]);
            }
        }

        return ids.Count == 0 ? Empty : new CouponMap(ids);
    }

    /// <summary>The provider's discount id of a coupon code.</summary>
    /// <param name="code">The app's coupon code, in any case.</param>
    /// <returns>The discount id, or null when the map holds none.</returns>
    public string? IdFor(string code) =>
        code is not null && _ids.TryGetValue(MapEntries.Code(code), out var id) ? id : null;
}
