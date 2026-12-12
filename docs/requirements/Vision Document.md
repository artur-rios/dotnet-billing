# Vision Document — ArturRios.Billing

## 1. Introduction

### 1.1 Purpose

This document establishes the vision for **ArturRios.Billing**: a provider-neutral billing contract
for .NET. It defines one interface, `IBillingProvider`, for selling subscriptions and one-off
purchases, the neutral records and enums that cross it, a null provider for when billing is off, and
the helpers every provider package needs. Each payment provider implements the contract in its own
package, and a conformance kit holds them all to it.

A second package, **ArturRios.Billing.Gateway**, defines the payment-gateway contract a **billing
engine** uses — an app, such as Moneta, that owns its subscriptions and needs a payment company only to
move money: `IPaymentGateway` and its method interfaces for cards, Pix and Pix Automático.

### 1.2 Scope

**In scope:**

- The `IBillingProvider` interface and its result model, `BillingResult<T>`.
- The neutral records and enums: checkout requests, sessions, states and cancellations;
  subscriptions, purchases, prices, billing events and webhook readings.
- Validation of checkout requests before any provider call, with the library's own error codes.
- Signing and verifying the app's reference.
- Reading provider settings under an app-chosen prefix, the plan map and the coupon map.
- Webhook helpers: constant-time comparison, case-insensitive headers, timestamp tolerance.
- `NullBillingProvider`, for when billing is off.
- Prices in several currencies: one amount per currency a price is sold in.
- In `ArturRios.Billing.Gateway`: `IPaymentGateway`, `ICardGateway`, `IPixGateway` and
  `IPixAutomaticoGateway`; the gateway result model; card entry and confirmation, saved-method charges,
  Pix payments, refunds and payment reads; verified, neutral company notifications; and the request
  validator.

**Out of scope:**

- Storing anything: subscriptions, customers, checkouts and processed-event ledgers stay in each app.
- Acting on events: the webhook controller and what happens after an event stay in each app.
- Billing policy: grace and deletion periods, the billing pass, which plans exist and what they allow,
  and price caches such as Heimdall's `IPlanPrices`.
- Any UI, including the Flutter checkout.
- Network calls to a provider or a company: those are the provider and gateway packages'.
- A billing engine's policy: renewals, retries, fallback between companies, refunds' rules and every
  other decision stay in the engine (Moneta).
- Moving Heimdall, or any other app, onto the packages: each app does that in its own session.

### 1.3 Definitions and Acronyms

