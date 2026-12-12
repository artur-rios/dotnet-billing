namespace ArturRios.Billing.Gateway;

/// <summary>
/// Creates a company's gateway for one account at run time, from that account's credentials, for an engine that holds
/// several accounts at the company.
/// </summary>
public interface IPaymentGatewayFactory
{
    /// <summary>The company whose gateways it creates; each gateway's <see cref="IPaymentGateway.Company"/> equals it.</summary>
    string Company { get; }

    /// <summary>
    /// The credential fields an account needs, and which of them are secret, so the engine can ask the account's owner
    /// for them without knowing the company.
    /// </summary>
    IReadOnlyList<GatewayCredentialField> CredentialFields { get; }

    /// <summary>Creates the gateway for the account the credentials name.</summary>
    /// <remarks>
    /// It makes no network call, so it cannot tell whether the company accepts the credentials: the engine checks them
    /// with the company through the created gateway's <see cref="IPaymentGateway.CheckCredentialsAsync"/>.
    /// </remarks>
    /// <param name="credentials">The account's credentials, under the names <see cref="CredentialFields"/> gives.</param>
    /// <returns>
    /// Succeeded with the account's gateway, whose <see cref="IPaymentGateway.Company"/> equals <see cref="Company"/>;
    /// or Declined with <see cref="GatewayErrorCodes.CredentialsInvalid"/> for a field that is missing, empty or
    /// malformed, its message naming the field and never its value.
    /// </returns>
    GatewayResult<IPaymentGateway> Create(IReadOnlyDictionary<string, string> credentials);
}
