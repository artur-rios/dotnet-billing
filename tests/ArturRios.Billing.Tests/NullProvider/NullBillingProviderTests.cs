namespace ArturRios.Billing.Tests.NullProvider;

[Trait("Category", "Unit")]
public class NullBillingProviderTests
{
    private static readonly NullBillingProvider Provider = new();
    private static readonly CancellationToken Token = CancellationToken.None;

    [Fact]
    public void GivenTheNullProvider_WhenItsNameIsRead_ThenItIsNone()
    {
        Assert.Equal("none", Provider.Name);
    }

    [Fact]
    public async Task GivenAValidRequest_WhenACheckoutIsCreated_ThenItAnswersUnavailable()
    {
        // Arrange
        var request = CheckoutRequest.ForSubscription("pro", BillingCycles.Monthly, "account-42", CheckoutStyles.Hosted);

        // Act
        var result = await Provider.CreateCheckoutAsync(request, "key-1", Token);

        // Assert
        Assert.Equal(BillingResult<CheckoutSession>.Unavailable(), result);
    }

    [Fact]
    public async Task GivenACheckoutId_WhenItsStateIsRead_ThenItAnswersUnavailable()
    {
        Assert.Equal(BillingResult<CheckoutStatus>.Unavailable(), await Provider.GetCheckoutStateAsync("cs_1", Token));
    }

    [Fact]
    public async Task GivenACheckoutId_WhenItIsCanceled_ThenItAnswersUnavailable()
    {
        Assert.Equal(BillingResult<CheckoutCancellation>.Unavailable(),
            await Provider.CancelCheckoutAsync("cs_1", "key-1", Token));
    }

    [Fact]
    public async Task GivenASubscription_WhenItsPlanIsChanged_ThenItAnswersUnavailable()
    {
        Assert.Equal(BillingResult<bool>.Unavailable(),
            await Provider.ChangePlanAsync("sub_1", "team", BillingCycles.Yearly, "key-1", Token));
    }

    [Fact]
    public async Task GivenASubscription_WhenItsQuantityIsChanged_ThenItAnswersUnavailable()
    {
        Assert.Equal(BillingResult<bool>.Unavailable(), await Provider.ChangeQuantityAsync("sub_1", 3, "key-1", Token));
    }

    [Theory]
    [InlineData(SubscriptionCancellationTimings.Immediately)]
    [InlineData(SubscriptionCancellationTimings.AtPeriodEnd)]
    public async Task GivenASubscription_WhenItIsCanceled_ThenItAnswersUnavailable(
        SubscriptionCancellationTimings timing)
    {
        Assert.Equal(BillingResult<bool>.Unavailable(),
            await Provider.CancelSubscriptionAsync("sub_1", timing, "key-1", Token));
    }

    [Fact]
    public async Task GivenASubscription_WhenItsCancellationStateIsRead_ThenItAnswersUnavailable()
    {
        Assert.Equal(BillingResult<SubscriptionCancellationStates>.Unavailable(),
            await Provider.GetSubscriptionStateAsync("sub_1", Token));
    }

    [Fact]
    public async Task GivenACustomer_WhenAPortalSessionIsCreated_ThenItAnswersUnavailable()
    {
        Assert.Equal(BillingResult<Uri>.Unavailable(), await Provider.CreatePortalSessionAsync("cus_1", null, Token));
    }

    [Fact]
    public async Task GivenNothing_WhenThePricesAreRead_ThenItAnswersUnavailable()
    {
        Assert.Equal(BillingResult<IReadOnlyList<Price>>.Unavailable(), await Provider.GetPricesAsync(Token));
    }

    [Theory]
    [InlineData("")]
    [InlineData("{\"id\":\"evt_1\",\"type\":\"invoice.paid\"}")]
    [InlineData("not json")]
    public void GivenAnyBody_WhenAWebhookIsRead_ThenItIsInvalid(string body)
    {
        // Arrange
        var headers = new Dictionary<string, string> { ["Stripe-Signature"] = "t=1,v1=abc" };

        // Act
        var reading = Provider.ReadWebhook(headers, body, DateTimeOffset.UnixEpoch);

        // Assert
        Assert.Same(WebhookReading.Invalid.Instance, reading);
    }

    [Fact]
    public void GivenNoHeadersAndNoBody_WhenAWebhookIsRead_ThenItIsInvalid()
    {
        Assert.Same(WebhookReading.Invalid.Instance,
            Provider.ReadWebhook(null!, null!, DateTimeOffset.MaxValue));
    }

    [Fact]
    public async Task GivenMissingIdempotencyKeys_WhenTheChangingCallsAreMade_ThenTheyStillAnswerUnavailable()
    {
        // Arrange
        var request = CheckoutRequest.ForPurchase("ebook", "order-7", CheckoutStyles.Embedded);

        // Act and Assert
        Assert.Equal(BillingOutcomes.Unavailable, (await Provider.CreateCheckoutAsync(request, "", Token)).Outcome);
        Assert.Equal(BillingOutcomes.Unavailable, (await Provider.CancelCheckoutAsync("cs_1", null!, Token)).Outcome);
    }
}
