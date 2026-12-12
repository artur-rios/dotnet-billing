namespace ArturRios.Billing;

/// <summary>
/// The provider of an app that runs with billing off: its billing code runs as if the provider were unreachable.
/// Every call answers Unavailable, whatever its arguments, and every webhook reads as Invalid. It needs no setting
/// and makes no network call.
/// </summary>
public sealed class NullBillingProvider : IBillingProvider
{
    /// <summary>Always <c>none</c>.</summary>
    public string Name => "none";

    /// <summary>Answers Unavailable.</summary>
    /// <param name="request">Ignored.</param>
    /// <param name="idempotencyKey">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<CheckoutSession>> CreateCheckoutAsync(CheckoutRequest request, string idempotencyKey,
        CancellationToken cancellationToken) => Unavailable<CheckoutSession>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="checkoutId">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<CheckoutStatus>> GetCheckoutStateAsync(string checkoutId,
        CancellationToken cancellationToken) => Unavailable<CheckoutStatus>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="checkoutId">Ignored.</param>
    /// <param name="idempotencyKey">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<CheckoutCancellation>> CancelCheckoutAsync(string checkoutId, string idempotencyKey,
        CancellationToken cancellationToken) => Unavailable<CheckoutCancellation>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="subscriptionId">Ignored.</param>
    /// <param name="planCode">Ignored.</param>
    /// <param name="cycle">Ignored.</param>
    /// <param name="idempotencyKey">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<bool>> ChangePlanAsync(string subscriptionId, string planCode, BillingCycles cycle,
        string idempotencyKey, CancellationToken cancellationToken) => Unavailable<bool>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="subscriptionId">Ignored.</param>
    /// <param name="quantity">Ignored.</param>
    /// <param name="idempotencyKey">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<bool>> ChangeQuantityAsync(string subscriptionId, int quantity, string idempotencyKey,
        CancellationToken cancellationToken) => Unavailable<bool>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="subscriptionId">Ignored.</param>
    /// <param name="timing">Ignored.</param>
    /// <param name="idempotencyKey">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<bool>> CancelSubscriptionAsync(string subscriptionId,
        SubscriptionCancellationTimings timing, string idempotencyKey, CancellationToken cancellationToken) =>
        Unavailable<bool>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="subscriptionId">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<SubscriptionCancellationStates>> GetSubscriptionStateAsync(string subscriptionId,
        CancellationToken cancellationToken) => Unavailable<SubscriptionCancellationStates>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="customerId">Ignored.</param>
    /// <param name="subscriptionId">Ignored.</param>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<Uri>> CreatePortalSessionAsync(string customerId, string? subscriptionId,
        CancellationToken cancellationToken) => Unavailable<Uri>();

    /// <summary>Answers Unavailable.</summary>
    /// <param name="cancellationToken">Ignored.</param>
    /// <returns>An Unavailable result.</returns>
    public Task<BillingResult<IReadOnlyList<Price>>> GetPricesAsync(CancellationToken cancellationToken) =>
        Unavailable<IReadOnlyList<Price>>();

    /// <summary>Reads every webhook as Invalid, whatever its headers, body and time.</summary>
    /// <param name="headers">Ignored.</param>
    /// <param name="body">Ignored.</param>
    /// <param name="now">Ignored.</param>
    /// <returns><see cref="WebhookReading.Invalid.Instance"/>.</returns>
    public WebhookReading ReadWebhook(IReadOnlyDictionary<string, string> headers, string body, DateTimeOffset now) =>
        WebhookReading.Invalid.Instance;

    private static Task<BillingResult<T>> Unavailable<T>() => Task.FromResult(BillingResult<T>.Unavailable());
}