| Term | Definition |
| --- | --- |
| **App** | A .NET application that sells through the library, such as Heimdall or Fortuna. |
| **Provider** | A payment provider (Paddle, Polar, Stripe) behind `IBillingProvider`, implemented in its own package. |
| **Provider package** | `ArturRios.Billing.Paddle`, `ArturRios.Billing.Polar` or `ArturRios.Billing.Stripe`. |
| **Conformance kit** | `ArturRios.Billing.Testing`: the contract tests every provider package runs. |
| **Reference** | The app's own identifier for whoever is paying, as an opaque string of at most 200 characters. |
| **Reference proof** | The HMAC-SHA256 of a reference, sent with a checkout and returned in events, proving the app itself opened that checkout. |
| **Checkout** | A provider's payment page or session for one subscription or one one-off purchase. |
| **Checkout style** | Hosted (the customer is sent to the provider's page) or Embedded (the app's page opens the provider's checkout). |
| **Plan code** | The app's own name for a subscription plan, mapped per cycle to the provider's id. |
| **Product code** | The app's own name for a one-off product, mapped to the provider's id. |
| **Coupon code** | The app's own name for a discount, mapped to the provider's discount id. |
| **Plan map** | The setting that maps plan codes and cycles, and product codes, to provider ids. |
| **Coupon map** | The setting that maps coupon codes to provider discount ids. |
| **Billing result** | How a provider call ended: Ok, Rejected or Unavailable. |
| **Neutral state** | A provider-independent state of a subscription or checkout, mapped from the provider's raw status. |
| **Raw status** | The status string exactly as the provider reported it. |
| **Webhook reading** | What a provider made of a webhook request: Invalid, Unreadable, or an Event. |
| **Billing off** | An app running with `NullBillingProvider`, as if no provider were reachable. |
| **Minor units** | The smallest unit of a currency (cents), in which every amount is expressed. |
| **HMAC** | Hash-based message authentication code; here always HMAC-SHA256. |
| **Billing engine** | An app that runs billing itself — plans, renewals, retries — and calls `IPaymentGateway` only to move money; Moneta is the first. |
| **Payment gateway** | One payment company behind `IPaymentGateway`, implemented in a gateway package such as `ArturRios.Billing.Stripe.Gateway`. |
| **Gateway result** | How a gateway call ended: Succeeded, Declined, NeedsCustomer or Unavailable. |
| **Entry token** | The opaque value a company's browser library returns once the customer typed a card. |
| **Saved method** | A card saved at the company, known only by its token, brand, last four digits, expiry and issuing country. |

---

## 2. Problem Statement

Heimdall has a working billing seam with Paddle behind it, but it serves only Heimdall: its contract
names a `Guid AccountId`, folds every provider status into three states, sells only subscriptions, and
reads `HEIMDALL_*` variables. The owner is adding payments to other .NET APIs (Fortuna, Cerberus and the
ones after them), whose records are keyed by `Guid` or `long` and who sell different things. Copying
Heimdall's billing into each would leave several copies to fix.

Paddle's domain review has also rejected Heimdall several times. With only one provider implemented,
a rejection leaves an app nothing to switch to. A neutral contract with Paddle, Polar and Stripe behind
it turns the provider into a package and a set of settings.

On 2026-12-12 Paddle had still not approved Heimdall, Polar could not pay out to sellers in Brazil, and
Stripe's Managed Payments was not open to them. The owner's apps will therefore be billed by **Moneta**,
the owner's own billing engine, with Stripe moving the money. A billing engine needs a lower-level
contract than `IBillingProvider`: one that charges a saved card when the engine says so, instead of
leaving the subscription at the provider. Without it, Moneta would carry its own adapter per company,
and none could be reused.

---

## 3. Product Position Statement

| Attribute | Description |
| --- | --- |
| **For** | The owner's .NET APIs, and anyone on nuget.org who sells subscriptions or one-off purchases from .NET |
| **Who** | Need to take payments through a provider without tying their code to it |
| **The ArturRios.Billing** | Is a provider-neutral billing contract library |
| **That** | Lets an app sell through Paddle, Polar or Stripe behind one interface, with signed references, every provider status reported, and results instead of exceptions |
| **Unlike** | Copying Heimdall's Paddle seam into each app, or coding against one provider's API or SDK |
| **Our product** | Is extracted from a billing seam already running in production code, and holds every provider to the same behaviour through a shared conformance kit |

---

## 4. Stakeholders

| Stakeholder | Role | Concern |
| --- | --- | --- |
| Owner (Artur Rios) | Maintains the library family and the apps that use it | One billing seam to fix, and a provider that can be switched when a review fails. |
| App developers | Code against `IBillingProvider` | A small, stable contract; outcomes they can branch on; no provider type in their code. |
| Provider package authors | Implement the contract | Clear neutral types to map to, and shared helpers so each provider does not re-implement signing, settings or maps. |
| App operators | Configure an app's provider | Settings under the app's own prefix, and start-up failures that name the wrong setting without printing secrets. |
| Customers of the apps | Pay through a checkout | A checkout credited to the right account, and never to someone else's. |
| Billing engine authors (Moneta) | Call `IPaymentGateway` | Results that tell a decline from a company failure, idempotency on every money movement, no card data, and one interface per way to pay. |
| Gateway package authors | Implement the gateway contract | Neutral types to map each company's answers to. |
| nuget.org users | Use the published packages | A documented, versioned contract and provider packages that behave alike. |

---

## 5. High-Level Architecture

```mermaid
C4Context
    title ArturRios.Billing — Context Diagram

    Person(dev, "App developer", "Codes the app against IBillingProvider")
    System(app, "App", "A .NET API such as Heimdall or Fortuna")
    System(core, "ArturRios.Billing", "The contract, neutral types, helpers and the null provider")
    System(providers, "Provider packages", "Paddle, Polar and Stripe implementations of the contract")
    System(kit, "ArturRios.Billing.Testing", "Conformance tests every provider and gateway package runs")
    System(gw, "ArturRios.Billing.Gateway", "The payment-gateway contract for billing engines")
    System(gwp, "Gateway packages", "Stripe first; Pagar.me, PagBank and PayPal later")
    System(engine, "Billing engine", "Moneta")
    System_Ext(psp, "Payment provider", "Paddle, Polar or Stripe")

    Rel(dev, app, "Writes")
    Rel(app, core, "Calls IBillingProvider, registers a provider")
    Rel(providers, core, "Implement the contract, use the helpers")
    Rel(kit, core, "Tests the contract")
    Rel(providers, psp, "Call the API, read its webhooks")
    Rel(engine, gw, "Calls IPaymentGateway")
    Rel(gwp, gw, "Implement the gateway contract")
    Rel(gw, core, "Uses the shared helpers")
    Rel(gwp, psp, "Call the company, read its notifications")
```

---

## 6. Core Features

| ID | Feature | Description |
| --- | --- | --- |
| F-01 | Provider contract and results | `IBillingProvider` and `BillingResult<T>`: every call answers Ok, Rejected or Unavailable instead of throwing. |
| F-02 | Neutral states and records | Subscriptions, purchases, prices, checkout states and cancellations, events and webhook readings, covering every status the providers document. |
| F-03 | Checkout requests | Subscriptions and one-off purchases, quantities, coupons and both checkout styles, checked before any provider call. |
| F-04 | Signed references | The app's reference travels with an HMAC proof and is reported back only when the proof verifies. |
| F-05 | Provider settings and maps | Settings read under the app's prefix; the plan map and the coupon map, checked at start-up. |
| F-06 | Webhook authentication helpers | Constant-time comparison, case-insensitive headers and timestamp tolerance, shared by every provider. |
| F-07 | Billing off | `NullBillingProvider`, which answers every call Unavailable and reads every webhook as invalid. |
| F-08 | Payment-gateway contract | `ArturRios.Billing.Gateway`: `IPaymentGateway` and its card, Pix and Pix Automático interfaces, for a billing engine that owns its subscriptions; results that tell a decline from a company failure, idempotent money movements, no card data, and verified notifications. |
| F-09 | Prices in several currencies | A price carries one amount per currency it is sold in, so an app selling in BRL and USD reads both. |

---

## 7. Domain Model Overview

```mermaid
erDiagram
    CHECKOUT_REQUEST ||--o| CHECKOUT_SESSION : opens
    CHECKOUT_SESSION ||--|| CHECKOUT_STATUS : "stands at"
    CHECKOUT_SESSION ||--o| CHECKOUT_CANCELLATION : "cancel answers"
    BILLING_EVENT ||--o| PROVIDER_SUBSCRIPTION : about
    BILLING_EVENT ||--o| PROVIDER_PURCHASE : about
    WEBHOOK_READING ||--o| BILLING_EVENT : carries
    PLAN_MAP ||--o{ PRICE : "codes priced by"
    COUPON_MAP ||--o{ CHECKOUT_REQUEST : "resolves coupon of"
    CHECKOUT_REQUEST {
        CheckoutKinds Kind
        string Code
        BillingCycles Cycle
        int Quantity
        string Reference
        CheckoutStyles Style
    }
    PROVIDER_SUBSCRIPTION {
        string Id
        SubscriptionStates State
        string RawStatus
        string PlanCode
        string Reference
    }
    PROVIDER_PURCHASE {
        string Id
        string ProductCode
        long Amount
        string CurrencyCode
        string Reference
    }
```

Nothing in the model is stored: every record is a value the provider package builds from a provider's
answer, and the app decides what to keep. Identifiers are the provider's own (`Id`, `CustomerId`) or the
app's own (`Reference`, plan, product and coupon codes); the library mints none.

---

## 8. Roles Hierarchy

The library has a single kind of caller, the app, which may invoke every operation; there is no role
hierarchy. What stands in for permission is cryptographic — the webhook signature and the reference
proof — and is specified in the
[System Requirements Document](System%20Requirements%20Document.md) §7.

---

## 9. Constraints

- The library depends on no app: no app's name, type, variable or plan code appears in it.
- The platform and its version are fixed by the
  [Technology Stack Document](Technology%20Stack%20Document.md), matching the other `ArturRios.*`
  libraries.
- No provider SDK type may appear in the neutral contract.
- Every provider call answers a billing result; nothing a provider or the network does is thrown.
- The library stores nothing, writes no logs and makes no network call; neither does
  `ArturRios.Billing.Gateway`.
- No card data beyond the company's tokens, brand, last four digits, expiry and issuing country crosses
  the gateway contract.
- The two packages share one version and one release.
- A reference is reported back only when its proof verifies.
- The package is public on nuget.org from `0.1.0`; its versions follow semantic versioning.
- There is no deadline for the first version.

---

## 10. Success Criteria

- The package builds and its unit tests pass with no reference to any app.
- `ArturRios.Billing.Paddle`, `ArturRios.Billing.Polar` and `ArturRios.Billing.Stripe` implement the
  contract and each passes the conformance kit.
- `0.1.0` of both packages is listed on nuget.org with every feature F-01 to F-09.
- `ArturRios.Billing.Stripe.Gateway` implements the gateway contract and passes the gateway conformance
  kit, and Moneta charges through it with no Stripe type outside that package.
- An app can switch provider by changing the package it registers and its settings, with no change to
  the code that calls `IBillingProvider`.
