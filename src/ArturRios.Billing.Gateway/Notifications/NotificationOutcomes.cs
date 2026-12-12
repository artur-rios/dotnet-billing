namespace ArturRios.Billing.Gateway;

/// <summary>How reading a company's notification ended.</summary>
public enum NotificationOutcomes
{
    /// <summary>The notification verified and reads as one gateway event.</summary>
    Accepted,

    /// <summary>
    /// The signature, or the company's equivalent check, is missing, malformed, wrong or stale; the body was not
    /// parsed.
    /// </summary>
    Refused,

    /// <summary>The notification verified, but is of a kind <see cref="GatewayEventTypes"/> does not cover.</summary>
    Ignored,

    /// <summary>
    /// The notification could not be verified now, such as when the company signs nothing and could not be reached to
    /// read the object back; the engine answers so the company sends it again.
    /// </summary>
    Unavailable
}
