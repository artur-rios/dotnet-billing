namespace ArturRios.Billing.Gateway.Tests.Records;

/// <summary>Valid gateway records for tests to start from.</summary>
internal static class GatewayFixtures
{
    public static readonly IReadOnlySet<string> Currencies = new HashSet<string> { "BRL", "USD" };

    public static SavedMethod Method() => new()
    {
        Token = "pm_1",
        CustomerToken = "cus_1",
        Brand = "visa",
        Last4 = "4242",
        ExpiryMonth = 12,
        ExpiryYear = 2030,
        IssuerCountry = "BR"
    };

    public static GatewayPayment Payment(GatewayPaymentStates state = GatewayPaymentStates.Succeeded) => new()
    {
        PaymentId = "pi_1",
        Amount = new Money(1990, "BRL"),
        State = state
    };

    public static CardEntryRequest Entry(CardEntryModes mode = CardEntryModes.Pay, long amount = 1990,
        string currency = "BRL") => new()
        {
            Amount = new Money(amount, currency),
            Mode = mode,
            Reference = "bill-42"
        };

    public static CardConfirmationRequest Confirmation(CardEntryModes mode = CardEntryModes.Pay, long amount = 1990,
        string currency = "BRL") => new()
        {
            EntryToken = "pm_tok_1",
            Amount = new Money(amount, currency),
            Mode = mode,
            Reference = "bill-42",
            IdempotencyKey = "confirm-bill-42"
        };

    public static SavedMethodCharge Charge(long amount = 1990, string currency = "BRL") => new()
    {
        MethodToken = "pm_1",
        CustomerToken = "cus_1",
        Amount = new Money(amount, currency),
        Reference = "bill-42",
        IdempotencyKey = "charge-bill-42"
    };

    public static readonly DateTimeOffset PixExpiry = new(2026, 12, 12, 18, 0, 0, TimeSpan.Zero);

    public static PixChargeRequest Pix(long amount = 4990, string currency = "BRL") => new()
    {
        Amount = new Money(amount, currency),
        Reference = "bill-42",
        ExpiresAt = PixExpiry,
        IdempotencyKey = "pix-bill-42"
    };

    public static RefundRequest Refund(long amount = 990, string currency = "BRL") => new()
    {
        PaymentId = "pi_1",
        Amount = new Money(amount, currency),
        IdempotencyKey = "refund-bill-42"
    };
}
