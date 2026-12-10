# ArturRios.Billing

`ArturRios.Billing` is a provider-neutral billing contract for .NET. It defines one interface,
`IBillingProvider`, for selling subscriptions and one-off purchases, together with the neutral
records and enums that cross it, a null provider for when billing is off, and the small helpers
every provider needs. Each payment provider implements the contract in its own package, and an app
picks one at start-up, so changing provider means changing a package and its settings, not the app.

The package is an extraction, not a new design: its starting point is Heimdall's billing seam
(`heimdall-api`, branch `develop`, commit `fe19831e`), made app-neutral and extended with what the
next apps need.

> **Status:** specification complete, implementation not started. There is no code yet: this
> repository holds the specification, and `ArturRios.Billing` is not on nuget.org until its first
> release, `0.1.0`.

## What it does

- Defines `IBillingProvider`: start a checkout, read and cancel it, change a subscription's plan or
  quantity, cancel a subscription, read whether the provider canceled it, open the customer portal,
  read prices, and read a webhook.
- Sells **subscriptions and one-off purchases**, with **trials**, **quantities (seats)** and
  **coupons**, from the first version.
- Offers **both checkout styles**: a provider-hosted page the customer is sent to, and an embedded
  checkout the app's own page opens. The app chooses, on each checkout, among the styles its
  provider supports.
- Takes the app's own **coupon codes**, mapped to each provider's discount ids in a setting, and can
  let the customer enter a code on the checkout page.
- Reports **trials** configured on the provider's prices or products.
- Carries the app's own identifier as an opaque `string Reference`, and **signs it**, so an event is
  credited to a reference only when its proof verifies, whichever provider sent it.
- Reports **every subscription status** the providers document, through a neutral state that covers
  all of them, the provider's raw status, and whether the subscription is set to cancel at the end
  of its period.
- Reports how a checkout cancellation ended — canceled, already expired, already paid, or not
  cancelable before a given expiry — instead of a bare yes or no.
- Returns **results, not exceptions**: every provider call answers Ok, Rejected (with the provider's
  error code) or Unavailable.
- Provides `NullBillingProvider`, for when billing is off.
- Provides shared helpers: reading settings under an app-chosen prefix, reading the plan map and the
  coupon map from one setting each, constant-time signature comparison, and a webhook header
  dictionary that ignores case.

## What it doesn't do

- **Store anything.** Subscriptions, customers, checkouts and the ledger of processed webhook events
  stay in each app.
- **Act on events.** Reading a webhook authenticates it and maps it to a neutral event; what happens
  next is the app's job. The webhook controller stays in the app.
- **Hold billing policy.** Grace and deletion periods, the scheduled billing pass, which plans exist
  and what they allow, and Heimdall's `BillingOptions` stay in each app. So does a cache of prices
  such as Heimdall's `IPlanPrices`.
- **Provide a UI.** Heimdall's Flutter `HostedCheckout` could become a Dart package later; that is
  separate work, not this repository.
- **Talk to a provider.** This package makes no network call; the provider packages do.
- **Move Heimdall onto the packages.** That happens in `heimdall-api`, in its own session.

## Family

`ArturRios.Billing` is one package of five, each in its own repository on Forgejo:

