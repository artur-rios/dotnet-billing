namespace ArturRios.Billing.Gateway;

/// <summary>
/// A card confirmation: complete, holding what its mode produced, or pending while the customer's step is open.
/// </summary>
/// <remarks>
/// A complete confirmation holds, in Pay mode, the payment; in PayAndSave mode, the payment and the saved method; in
/// Save mode, the saved method only. A pending one holds its id, the payment waiting for the customer in the Pay and
/// PayAndSave modes, and no saved method; the engine reads it back with
/// <see cref="ICardGateway.GetCardConfirmationAsync"/> once the customer is done.
/// </remarks>
public sealed record CardConfirmation
{
    private CardConfirmation(string confirmationId, GatewayPayment? payment, SavedMethod? method)
    {
        ConfirmationId = Guard.NotBlank(confirmationId, nameof(confirmationId));
        Payment = payment;
        Method = method;
    }

    /// <summary>The company's id for this confirmation, read back by <see cref="ICardGateway.GetCardConfirmationAsync"/>.</summary>
    public string ConfirmationId { get; }

    /// <summary>The payment made, or waiting for the customer; set in the Pay and PayAndSave modes.</summary>
    public GatewayPayment? Payment { get; }

    /// <summary>The card saved; set in the PayAndSave and Save modes once complete, unset while pending.</summary>
    public SavedMethod? Method { get; }

    /// <summary>A complete confirmation, holding exactly what <paramref name="mode"/> produces.</summary>
    /// <param name="confirmationId">The company's id for the confirmation.</param>
    /// <param name="mode">The mode the card was confirmed in.</param>
    /// <param name="payment">The payment: required in the Pay and PayAndSave modes, and null in Save mode.</param>
    /// <param name="method">The saved method: required in the PayAndSave and Save modes, and null in Pay mode.</param>
    /// <exception cref="ArgumentException">
    /// The id is empty, or the payment or the method is set or missing against what the mode produces.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mode"/> is not a defined mode.</exception>
    public static CardConfirmation Complete(string confirmationId, CardEntryModes mode, GatewayPayment? payment,
        SavedMethod? method)
    {
        var (pays, saves) = mode switch
        {
            CardEntryModes.Pay => (true, false),
            CardEntryModes.PayAndSave => (true, true),
            CardEntryModes.Save => (false, true),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Not a defined card entry mode.")
        };

        if (pays != payment is not null)
        {
            throw new ArgumentException(
                $"A complete {mode} confirmation {(pays ? "requires" : "carries no")} payment.", nameof(payment));
        }

        if (saves != method is not null)
        {
            throw new ArgumentException(
                $"A complete {mode} confirmation {(saves ? "requires" : "carries no")} saved method.", nameof(method));
        }

        return new CardConfirmation(confirmationId, payment, method);
    }

    /// <summary>
    /// A pending confirmation, while the customer's step is open: its id and, in the Pay and PayAndSave modes, the
    /// payment waiting for the customer; never a saved method.
    /// </summary>
    /// <param name="confirmationId">The company's id for the confirmation.</param>
    /// <param name="payment">The payment in the NeedsCustomer state, in the Pay and PayAndSave modes.</param>
    /// <exception cref="ArgumentException">The id is null, empty or white space.</exception>
    public static CardConfirmation Pending(string confirmationId, GatewayPayment? payment = null) =>
        new(confirmationId, payment, null);
}
