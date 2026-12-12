namespace ArturRios.Billing;

/// <summary>How cancelling a checkout ended, and, when it could not be canceled, until when it stays payable.</summary>
public sealed record CheckoutCancellation
{
    /// <summary>Creates a checkout cancellation.</summary>
    /// <param name="state">How the cancel ended.</param>
    /// <param name="expiresAt">When the checkout expires on its own: required for NotCancelable, and only for it.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="state"/> is NotCancelable without <paramref name="expiresAt"/>, or another state with it.
    /// </exception>
    public CheckoutCancellation(CheckoutCancellationStates state, DateTimeOffset? expiresAt = null)
    {
        if ((state == CheckoutCancellationStates.NotCancelable) != expiresAt.HasValue)
        {
            throw new ArgumentException(
                "A checkout cancellation carries an expiry exactly when its state is NotCancelable.",
                nameof(expiresAt));
        }

        State = state;
        ExpiresAt = expiresAt;
    }

    /// <summary>How the cancel ended.</summary>
    public CheckoutCancellationStates State { get; }

    /// <summary>When the checkout expires on its own; set exactly when the state is NotCancelable.</summary>
    public DateTimeOffset? ExpiresAt { get; }
}
