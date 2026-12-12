namespace ArturRios.Billing.Gateway;

/// <summary>A refund at the company, as a gateway call reads it.</summary>
public sealed record GatewayRefund
{
    /// <summary>The company's refund id.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string RefundId
    {
        get;
        init => field = Guard.NotBlank(value, nameof(RefundId));
    }

    /// <summary>The company's id for the payment refunded.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string PaymentId
    {
        get;
        init => field = Guard.NotBlank(value, nameof(PaymentId));
    }

    /// <summary>What was refunded; greater than zero.</summary>
    /// <exception cref="ArgumentNullException">Set to null.</exception>
    /// <exception cref="ArgumentException">Set to zero.</exception>
    public required Money Amount
    {
        get;
        init => field = Guard.PositiveAmount(value, nameof(Amount));
    }

    /// <summary>The refund's state at the company.</summary>
    public required GatewayRefundStates State { get; init; }
}
