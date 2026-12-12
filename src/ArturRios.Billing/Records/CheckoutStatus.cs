namespace ArturRios.Billing;

/// <summary>Where a checkout stands, with the provider's own status.</summary>
public sealed record CheckoutStatus
{
    /// <summary>Creates a checkout status.</summary>
    /// <param name="state">The neutral checkout state.</param>
    /// <param name="rawStatus">The provider's status, exactly as it reported it.</param>
    /// <exception cref="ArgumentException"><paramref name="rawStatus"/> is null, empty or white space.</exception>
    public CheckoutStatus(CheckoutStates state, string rawStatus)
    {
        State = state;
        RawStatus = Guard.NotBlank(rawStatus, nameof(rawStatus));
    }

    /// <summary>The neutral checkout state.</summary>
    public CheckoutStates State { get; }

    /// <summary>The provider's status, exactly as it reported it.</summary>
    public string RawStatus { get; }
}
