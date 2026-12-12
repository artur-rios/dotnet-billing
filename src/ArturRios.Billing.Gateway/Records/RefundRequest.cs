namespace ArturRios.Billing.Gateway;

/// <summary>
/// A refund of a payment, whole or in part. A gateway package checks it with <see cref="GatewayRequestValidator"/>
/// before calling its company.
/// </summary>
public sealed record RefundRequest
{
    /// <summary>The company's id for the payment to refund.</summary>
    public required string PaymentId { get; init; }

    /// <summary>What to refund; greater than zero, and at most what is left to refund.</summary>
    public required Money Amount { get; init; }

    /// <summary>The engine's key for this refund, 1 to 255 characters.</summary>
    public required string IdempotencyKey { get; init; }
}
