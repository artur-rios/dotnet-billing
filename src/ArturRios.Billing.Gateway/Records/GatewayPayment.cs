namespace ArturRios.Billing.Gateway;

/// <summary>A payment at the company, as a gateway call reads it.</summary>
/// <remarks>
/// A charge answered Succeeded may carry a payment still <see cref="GatewayPaymentStates.Pending"/>, which only a
/// gateway event or <see cref="IPaymentGateway.GetPaymentAsync"/> settles.
/// </remarks>
public sealed record GatewayPayment
{
    /// <summary>The company's payment id.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string PaymentId
    {
        get;
        init => field = Guard.NotBlank(value, nameof(PaymentId));
    }

    /// <summary>What the payment is for; greater than zero.</summary>
    /// <exception cref="ArgumentNullException">Set to null.</exception>
    /// <exception cref="ArgumentException">Set to zero.</exception>
    public required Money Amount
    {
        get;
        init => field = Guard.PositiveAmount(value, nameof(Amount));
    }

    /// <summary>The payment's state at the company.</summary>
    public required GatewayPaymentStates State { get; init; }

    /// <summary>The saved method charged, when there is one.</summary>
    public string? MethodToken { get; init; }
}
