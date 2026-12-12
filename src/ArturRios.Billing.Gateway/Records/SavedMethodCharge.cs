namespace ArturRios.Billing.Gateway;

/// <summary>
/// A charge of a saved method, with the customer absent. A gateway package checks it with
/// <see cref="GatewayRequestValidator"/> before calling its company.
/// </summary>
public sealed record SavedMethodCharge
{
    /// <summary>The company's token for the saved method to charge.</summary>
    public required string MethodToken { get; init; }

    /// <summary>The company's customer the method is saved to.</summary>
    public required string CustomerToken { get; init; }

    /// <summary>What to charge; greater than zero.</summary>
    public required Money Amount { get; init; }

    /// <summary>The engine's identifier for the payment, 1 to 200 characters.</summary>
    public required string Reference { get; init; }

    /// <summary>The engine's key for this charge, 1 to 255 characters.</summary>
    public required string IdempotencyKey { get; init; }
}
