namespace ArturRios.Billing.Gateway;

/// <summary>
/// What the engine asks for to show the company's card fields. A gateway package checks it with
/// <see cref="GatewayRequestValidator"/> before calling its company.
/// </summary>
public sealed record CardEntryRequest
{
    /// <summary>
    /// What will be charged, greater than zero in the Pay and PayAndSave modes; or, in Save mode, zero in the currency
    /// the saved card will be charged in.
    /// </summary>
    public required Money Amount { get; init; }

    /// <summary>Whether the card pays, pays and is saved, or is only saved.</summary>
    public required CardEntryModes Mode { get; init; }

    /// <summary>The engine's identifier for the payment or the method, 1 to 200 characters.</summary>
    public required string Reference { get; init; }

    /// <summary>The company's customer, when the engine already has one.</summary>
    public string? CustomerToken { get; init; }
}
