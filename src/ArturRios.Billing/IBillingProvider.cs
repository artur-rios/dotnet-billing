namespace ArturRios.Billing;

/// <summary>
/// The provider-neutral billing contract: what an app calls, whatever the payment provider behind it.
/// </summary>
/// <remarks>
/// <para>
/// A provider call never throws for anything the provider or the network does. It answers every such failure in its
/// <see cref="BillingResult{T}"/>: Rejected when the request was refused, Unavailable when the call may succeed if
/// tried again later. Only the caller's own cancellation of its <see cref="CancellationToken"/> may end a call, with
/// <see cref="OperationCanceledException"/>.
/// </para>
/// <para>
/// Every call that creates or changes something takes a required idempotency key, 1 to 255 characters. A repeat
/// with the same key does nothing more than the first call did. A provider package checks the key with
/// <see cref="IdempotencyKeys.Validate"/> first, answering its code Rejected without calling its provider, then passes
/// the key to its provider; for a provider that takes no key, the package says so in its documentation and keeps
/// each such call harmless to repeat.
/// </para>
/// </remarks>
public interface IBillingProvider
{
    /// <summary>
    /// The provider's name: a stable, lowercase identifier, usable as a URL path segment such as a webhook route's
    /// <c>{provider}</c>. Apps hold billing ids against it.
    /// </summary>
    string Name { get; }

    /// <summary>Opens a checkout for a subscription or a one-off purchase.</summary>
    /// <param name="request">The checkout to open; the provider package validates it before calling its provider.</param>
    /// <param name="idempotencyKey">
    /// The app's key, 1 to 255 characters: a repeat with the same key does nothing more than the first call, and a
    /// provider package passes it to its provider or, for one that takes none, says so and keeps the call harmless to
    /// repeat.
    /// </param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with the session, Rejected with an error code, or Unavailable.</returns>
    Task<BillingResult<CheckoutSession>> CreateCheckoutAsync(CheckoutRequest request, string idempotencyKey,
        CancellationToken cancellationToken);

    /// <summary>Reads where a checkout stands.</summary>
    /// <param name="checkoutId">The provider's checkout id.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with the checkout's status; Unavailable for a status the provider does not document.</returns>
    Task<BillingResult<CheckoutStatus>> GetCheckoutStateAsync(string checkoutId, CancellationToken cancellationToken);

    /// <summary>Cancels a checkout and reports how the cancel ended.</summary>
    /// <param name="checkoutId">The provider's checkout id.</param>
    /// <param name="idempotencyKey">
    /// The app's key, 1 to 255 characters: a repeat with the same key does nothing more than the first call, and a
    /// provider package passes it to its provider or, for one that takes none, says so and keeps the call harmless to
    /// repeat.
    /// </param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Ok with the cancellation: Canceled, AlreadyExpired, AlreadyPaid, or NotCancelable with the time the checkout
    /// expires.
    /// </returns>
    Task<BillingResult<CheckoutCancellation>> CancelCheckoutAsync(string checkoutId, string idempotencyKey,
        CancellationToken cancellationToken);

    /// <summary>Moves a subscription to another plan and cycle.</summary>
    /// <param name="subscriptionId">The provider's subscription id.</param>
    /// <param name="planCode">The app's plan code to move to.</param>
    /// <param name="cycle">The cycle to move to.</param>
    /// <param name="idempotencyKey">
    /// The app's key, 1 to 255 characters: a repeat with the same key does nothing more than the first call, and a
    /// provider package passes it to its provider or, for one that takes none, says so and keeps the call harmless to
    /// repeat.
    /// </param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with true when the change was made.</returns>
    Task<BillingResult<bool>> ChangePlanAsync(string subscriptionId, string planCode, BillingCycles cycle,
        string idempotencyKey, CancellationToken cancellationToken);

    /// <summary>Changes a subscription's number of seats.</summary>
    /// <param name="subscriptionId">The provider's subscription id.</param>
    /// <param name="quantity">The new number of seats.</param>
    /// <param name="idempotencyKey">
    /// The app's key, 1 to 255 characters: a repeat with the same key does nothing more than the first call, and a
    /// provider package passes it to its provider or, for one that takes none, says so and keeps the call harmless to
    /// repeat.
    /// </param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with true when the change was made.</returns>
    Task<BillingResult<bool>> ChangeQuantityAsync(string subscriptionId, int quantity, string idempotencyKey,
        CancellationToken cancellationToken);

    /// <summary>
    /// Cancels a subscription. <see cref="SubscriptionCancellationTimings.Immediately"/> ends it now.
    /// <see cref="SubscriptionCancellationTimings.AtPeriodEnd"/> sets it to cancel at the end of its period: until the
    /// provider ends it, it keeps its state, reports <see cref="ProviderSubscription.CancelsAtPeriodEnd"/> and
    /// <see cref="ProviderSubscription.CancelsAt"/>, and <see cref="GetSubscriptionStateAsync"/> answers NotCanceled.
    /// </summary>
    /// <param name="subscriptionId">The provider's subscription id.</param>
    /// <param name="timing">Immediately, or at the end of the current period.</param>
    /// <param name="idempotencyKey">
    /// The app's key, 1 to 255 characters: a repeat with the same key does nothing more than the first call, and a
    /// provider package passes it to its provider or, for one that takes none, says so and keeps the call harmless to
    /// repeat.
    /// </param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with true when the cancellation was made or scheduled.</returns>
    Task<BillingResult<bool>> CancelSubscriptionAsync(string subscriptionId, SubscriptionCancellationTimings timing,
        string idempotencyKey, CancellationToken cancellationToken);

    /// <summary>
    /// Reads whether the provider canceled a subscription. Canceled is answered only on the provider's own word; a
    /// subscription that cannot be read, or whose status the provider does not document, is answered Unavailable.
    /// </summary>
    /// <param name="subscriptionId">The provider's subscription id.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with Canceled or NotCanceled, or Unavailable.</returns>
    Task<BillingResult<SubscriptionCancellationStates>> GetSubscriptionStateAsync(string subscriptionId,
        CancellationToken cancellationToken);

    /// <summary>Opens the provider's customer portal for a customer.</summary>
    /// <param name="customerId">The provider's customer id.</param>
    /// <param name="subscriptionId">The subscription to open the portal on, when the provider supports it.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with the portal's address.</returns>
    Task<BillingResult<Uri>> CreatePortalSessionAsync(string customerId, string? subscriptionId,
        CancellationToken cancellationToken);

    /// <summary>Reads every configured price, each with its amount in every currency it is sold in.</summary>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>Ok with the prices.</returns>
    Task<BillingResult<IReadOnlyList<Price>>> GetPricesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Authenticates and reads a webhook request, without acting on it. The body is parsed only after the request's
    /// signature verifies against <paramref name="now"/>; acting on the event is the app's job.
    /// </summary>
    /// <param name="headers">The request's headers.</param>
    /// <param name="body">The request's raw body, exactly as received.</param>
    /// <param name="now">The time to check the signature's tolerance against; the library never reads the clock.</param>
    /// <returns>Invalid, Unreadable, or one Event.</returns>
    WebhookReading ReadWebhook(IReadOnlyDictionary<string, string> headers, string body, DateTimeOffset now);
}
