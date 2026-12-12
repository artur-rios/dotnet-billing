namespace ArturRios.Billing.Gateway;

/// <summary>A Pix payment the company started, with what to show the customer.</summary>
public sealed record PixCharge
{
    /// <summary>
    /// The company's payment id, read with <see cref="IPaymentGateway.GetPaymentAsync"/> and named by the gateway
    /// events.
    /// </summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string PaymentId
    {
        get;
        init => field = Guard.NotBlank(value, nameof(PaymentId));
    }

    /// <summary>The copy-and-paste code, also encoded in the QR code.</summary>
    /// <exception cref="ArgumentException">Set to null, empty or white space.</exception>
    public required string QrCodePayload
    {
        get;
        init => field = Guard.NotBlank(value, nameof(QrCodePayload));
    }

    /// <summary>An image of the QR code, when the company hosts one.</summary>
    public Uri? QrCodeImage { get; init; }

    /// <summary>When the company stops accepting the payment.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }
}