| Repository | Package | Role |
|---|---|---|
| [`dotnet-billing`](https://git.techcraftsmen.net/artur-rios/dotnet-billing) | `ArturRios.Billing` | The contract: interface, neutral types, null provider and shared helpers |
| [`dotnet-billing-testing`](https://git.techcraftsmen.net/artur-rios/dotnet-billing-testing) | `ArturRios.Billing.Testing` | The conformance kit every provider's tests run |
| [`dotnet-billing-paddle`](https://git.techcraftsmen.net/artur-rios/dotnet-billing-paddle) | `ArturRios.Billing.Paddle` | Paddle Billing, merchant of record; extracted from Heimdall |
| [`dotnet-billing-polar`](https://git.techcraftsmen.net/artur-rios/dotnet-billing-polar) | `ArturRios.Billing.Polar` | Polar, merchant of record |
| [`dotnet-billing-stripe`](https://git.techcraftsmen.net/artur-rios/dotnet-billing-stripe) | `ArturRios.Billing.Stripe` | Stripe, as the seller or with Managed Payments |

They are built in that order: the contract first, then the conformance kit, then the Paddle package,
which sets the pattern, and then Polar and Stripe.

## Specifications

The package is specified before it is built. Start with the `initial/` documents for context, then
the `requirements/` documents for the normative detail.

| Document | What's in it |
|---|---|
| [Brainstorm](docs/initial/Brainstorm.md) | The original free-form notes this package grew from. |
| [Project Overview](docs/initial/Project%20Overview.md) | What the package is, who it's for, and how success is measured. |
| [Technology Stack](docs/initial/Technology%20Stack.md) | The informal stack decisions. |
| [Workflow](docs/initial/Workflow.md) | How one use case is delivered, step by step. |
| [Business Rules](docs/initial/Business%20Rules.md) | Domain entities, relationships, and the `BR-xx` rules. |
| [Vision Document](docs/requirements/Vision%20Document.md) | Stakeholders, positioning, and the `F-xx` features. |
| [System Requirements Document](docs/requirements/System%20Requirements%20Document.md) | The `FR-<AREA>-xx` and `NFR-xx` requirements, the public API, and traceability. |
| [Use Case Specification Document](docs/requirements/Use%20Case%20Specification%20Document.md) | The `UC-xx` use cases, their flows, and their `AF-xx` alternatives. |
| [Development Workflow Document](docs/requirements/Development%20Workflow%20Document.md) | The normative branch pattern, issue lifecycle, and Definition of Done. |
| [Testing Specification Document](docs/requirements/Testing%20Specification%20Document.md) | How tests are written, named, and run. |
| [Technology Stack Document](docs/requirements/Technology%20Stack%20Document.md) | The single source of truth for every technology and version. |
| [Operations & Infrastructure Document](docs/requirements/Operations%20%26%20Infrastructure%20Document.md) | Layout, configuration, logging, CI, and the `IR-xx` platform requirements. |

## Installation

Prerequisites: the .NET SDK listed in the [Technology Stack
Document](docs/requirements/Technology%20Stack%20Document.md).

Once `0.1.0` is published, add the package from nuget.org:

```bash
dotnet add package ArturRios.Billing
```

An app codes against `IBillingProvider` and registers one provider package at start-up. With billing
off, it registers the null provider, which answers every call `Unavailable`:

```csharp
services.AddNullBilling();
```

## Testing

To work on the package itself, clone it from Forgejo:

```bash
git clone https://git.techcraftsmen.net/artur-rios/dotnet-billing.git
cd dotnet-billing
```

`dotnet test src/ArturRios.Billing.sln` runs the suite described in the [Testing Specification
Document](docs/requirements/Testing%20Specification%20Document.md):

```bash
dotnet test src/ArturRios.Billing.sln
```

Every test carries a `Category` trait, so each kind can be run on its own:

| Kind | Command |
|---|---|
| Unit | `dotnet test src/ArturRios.Billing.sln --filter "Category=Unit"` |

The suite covers unit tests. Every use case is expected to ship with its tests before its pull
request is opened.

## Roadmap

| Milestone | Delivers | Depends on | Issues | Status |
|---|---|---|---|---|
| [M-01 — Foundation](https://git.techcraftsmen.net/artur-rios/dotnet-billing/milestone/101) | The repository, solution, test project, CI scripts, `yggdrasil.yml` and documentation site (IR-01 to IR-13). | — | 1 | 0 / 1 closed |
| [M-02 — The contract](https://git.techcraftsmen.net/artur-rios/dotnet-billing/milestone/102) | An app can code against `IBillingProvider`, its neutral records, states and results, validate a checkout request, and run with billing off. | M-01 | 3 | 0 / 3 closed |
| [M-03 — Provider building blocks](https://git.techcraftsmen.net/artur-rios/dotnet-billing/milestone/103) | A provider package has everything it shares with the others: reference signing, settings under a prefix, the plan and coupon maps, and safe webhook authentication. | M-01, M-02 | 5 | 0 / 5 closed |

The counts are as of when the milestones were created. The milestone pages on Forgejo are the live
view.

## Backlog

### M-01 — Foundation

| Issue | Work | Spec | Status |
|---|---|---|---|
| [#1](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/1) | Project scaffold and initial infrastructure | [Operations & Infrastructure](docs/requirements/Operations%20%26%20Infrastructure%20Document.md) | open |

### M-02 — The contract

| Issue | Work | Spec | Status |
|---|---|---|---|
| [#2](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/2) | UC-01 — Express a provider call's result | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |
| [#3](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/3) | UC-02 — Validate a checkout request | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |
| [#4](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/4) | UC-08 — Run with billing off | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |

### M-03 — Provider building blocks

| Issue | Work | Spec | Status |
|---|---|---|---|
| [#5](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/5) | UC-03 — Sign and verify a reference | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |
| [#6](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/6) | UC-04 — Read settings under a prefix | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |
| [#7](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/7) | UC-05 — Read a plan map | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |
| [#8](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/8) | UC-06 — Read a coupon map | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |
| [#9](https://git.techcraftsmen.net/artur-rios/dotnet-billing/issues/9) | UC-07 — Authenticate webhooks safely | [Use Case Specification](docs/requirements/Use%20Case%20Specification%20Document.md) | open |

## Contributing

One use case = one branch = one issue = one pull request. The full process — branch naming, issue
status lifecycle, the testing gate, and the Definition of Done — is in the [Development Workflow
Document](docs/requirements/Development%20Workflow%20Document.md).

The home of this repository is Forgejo, at https://git.techcraftsmen.net/artur-rios/dotnet-billing.
A GitHub mirror, when there is one, is read-only.

## Versioning

Releases follow [Semantic Versioning](https://semver.org/), starting at `0.1.0`, and notable changes
are recorded in `CHANGELOG.md` ([Keep a Changelog](https://keepachangelog.com/)). A release is
published to nuget.org as `ArturRios.Billing` by the owner's version tag.

## Legal Details

This project is licensed under the Artur Rios Attribution License, whose `LICENSE` file arrives with
the foundation issue. It is free and open source: you may view, use, fork, modify, and extend it,
provided you credit the author, Artur Rios, with a link to
[artur-rios.tech](https://artur-rios.tech) or
[github.com/artur-rios](https://github.com/artur-rios).
