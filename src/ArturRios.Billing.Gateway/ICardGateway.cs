namespace ArturRios.Billing.Gateway;

/// <summary>
/// A gateway that takes cards: the customer types the card into the company's own fields in the browser, and the
/// engine's servers see only the company's entry token, never the card.
/// </summary>
/// <remarks>
/// Before it asks the company to charge a card, the gateway package reads the card's issuing country from the company
/// and answers Declined with <see cref="GatewayErrorCodes.CardCurrencyMismatch"/> for a card issued in Brazil and a
/// currency other than BRL; the library cannot know the country.
/// </remarks>
public interface ICardGateway : IPaymentGateway
{
    /// <summary>
    /// Returns what the browser needs to show the company's card fields; it charges nothing and saves nothing.
    /// </summary>
    /// <param name="request">The amount, the mode, the engine's reference and, optionally, the company's customer.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with the <see cref="CardEntry"/>; Declined with a <see cref="GatewayErrorCodes"/> code for a request
    /// <see cref="GatewayRequestValidator"/> refuses, or with the company's code; or Unavailable.
    /// </returns>
    Task<GatewayResult<CardEntry>> PrepareCardEntryAsync(CardEntryRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Confirms the card the customer typed, by its entry token: pays the amount (Pay), pays and saves the card
    /// (PayAndSave), or only saves it (Save).
    /// </summary>
    /// <param name="request">
    /// The entry token, the amount, mode and reference the entry was prepared for, and the engine's idempotency key.
    /// </param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// <para>
    /// Succeeded with a complete <see cref="CardConfirmation"/>: its <see cref="CardConfirmation.ConfirmationId"/> and,
    /// in Pay mode, the payment; in PayAndSave mode, the payment and the saved method; in Save mode, the saved method
    /// only. The payment may still be Pending.
    /// </para>
    /// <para>
    /// NeedsCustomer, in every mode, when the company asks for a step only the customer can take, such as 3-D Secure:
    /// the company's customer action, and a pending <see cref="CardConfirmation"/> holding its id, the payment in the
    /// NeedsCustomer state in the Pay and PayAndSave modes, and no saved method. The engine reads the outcome back
    /// with <see cref="GetCardConfirmationAsync"/>, or learns it from the gateway event.
    /// </para>
    /// <para>
    /// Declined with a <see cref="GatewayErrorCodes"/> code, the company's code or the issuer's; or Unavailable.
    /// </para>
    /// </returns>
    Task<GatewayResult<CardConfirmation>> ConfirmCardAsync(CardConfirmationRequest request,
        CancellationToken cancellationToken);

    /// <summary>Reads a card confirmation back by its id, once the customer's step is done.</summary>
    /// <param name="confirmationId">The <see cref="CardConfirmation.ConfirmationId"/> a pending confirmation carried.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with the complete <see cref="CardConfirmation"/> once the customer's step succeeded; NeedsCustomer with
    /// the customer action while it is still open; Declined with the company's code when it failed, or for an id the
    /// company does not know; or Unavailable.
    /// </returns>
    Task<GatewayResult<CardConfirmation>> GetCardConfirmationAsync(string confirmationId,
        CancellationToken cancellationToken);
}
