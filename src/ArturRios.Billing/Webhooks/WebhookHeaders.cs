using System.Collections.Frozen;

namespace ArturRios.Billing;

/// <summary>
/// Builds the header dictionary <see cref="IBillingProvider.ReadWebhook"/> takes: read-only, with names matched in
/// any case, as HTTP header names are.
/// </summary>
public static class WebhookHeaders
{
    /// <summary>Builds the header dictionary from name and value pairs.</summary>
    /// <param name="headers">The request's headers.</param>
    /// <returns>A read-only dictionary whose names match in any case, keeping the first value of a repeated name.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="headers"/> is null.</exception>
    public static IReadOnlyDictionary<string, string> From(IEnumerable<KeyValuePair<string, string>> headers)
    {
        ArgumentNullException.ThrowIfNull(headers);
        var dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, value) in headers)
        {
            if (name is not null)
            {
                dictionary.TryAdd(name, value ?? "");
            }
        }

        return dictionary.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Builds the header dictionary from headers that carry several values each, such as ASP.NET Core's request
    /// headers or <c>HttpHeaders</c>; a header's values are joined with commas, as HTTP allows.
    /// </summary>
    /// <typeparam name="TValues">The type of a header's values.</typeparam>
    /// <param name="headers">The request's headers.</param>
    /// <returns>A read-only dictionary whose names match in any case, keeping the first value of a repeated name.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="headers"/> is null.</exception>
    public static IReadOnlyDictionary<string, string> From<TValues>(IEnumerable<KeyValuePair<string, TValues>> headers)
        where TValues : IEnumerable<string?>
    {
        ArgumentNullException.ThrowIfNull(headers);
        return From(headers.Select(header =>
            KeyValuePair.Create(header.Key, string.Join(',', (IEnumerable<string?>?)header.Value ?? []))));
    }
}
