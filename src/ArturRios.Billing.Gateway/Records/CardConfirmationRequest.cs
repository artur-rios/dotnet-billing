namespace ArturRios.Billing.Gateway;

/// <summary>
/// What the engine sends to confirm the card the customer typed. A gateway package checks it with
/// <see cref="GatewayRequestValidator"/> before calling its company.
/// </summary>
public sealed record CardConfirmationRequest
{
    /// <summary>The opaque token the company's browser library returned for the typed card.</summary>
    public required string EntryToken { get; init; }

    /// <summary>The same amount the entry was prepared for.</summary>
    public required Money Amount { get; init; }

    /// <summary>The mode the entry was prepared for.</summary>
    public required CardEntryModes Mode { get; init; }

    /// <summary>The reference the entry was prepared for, 1 to 200 characters.</summary>
    public required string Reference { get; init; }

    /// <summary>The engine's key for this confirmation, 1 to 255 characters.</summary>
    public required string IdempotencyKey { get; init; }

    /// <summary>The company's customer, as prepared.</summary>
    public string? CustomerToken { get; init; }
}
