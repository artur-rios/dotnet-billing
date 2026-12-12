namespace ArturRios.Billing;

/// <summary>
/// Checks a webhook's signing time against the <c>now</c> the app passes; the library never reads the clock.
/// </summary>
public static class WebhookClock
{
    /// <summary>Whether a signing time is within <paramref name="tolerance"/> of <paramref name="now"/>, before or after.</summary>
    /// <param name="signedAt">When the provider says it signed the request.</param>
    /// <param name="now">The current time, as the app passes it.</param>
    /// <param name="tolerance">The largest difference accepted, either way; the bound itself is within.</param>
    /// <returns>True when the difference is at most <paramref name="tolerance"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tolerance"/> is zero or negative.</exception>
    public static bool IsWithin(DateTimeOffset signedAt, DateTimeOffset now, TimeSpan tolerance)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(tolerance, TimeSpan.Zero);
        return (now - signedAt).Duration() <= tolerance;
    }
}
