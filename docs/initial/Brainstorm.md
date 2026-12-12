# ArturRios.Billing — brainstorm

> Status: **idea only, no code yet.** Written on 2026-12-10, at the start of the project, so that a later session
> (human or Claude) can pick the work up. Nothing here is decided until the owner confirms it. See
> [Open questions](#open-questions).

## The idea

A provider-neutral billing library for .NET: **one interface for selling subscriptions**, which each payment
provider implements in its own package. Apps code against `ArturRios.Billing` and pick a provider at start-up, so
changing provider means changing a package and its settings, not the app.

| Repository | Package | Role |
|---|---|---|
| `dotnet-billing` (this one) | `ArturRios.Billing` | The contract: interface, neutral types, null provider |
| `dotnet-billing-paddle` | `ArturRios.Billing.Paddle` | Paddle Billing (merchant of record) |
| `dotnet-billing-polar` | `ArturRios.Billing.Polar` | Polar (merchant of record) |
| `dotnet-billing-stripe` | `ArturRios.Billing.Stripe` | Stripe (the app is the merchant, unless Stripe's own merchant-of-record offer is used) |

## Why

- **Heimdall** (identity service, `heimdall-api` + `heimdall-ui`) already has a working billing seam with Paddle
  behind it. The owner will add payments to other apps too: Fortuna, Cerberus, Alexandria and possibly others,
  mostly .NET APIs with Flutter UIs. Copying Heimdall's billing into each one would mean several copies to fix.
- Paddle's domain review has rejected Heimdall several times. Having Polar and Stripe ready behind the same
  interface keeps the provider a switch rather than a rewrite.

## Where it comes from: Heimdall's billing seam

This package is an **extraction**, not a new design. The source of truth is `heimdall-api`, branch `develop`
(commit `fe19831e`, release 8.3.0, at the time of writing), in the local checkout at
`/mnt/hd/Repositories/heimdall-api`, or at <https://git.techcraftsmen.net/artur-rios/heimdall-api>:

- `src/Application/ArturRios.Heimdall.Shared/Billing/`:
  - `IBillingProvider.cs`: the interface.
  - `BillingResult.cs`: `BillingResult<T>`, with `BillingOutcomes`: Ok, Rejected and Unavailable.
  - `CheckoutRequest.cs`: plan code, cycle, account id and customer id.
  - `CheckoutSession.cs`: the session's id and URL.
  - `CheckoutStates.cs`: Open, Paid and Closed.
  - `PlanPrice.cs`: plan code, cycle, amount in minor units, currency.
  - `WebhookReading.cs`: Invalid, Unreadable, or an Event.
  - `BillingProviderEvent.cs`: `BillingProviderEvent` and `ProviderSubscription`.
  - `SubscriptionCancellationStates.cs`.
  - `NullBillingProvider.cs`: billing off; every call is Unavailable.
  - `IPlanPrices.cs`.
  - `BillingOptions.cs`. This one is Heimdall policy: grace and deletion days, and the `HEIMDALL_*` variables.
- `src/Domain/ArturRios.Heimdall.Domain/Enums/BillingCycles.cs` (Monthly, Yearly), and the `SubscriptionStates`
  enum (Active, PastDue, Ended). Both are used by the contract.
- `src/Presentation/ArturRios.Heimdall.WebApi/Registration/BillingRegistrationExtensions.cs`: the only place that
  picks a provider.
- `src/Presentation/ArturRios.Heimdall.WebApi/Controllers/BillingWebhookController.cs`: receives webhooks under
  `api/billing`, with the provider's name in the route.
- `src/Infrastructure/ArturRios.Heimdall.Billing.Paddle/`: the one implementation, which goes to
  `dotnet-billing-paddle`.

The interface today (`IBillingProvider`):

```csharp
string Name { get; }                                   // also the webhook route's {provider} segment
Task<BillingResult<CheckoutSession>> CreateCheckoutAsync(CheckoutRequest request, CancellationToken ct);
Task<BillingResult<CheckoutStates>> GetCheckoutStateAsync(string checkoutId, CancellationToken ct);
Task<BillingResult<bool>> CancelCheckoutAsync(string checkoutId, CancellationToken ct);
Task<BillingResult<bool>> ChangePlanAsync(string subscriptionId, string planCode, BillingCycles cycle, CancellationToken ct);
Task<BillingResult<bool>> CancelSubscriptionAsync(string subscriptionId, CancellationToken ct);
Task<BillingResult<SubscriptionCancellationStates>> GetSubscriptionStateAsync(string subscriptionId, CancellationToken ct);
Task<BillingResult<Uri>> CreatePortalSessionAsync(string customerId, string? subscriptionId, CancellationToken ct);
Task<BillingResult<IReadOnlyList<PlanPrice>>> GetPricesAsync(CancellationToken ct);
WebhookReading ReadWebhook(IReadOnlyDictionary<string, string> headers, string body, DateTimeOffset now);
```

## Scope

**In:**
- The interface, the neutral records and enums above, and `NullBillingProvider`.
- `BillingCycles` and `SubscriptionStates`, moved in from Heimdall's domain, so the package depends on no app.
- A generic correlation field in place of Heimdall's `Guid AccountId`. See the open questions.
- Small helpers every provider needs. Candidates: reading a plan-to-price-id map from one setting, constant-time
  signature comparison, and a webhook header dictionary that ignores case.
- Possibly a **conformance test kit** (`ArturRios.Billing.Testing`): one set of contract tests that each provider
  package runs against its own stubbed HTTP. That keeps the providers behaving alike, for example that a rejected
  call is `Rejected` and not an exception.

**Out (stays in each app):**
- Storing subscriptions, customers and checkouts. Heimdall keeps `BillingProvider`, `BillingCustomerId`,
  `BillingSubscriptionId` and the pending checkout on its `CustomerAccount`.
- The ledger of processed webhook events (Heimdall's `IBillingEventLedger`), the scheduled billing pass, grace and
  deletion policy, and the webhook controller.
- Which plans exist and what they allow.
- The UI checkout. Heimdall's Flutter `HostedCheckout` port (`heimdall-ui/lib/features/checkout/`) could become a
  **Dart package** later, but that is separate work, not this repository.

## Design notes and constraints

- **Provider settings must not be Heimdall's.** Each provider package registers with something like
  `AddPaddleBilling(services, read)`. Heimdall reads `HEIMDALL_PADDLE_*` variables today. The library should take an
  options object, or a variable prefix, so that Fortuna can use `FORTUNA_PADDLE_*`. Heimdall then keeps its names
  by passing its prefix.
- **Results, not exceptions.** Keep the `BillingResult<T>` style: Ok, Rejected (the provider said no, with an
  error code) or Unavailable (network, timeout, 5xx, misconfiguration). Callers branch on the outcome.
- **Webhooks are read, not handled.** `ReadWebhook` authenticates the request and maps it to a neutral event. Doing
  something with the event is the app's job. Keep `now` as a parameter so tests control the clock.
- **No logging of ids or secrets.** Heimdall removed `HttpClientFactory`'s default logging because it logs whole
  URLs, including customer and subscription ids. Keep that rule in every provider.
- **Target framework.** The other `ArturRios.*` libraries target .NET 10 (see `dotnet-jwt`). Match them.

## Open questions

Ask the owner these before writing code:

1. **Correlation id:** `Guid AccountId` → `string Reference`? Heimdall signs the account id into the checkout
   (`PaddleAccountProof`), so a forged checkout can't be credited to someone else's account. Should signing be a
   library feature for all providers?
2. **One-time payments:** does any of the next apps sell one-off purchases, or only subscriptions? The contract
   only has subscriptions today.
3. **Trials, quantities or seats, coupons:** needed now, or later?
4. **Conformance test kit:** a separate package (`ArturRios.Billing.Testing`), or a folder each provider copies?
5. **NuGet.org:** the other `dotnet-*` packages are published there. Publish these from the first version, or only
   once Heimdall has moved onto them? (The repos are public on Forgejo, with GitHub mirrors, like the others.)
6. **Order of work:** extract first and move Heimdall onto the packages, then add Polar and Stripe? That is the
   suggested order below.

## Suggested plan

1. **This repository:** scaffold it like `dotnet-jwt`, port the contract, and write unit tests for the records
   and `NullBillingProvider`. Release `0.1.0`.
2. **`dotnet-billing-paddle`:** port Heimdall's Paddle project and its tests (see that repo's brainstorm). Release
   `0.1.0`.
3. **Heimdall:** replace `ArturRios.Heimdall.Shared/Billing` and `ArturRios.Heimdall.Billing.Paddle` with the
   packages, in a `heimdall-api` feature branch. Its full test suite, including the Paddle webhook end-to-end tests,
   proves the extraction.
4. **`dotnet-billing-polar` and `dotnet-billing-stripe`:** implement against the stable contract.
5. **Later:** a Dart package for the Flutter checkout port, if the other apps use Flutter.

## Instructions for the next session

You are picking this up cold. Do this:

1. **Read first:** this file, the brainstorms of the three sibling repos (`/mnt/hd/Repositories/dotnet-billing-*`),
   and the Heimdall sources listed above, from `heimdall-api`'s `develop`. Run `git fetch` first: the local checkout
   may be behind.
2. **Ask the open questions** above. Don't guess the answers into code.
3. **Copy the house conventions from `/mnt/hd/Repositories/dotnet-jwt`:**
   - the layout: `src/ArturRios.<Name>.csproj`, `tests/`, `ci/`, `yggdrasil.yml`, `CONTRIBUTING.md`,
     `CHANGELOG.md` (Keep a Changelog), `LICENSE` (Artur Rios Attribution License), `.editorconfig`, `renovate.json`,
     and the Hugo docs site under `docs/`;
   - branches: `main` and `develop`, `feature/` and `fix/` branches merged by pull request into `develop`, and
     `release/x.y.z` into `main`;
   - Conventional Commits with lowercase subjects.

   Only `main` exists so far, holding this file. Create `develop` from it before the first feature.
4. **Hosting:** the home is Forgejo, at <https://git.techcraftsmen.net/artur-rios/dotnet-billing> (remote `origin`).
   GitHub mirrors are read-only and added later. To open or merge pull requests through Forgejo's API, use the
   owner's token at `~/.config/forgejo-claude-token`, only as
   `-H "Authorization: token $(cat ~/.config/forgejo-claude-token)"`. Never print it, and never read stored git
   credentials. `git push` works with the configured credentials.
5. **CI and NuGet publishing** come from the owner's yggdrasil catalog (its `catalog.yaml` and `yggdrasil.yml`, as in
   `dotnet-jwt`). Adding these repos there is the owner's step, or a change in the yggdrasil repository. Ask before
   touching it.
6. **Keep this file** as the record of the starting point. Write decisions into `CHANGELOG.md`, the README and the
   docs site, not here.

## Decided on 2026-12-12

Paddle has not approved Heimdall, Polar cannot pay out to sellers in Brazil, and Stripe's Managed
Payments is not open to them. Billing starts with **Stripe, the owner as the seller**, run by
**Moneta**, the owner's own billing system, built on this family. The design is in `moneta-docs`:
[Stripe-first billing](https://git.techcraftsmen.net/artur-rios/moneta-docs/src/branch/develop/docs/superpowers/specs/2026-12-12-stripe-first-billing-design.md).

- **A second contract, `ArturRios.Billing.Gateway`**, shipped from this repository as a second
  package. `IBillingProvider` leaves the subscription at the provider; a billing engine such as
  Moneta owns its subscriptions and needs a payment company only to take cards in the company's own
  fields, charge saved methods, start Pix payments, refund and read notifications. That is
  `IPaymentGateway`, split by capability: `ICardGateway`, `IPixGateway` and, optionally,
  `IPixAutomaticoGateway`.
- **Prices in several currencies.** `Price` carries one amount per currency it is sold in, so an app
  selling in BRL and USD reads both; the currency is settled at checkout.
- **A new build order:** this repository's two packages, then the conformance kit
  (`dotnet-billing-testing`), then the Stripe gateway package (`dotnet-billing-stripe`), then Moneta,
  then `ArturRios.Billing.Moneta` (an `IBillingProvider` over Moneta's API, in `dotnet-billing-moneta`),
  then Heimdall. Paddle, Polar and Stripe Billing as `IBillingProvider` come later.
- **Moneta is the gateway contract's first consumer**, and Heimdall reaches Moneta through
  `IBillingProvider`, so an app still switches provider by package and settings.

