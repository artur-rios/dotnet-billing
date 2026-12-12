namespace ArturRios.Billing;

/// <summary>How a provider call ended.</summary>
public enum BillingOutcomes
{
    /// <summary>The call succeeded and its result carries a value.</summary>
    Ok,

    /// <summary>
    /// The request was refused, by the provider (a 4xx-class answer) or by the library before any provider call.
    /// Sending it again unchanged will be refused again.
    /// </summary>
    Rejected,

    /// <summary>
    /// The call may succeed if tried again later: the network failed, the call timed out, the provider answered
    /// 5xx-class or with something it does not document, or the provider package is misconfigured.
    /// </summary>
    Unavailable
}
