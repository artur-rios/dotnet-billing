namespace ArturRios.Billing.Gateway;

/// <summary>
/// A Pix payment to start. A gateway package checks it with <see cref="GatewayRequestValidator"/> before calling its
/// company.
/// </summary>
public sealed record PixChargeRequest
{
    /// <summary>What to charge: greater than zero, and in BRL, the only currency Pix moves.</summary>
    public required Money Amount { get; init; }

    /// <summary>The engine's identifier for the payment, 1 to 200 characters.</summary>
    public required string Reference { get; init; }

    /// <summary>When the QR code stops being payable; one already past is Declined with the company's code.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>The engine's key for this charge, 1 to 255 characters.</summary>
    public required string IdempotencyKey { get; init; }
}
