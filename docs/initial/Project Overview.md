# Project Overview — ArturRios.Billing

## What This Is

`ArturRios.Billing` is a provider-neutral billing contract for .NET. It defines one interface,
`IBillingProvider`, for selling subscriptions and one-off purchases, together with the neutral records
and enums that cross it, a null provider for when billing is off, and the small helpers every provider
needs. Each payment provider implements the contract in its own package (`ArturRios.Billing.Paddle`,
`ArturRios.Billing.Polar`, `ArturRios.Billing.Stripe`), and a separate conformance kit
(`ArturRios.Billing.Testing`) checks that they all behave alike. An app codes against this package and
picks a provider at start-up, so changing provider means changing a package and its settings, not the
app.

The repository also ships a second package, **`ArturRios.Billing.Gateway`**: the contract a
**billing engine** — an app that runs plans, renewals and retries itself, such as Moneta — uses to
reach a payment company only to move money. `IPaymentGateway` takes cards in the company's own
fields, charges saved methods, starts Pix payments, refunds, and reads the company's notifications;
each company implements it in its own package (`ArturRios.Billing.Stripe.Gateway` first).

The provider contract is an **extraction**, not a new design: its starting point is Heimdall's billing seam
(`heimdall-api`, branch `develop`, commit `fe19831e`, release 8.3.0), made app-neutral and extended
with what the next apps need.

## The Problem

- **Heimdall's billing works, but only for Heimdall.** The owner is adding payments to other apps
  (Fortuna, Cerberus and others). Copying Heimdall's billing into each one would leave several copies
  of the same code to fix.
- **One provider is a single point of failure.** Paddle's domain review has rejected Heimdall several
  times. With Polar and Stripe ready behind the same interface, the provider becomes a setting rather
  than a rewrite.
- **Heimdall's contract carries Heimdall's assumptions.** It names a `Guid AccountId`, collapses every
  provider status into three states, sells only subscriptions, and reads `HEIMDALL_*` variables. Other
  apps key their records by `Guid` or by `long`, sell different things, and need their own variable
  names.

## Who It's For

| Consumer | What it needs from the package |
|---|---|
| **Heimdall** (`heimdall-api`) | The first consumer: its billing seam is where the contract comes from. It moves onto the packages in its own session, outside this repository's work. |
| **The owner's other .NET APIs** (Fortuna, Cerberus and the ones after them) | Subscriptions and one-off purchases behind one interface, with their own setting names and their own record ids. Their UIs are Flutter apps. |
| **The provider packages** (`dotnet-billing-paddle`, `-polar`, `-stripe`) | The interface to implement, the neutral types to map to, and the shared helpers. |
| **The conformance kit** (`dotnet-billing-testing`) | The contracts it tests every provider and gateway against. |
| **Moneta** (`moneta-api`) | The first billing engine: `IPaymentGateway` and its method interfaces, with one gateway package per payment company. |
| **The gateway packages** (`ArturRios.Billing.Stripe.Gateway` first; Pagar.me, PagBank and PayPal later) | The gateway interfaces to implement and the neutral types to map to. |

## What It Does

- Defines `IBillingProvider`: start a checkout, read and cancel it, change a subscription's plan or
  quantity, cancel a subscription, read whether the provider canceled it, open the customer portal,
  read prices, and read a webhook.
- Sells **subscriptions and one-off purchases**, with **trials**, **quantities (seats)** and
  **coupons**, from the first version.
- Offers **both checkout styles**: a provider-hosted page the customer is sent to, and an embedded
  checkout the app's own page opens. The app chooses, on each checkout, among the styles its provider
  supports.
- Takes the app's own **coupon codes**, mapped to each provider's discount ids in a setting, and can let
  the customer enter a code on the checkout page.
- Reports **trials** configured on the provider's prices or products.
- Carries the app's own identifier as an opaque `string Reference`, and **signs it**, so an event is
  credited to a reference only when its proof verifies, whichever provider sent it.
- Reports **every subscription status** the providers document, through a neutral state that covers
  all of them, the provider's raw status, and whether the subscription is set to cancel at the end of
  its period.
- Reports how a checkout cancellation ended — canceled, already expired, already paid, or not
  cancelable before a given expiry — instead of a bare yes or no.
- Returns **results, not exceptions**: every provider call answers Ok, Rejected (with the provider's
  error code) or Unavailable.
- Provides `NullBillingProvider`, for when billing is off.
- Lets a **price** carry one amount per currency, so an app selling in BRL and USD reads both.
- In `ArturRios.Billing.Gateway`, defines **`IPaymentGateway`** and its method interfaces —
  `ICardGateway`, `IPixGateway` and `IPixAutomaticoGateway` — with results that tell a decline from a
  company failure and from a step only the customer can take, idempotency keys on every call that moves
  money, no card data beyond the company's token, and verified, neutral notifications.
- Provides shared helpers: reading settings under an app-chosen prefix, reading the plan map and the
  coupon map from one setting each, constant-time signature comparison, and a webhook header
  dictionary that ignores case.

## What It Doesn't Do

- **Store anything.** Subscriptions, customers, checkouts and the ledger of processed webhook events
  stay in each app.
- **Act on events.** Reading a webhook authenticates it and maps it to a neutral event; what happens
  next is the app's job. The webhook controller stays in the app.
- **Hold billing policy.** Grace and deletion periods, the scheduled billing pass, which plans exist and
  what they allow, and Heimdall's `BillingOptions` stay in each app. So does a cache of prices such as
  Heimdall's `IPlanPrices`.
- **Provide a UI.** Heimdall's Flutter `HostedCheckout` could become a Dart package later; that is
  separate work, not this repository.
- **Talk to a provider or a company.** Neither package makes a network call; the provider and
  gateway packages do.
- **Run a billing engine.** Renewals, retries, fallback between companies and every other payment
  policy stay in the engine (Moneta).
- **Move Heimdall onto the packages.** That happens in `heimdall-api`, in its own session.

## How Success Is Measured

- The package depends on no app: no Heimdall name, type, variable or plan code survives in it.
- The Paddle, Polar and Stripe packages implement the contract, and each passes the conformance kit.
- `0.1.0` of both packages is published on nuget.org with every capability above.
- `ArturRios.Billing.Stripe.Gateway` implements the gateway contract and passes the gateway
  conformance kit, and Moneta runs on it with no Stripe type outside that package.
- An app can switch provider by changing the package it registers and its settings, with no change to
  the code that calls `IBillingProvider`.
