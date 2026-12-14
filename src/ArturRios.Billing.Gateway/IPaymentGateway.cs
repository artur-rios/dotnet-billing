namespace ArturRios.Billing.Gateway;

/// <summary>
/// The company-neutral payment-gateway contract: what a billing engine calls to move money through one account at
/// one payment company. A company implements it, and only the method interfaces it supports.
/// </summary>
/// <remarks>
/// <para>
/// A gateway call never throws for anything the company or the network does. It answers every such failure in its
/// <see cref="GatewayResult{T}"/>: Declined when the request was refused, Unavailable when the company could not
/// answer. Only the caller's own cancellation of its <see cref="CancellationToken"/> may end a call, with
/// <see cref="OperationCanceledException"/>.
/// </para>
/// <para>
/// Every call that moves money or saves a card carries the engine's idempotency key, which the gateway package passes
/// to its company; the package documents how long its company keeps a key, after which a repeat is a new request. A
/// package whose company takes no key says so in its documentation, so the engine finds the payment by its reference
/// before a retry.
/// </para>
/// <para>
/// A gateway package stores every request's reference with the company's object, and reports it in the gateway events
/// about that object.
/// </para>
/// <para>
/// An engine tests a gateway for the method interfaces, such as <see cref="ICardGateway"/> and <see cref="IPixGateway"/>,
/// and offers only the ways to pay the gateway implements.
/// </para>
/// </remarks>
public interface IPaymentGateway
{
    /// <summary>
    /// The company's name: a stable, lowercase identifier, usable as a URL path segment such as a notification route's
    /// <c>{company}</c>. The engine holds saved methods and payments against it.
    /// </summary>
    string Company { get; }

    /// <summary>
    /// The currencies the company can charge on the configured account: a non-empty set of upper-case ISO 4217 codes.
    /// </summary>
    IReadOnlySet<string> Currencies { get; }

    /// <summary>Checks the configured credentials with the company.</summary>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with true when the company accepts the credentials, Declined with the company's code when it refuses
    /// them, and Unavailable when it cannot be reached.
    /// </returns>
    Task<GatewayResult<bool>> CheckCredentialsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Charges a saved method with the customer absent (off-session), for a renewal or an overdue bill.
    /// </summary>
    /// <remarks>
    /// Before it asks the company to charge, the gateway package checks the method's issuing country against the
    /// currency, answering Declined with <see cref="GatewayErrorCodes.CardCurrencyMismatch"/> for a card issued in
    /// Brazil and a currency other than BRL.
    /// </remarks>
    /// <param name="request">
    /// The method and customer tokens, the amount, the engine's reference and the engine's idempotency key.
    /// </param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// <para>
    /// Succeeded with the payment, which may still be Pending: only a gateway event or <see cref="GetPaymentAsync"/> settles
    /// a Pending payment.
    /// </para>
    /// <para>
    /// NeedsCustomer, with the company's customer action and the payment in the NeedsCustomer state, when the issuer
    /// asks for authentication only the customer can give; the engine then asks the customer to pay the bill.
    /// </para>
    /// <para>
    /// Declined with a <see cref="GatewayErrorCodes"/> code, the company's code or the issuer's; the engine retries a
    /// decline on its own schedule, never at another company. Or Unavailable.
    /// </para>
    /// </returns>
    Task<GatewayResult<GatewayPayment>> ChargeSavedMethodAsync(SavedMethodCharge request,
        CancellationToken cancellationToken);

    /// <summary>Refunds a payment, whole or in part.</summary>
    /// <param name="request">The payment's id, the amount to refund and the engine's idempotency key.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with the refund, Pending or Succeeded: a gateway event settles a Pending refund, and one that later
    /// fails reads as RefundFailed. Declined with a <see cref="GatewayErrorCodes"/> code, or with the company's code,
    /// such as for a refund beyond what is left to refund. Or Unavailable, after which the engine retries with the
    /// same idempotency key.
    /// </returns>
    Task<GatewayResult<GatewayRefund>> RefundAsync(RefundRequest request, CancellationToken cancellationToken);

    /// <summary>Reads a payment's current state at the company.</summary>
    /// <param name="paymentId">The company's payment id.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with the payment and its state; Declined with the company's code for a payment id the company does
    /// not know; or Unavailable.
    /// </returns>
    Task<GatewayResult<GatewayPayment>> GetPaymentAsync(string paymentId, CancellationToken cancellationToken);

    /// <summary>
    /// Finds the payment the company holds under the engine's reference, such as after an Unavailable whose outcome is
    /// unknown, when the engine holds no payment id.
    /// </summary>
    /// <remarks>
    /// A gateway package documents how soon after a request its company can find it by reference; before then, a null
    /// answer settles nothing.
    /// </remarks>
    /// <param name="reference">The reference the engine set on the request.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with the payment the company holds under the reference, the latest when there are several, or with
    /// null when it holds none; or Unavailable.
    /// </returns>
    Task<GatewayResult<GatewayPayment?>> FindPaymentAsync(string reference, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a saved method as the company holds it now, such as after a <see cref="GatewayEventTypes.MethodUpdated"/>
    /// event, when the company has given the card a new expiry or number.
    /// </summary>
    /// <param name="methodToken">The company's token for the saved method.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with the method, its card details as the company holds them now; Declined with the company's code when
    /// the company does not know the token or no longer holds the method; or Unavailable.
    /// </returns>
    Task<GatewayResult<SavedMethod>> GetSavedMethodAsync(string methodToken, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a saved method at the company, such as when the customer removes it or their data is erased.
    /// </summary>
    /// <param name="methodToken">The company's token for the saved method.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with true when the company removed the method, Succeeded with false when the company no longer held
    /// it; or Unavailable.
    /// </returns>
    Task<GatewayResult<bool>> RemoveSavedMethodAsync(string methodToken, CancellationToken cancellationToken);

    /// <summary>Verifies a company's notification and reads it as one neutral event, without acting on it.</summary>
    /// <remarks>
    /// <para>
    /// The body is parsed only after the signature, or the company's equivalent check, verifies against
    /// <paramref name="now"/>; a missing, malformed, stale or wrong signature is Refused, without throwing. A company
    /// that signs nothing is verified by reading the named object back from it, and a reading that cannot reach the
    /// company is Unavailable, so the engine is asked again.
    /// </para>
    /// <para>
    /// A verified notification of a kind <see cref="GatewayEventTypes"/> does not cover is Ignored. Otherwise it is
    /// Accepted with a <see cref="GatewayEvent"/> carrying the company's own event id, the id of the object it names,
    /// the reference the engine set on that object when there is one, and the time the company says it occurred. A
    /// company may send the same event again: it is Accepted again with the same event id, and the engine applies it
    /// once.
    /// </para>
    /// <para>Reading never acts on a notification: the engine applies the event.</para>
    /// </remarks>
    /// <param name="notification">The request's headers and body, as received.</param>
    /// <param name="now">The time to check the signature's age against.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Accepted with the event, Refused, Ignored or Unavailable.</returns>
    Task<NotificationResult> ReadNotificationAsync(GatewayNotification notification, DateTimeOffset now,
        CancellationToken cancellationToken);
}
