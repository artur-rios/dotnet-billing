namespace ArturRios.Billing.Gateway;

/// <summary>
/// A gateway that takes Pix: the customer pays a QR code, or its copy-and-paste code, in their bank app, in BRL only.
/// </summary>
public interface IPixGateway : IPaymentGateway
{
    /// <summary>
    /// Starts a Pix payment and returns the QR code payload to show the customer. The payment is confirmed only by a
    /// gateway event or <see cref="IPaymentGateway.GetPaymentAsync"/>, never by this call; one the customer never pays
    /// the company expires, and its event reads as PaymentFailed.
    /// </summary>
    /// <param name="request">The amount in BRL, the engine's reference, the expiry and the engine's idempotency key.</param>
    /// <param name="cancellationToken">The caller's token; cancelling it is the only way the call throws.</param>
    /// <returns>
    /// Succeeded with the <see cref="PixCharge"/>; Declined with a <see cref="GatewayErrorCodes"/> code, such as
    /// <see cref="GatewayErrorCodes.PixCurrencyInvalid"/> for an amount not in BRL, or with the company's code, such as
    /// for an expiry already past; or Unavailable.
    /// </returns>
    Task<GatewayResult<PixCharge>> StartPixPaymentAsync(PixChargeRequest request, CancellationToken cancellationToken);
}
