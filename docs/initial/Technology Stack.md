# Technology Stack — ArturRios.Billing

## Platform & Language

C# on .NET 10 (`net10.0`), matching the other `ArturRios.*` libraries (see `dotnet-jwt`). The SDK is
the one the owner's yggdrasil CI images pin.

## Application Type

Two class libraries, shipped as two NuGet packages from one solution, at one version and from one
release tag:

- `ArturRios.Billing` holds the provider contract (interface, neutral records and enums),
  `NullBillingProvider`, the reference-signing feature and the shared helpers.
- `ArturRios.Billing.Gateway` holds the payment-gateway contract (`IPaymentGateway` and its method
  interfaces, records, results and the request validator). It references `ArturRios.Billing` for the
  shared helpers; `ArturRios.Billing` never references it.

The provider packages, the gateway packages and the conformance kit live in their own repositories and
reference these.

## Data Storage

None. The library keeps no state; every record of a customer, subscription, checkout or processed
event stays in the consuming app.

## Data Access

None.

## Authentication

The library has no users or roles. Two cryptographic checks stand in for authentication, and both are
part of the contract:

- **Webhook authenticity** — each provider verifies its own signature scheme; the core supplies the
  constant-time comparison they share.
- **Reference proof** — the core signs the app's `Reference` with an HMAC-SHA256 under a key derived
  from the provider's webhook secret, and verifies it when an event comes back.

## Testing

xUnit v3, with tests tagged `[Trait("Category", "Unit")]` and named Given-When-Then, as in
`dotnet-jwt`. One test project per package: the provider contract's covers the records,
`NullBillingProvider`, reference signing and the helpers; the gateway contract's covers its records,
results and request validator. Provider behaviour is tested by the conformance kit (`dotnet-billing-testing`), which each
provider package runs.

## External Dependencies

None at run time: the core makes no network call. It builds on the .NET extension abstractions the
providers register with — dependency injection and configuration reading — and on .NET's own
cryptography for HMAC-SHA256.

## Deployment

- Both packages published to **nuget.org** from `0.1.0`, by the owner's one version tag, through the yggdrasil catalog's
  `publish.nuget` step, as `dotnet-jwt` does.
- CI on Jenkins through the repository's `yggdrasil.yml`. Adding the repository to the yggdrasil
  catalog is the owner's step.
- A Hugo documentation site under `docs/`, deployed like `dotnet-jwt`'s.
- Home on Forgejo (`git.techcraftsmen.net/artur-rios/dotnet-billing`); the GitHub mirror is read-only
  and set up by the owner.
