namespace ArturRios.Billing.Gateway;

/// <summary>How a gateway call ended, and what the billing engine may do next.</summary>
public enum GatewayOutcomes
{
    /// <summary>The company did what was asked, and the result carries what it produced.</summary>
    Succeeded,

    /// <summary>
    /// The request was refused, by the card's issuer, by the company, or by the library before calling it, and the
    /// result carries the refuser's code. A Declined request is never retried unchanged, nor sent to another company:
    /// it would be refused again, and only the customer or the engine changing the request can help.
    /// </summary>
    Declined,

    /// <summary>
    /// Only the customer can go on, such as with a 3-D Secure step. The result carries what the company's browser
    /// library needs to run that step; the engine waits for the customer, then reads the outcome back.
    /// </summary>
    NeedsCustomer,

    /// <summary>
    /// The company could not answer: the network failed, the call timed out, the company was rate limiting or
    /// answered 5xx-class or with something it does not document.
    /// <para>
    /// When <see cref="GatewayResult{T}.OutcomeUnknown"/> is false, the request never reached the company or was
    /// refused before it acted, and the engine may retry it or send it to another company or method. When it is true,
    /// from a call that moves money or saves a card, the company may have acted: the engine first settles what
    /// happened, by repeating the call with the same idempotency key, by the company's event, or with
    /// <see cref="IPaymentGateway.FindPaymentAsync"/>, and charges the bill nowhere else until it knows.
    /// </para>
    /// </summary>
    Unavailable
}
