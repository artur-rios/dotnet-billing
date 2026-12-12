namespace ArturRios.Billing.Gateway;

/// <summary>
/// The library error codes the gateway contract uses, each starting with <c>billing.</c>: the system's own, never a
/// company's.
/// </summary>
public static class GatewayErrorCodes
{
    /// <summary>A credential field is missing, empty or malformed; the message names the field, never its value.</summary>
    public const string CredentialsInvalid = "billing.credentials_invalid";
}
