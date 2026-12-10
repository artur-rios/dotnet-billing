# Use Case Specification Document — ArturRios.Billing

## 1. Introduction

### 1.1 Purpose

This document specifies the use cases for **ArturRios.Billing**. Each use case describes actor
interactions, preconditions, postconditions, main flows, and alternative/exception flows.

The library is a contract, so its use cases are seen from the code that calls it: an app that codes
against `IBillingProvider`, and a provider package that implements it with the library's types and
helpers. Every id in these flows is the provider's own or the app's own; the library mints none (see
[System Requirements Document](System%20Requirements%20Document.md) §4.0).

### 1.2 Actors

| Actor | Description |
| --- | --- |
| **App** | A .NET application that registers a provider and calls `IBillingProvider`. It may call every operation. |
| **Provider package** | `ArturRios.Billing.Paddle`, `.Polar` or `.Stripe`: implements `IBillingProvider` and uses the library's helpers. |
| **App operator** | Sets the app's provider settings (environment variables) before start-up. |
| **Payment provider** | Paddle, Polar or Stripe: answers the provider package's calls and sends webhooks, which the app hands to `ReadWebhook`. |

### 1.3 Use Case Overview

```mermaid
graph LR
    subgraph Actors
        APP(("App"))
        PP(("Provider package"))
        OP(("App operator"))
        PSP(("Payment provider"))
    end

    subgraph "Contract and states"
        UC01[UC-01: Express a provider call's result]
    end

    subgraph "Checkout requests"
        UC02[UC-02: Validate a checkout request]
    end

    subgraph "Reference proof"
        UC03[UC-03: Sign and verify a reference]
    end

    subgraph "Settings and maps"
        UC04[UC-04: Read settings under a prefix]
        UC05[UC-05: Read a plan map]
        UC06[UC-06: Read a coupon map]
    end

    subgraph "Webhook helpers"
        UC07[UC-07: Authenticate webhooks safely]
    end

    subgraph "Billing off"
        UC08[UC-08: Run with billing off]
    end

    PP --> UC01
    APP --> UC01
    PP --> UC02
    PP --> UC03
    PP --> UC04
    OP --> UC04
    PP --> UC05
    OP --> UC05
    PP --> UC06
    OP --> UC06
    PP --> UC07
    PSP --> UC07
    APP --> UC08
```

---

## 2. Use Case Specifications

---

### UC-01: Express a provider call's result

| Field | Value |
| --- | --- |
| **ID** | UC-01 |
| **Name** | Express a provider call's result |
| **Actors** | Provider package, App |
| **Description** | A provider package answers every call of `IBillingProvider` with a `BillingResult<T>` and the neutral states and records, so the app branches on outcomes and states without knowing the provider. |
| **Preconditions** | The provider package implements `IBillingProvider`. |
| **Postconditions** | The app holds a result whose outcome, value and error code, and whose neutral states and raw statuses, mean the same whatever the provider. |
| **Requirements** | FR-CO-01, FR-CO-02, FR-CO-03, FR-CO-04, FR-CO-05, FR-CO-06, FR-CO-07, FR-CO-08, FR-CO-09, FR-CO-10, FR-CO-11, FR-CO-12, FR-SS-01, FR-SS-02, FR-SS-03, FR-SS-04, FR-SS-05, FR-SS-06, FR-SS-07, FR-SS-08, FR-SS-09, FR-SS-10, FR-SS-11, FR-SS-12, FR-SS-13, FR-SS-14, FR-SS-15, FR-SS-16 |

**Main Flow**

1. The app calls a member of `IBillingProvider`.
2. The provider package calls its provider and receives a documented, successful answer.
3. The provider package maps the answer to the neutral records: a `CheckoutStatus`,
   `CheckoutCancellation`, `ProviderSubscription`, `ProviderPurchase`, `Price` list or event, each
   carrying the provider's raw status where it has one.
4. The provider package returns `BillingResult<T>.Ok(value)`.
5. The app reads `Outcome` Ok and uses `Value`.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The provider refuses the request (a 4xx-class answer). | `BillingResult<T>.Rejected(errorCode)` with the provider's code, or null when it gave none; no value. |
| AF-02 | The network fails, the call times out, or the provider answers 5xx-class. | `BillingResult<T>.Unavailable()`; no value, no code. |
| AF-03 | The provider answers with something that is not what was asked, or a checkout status it does not document. | `BillingResult<T>.Unavailable()`. |
| AF-04 | The provider reports a subscription status it does not document. | The subscription's state is `SubscriptionStates.Unknown`, its raw status kept; asking whether it is canceled answers Unavailable. |
| AF-05 | The subscription is set to cancel at the end of its period. | `CancelsAtPeriodEnd` is true and `CancelsAt` holds the date, whatever the state. |
| AF-06 | A record is built with a negative amount, a malformed currency, both a subscription and a purchase on one event, or an expiry missing from a NotCancelable cancellation. | `ArgumentException`: a programming error in the provider package, not a provider answer. |
| AF-07 | The app's caller cancels the `CancellationToken`. | The call ends with `OperationCanceledException`. |

---

### UC-02: Validate a checkout request

| Field | Value |
| --- | --- |
| **ID** | UC-02 |
| **Name** | Validate a checkout request |
| **Actors** | Provider package, App |
| **Description** | The app builds a checkout for a subscription or a one-off purchase; the provider package checks it with the library before calling its provider, so every provider refuses the same requests with the same library error codes. |
| **Preconditions** | The provider package holds its plan map, its coupon map and the styles it supports. |
| **Postconditions** | A valid request goes on to the provider; an invalid one is Rejected with a `billing.` code and the provider is not called. |
| **Requirements** | FR-CK-01, FR-CK-02, FR-CK-03, FR-CK-04, FR-CK-05, FR-CK-06, FR-CK-07, FR-CK-08, FR-CK-09, FR-CK-10, FR-CK-11, FR-CK-12, FR-CK-13, FR-CK-14, FR-CK-15, FR-CK-16, FR-CK-17, FR-CK-18 |

**Main Flow**

1. The app creates a request with `CheckoutRequest.ForSubscription(planCode, cycle, reference, …)` or
   `CheckoutRequest.ForPurchase(productCode, reference, …)`, optionally setting quantity, customer,
   coupon code, `AllowCustomerCoupons` and style.
2. The app calls `CreateCheckoutAsync(request)`.
3. The provider package passes the request, its plan map, its coupon map and its supported styles to
   `CheckoutRequestValidator`.
4. The validator finds no fault and answers no error code.
5. The provider package opens the checkout and returns a `CheckoutSession` built with the factory for
   the request's style.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The reference is missing, empty or white space. | Rejected, `billing.reference_missing`; no provider call. |
| AF-02 | The reference is longer than 200 characters. | Rejected, `billing.reference_too_long`; no provider call. |
| AF-03 | The quantity is below 1. | Rejected, `billing.quantity_invalid`; no provider call. |
| AF-04 | A subscription request has no cycle, or a purchase request has one. | Rejected, `billing.cycle_invalid`; no provider call. |
| AF-05 | The plan code and cycle, or the product code, is not in the plan map. | Rejected, `billing.unknown_plan` or `billing.unknown_product`; no provider call. |
| AF-06 | The coupon code is empty or not in the coupon map. | Rejected, `billing.unknown_coupon`; no provider call. |
| AF-07 | The style is not one the provider supports. | Rejected, `billing.style_not_supported`; no provider call. |
| AF-08 | Several checks fail. | The first in the order of AF-01 to AF-07 is answered. |
| AF-09 | A hosted session is built without a URL, or an embedded one with neither a URL nor a client secret. | `ArgumentException` in the provider package. |

---

### UC-03: Sign and verify a reference

| Field | Value |
| --- | --- |
| **ID** | UC-03 |
| **Name** | Sign and verify a reference |
| **Actors** | Provider package, Payment provider |
| **Description** | The provider package sends the app's reference with its proof in a checkout's metadata, and reports the reference from an event only when the proof verifies, so a checkout opened by someone else cannot be credited to another reference. |
| **Preconditions** | The provider package holds its webhook secret and the app's `ReferenceProofOptions` (or the defaults). |
| **Postconditions** | Every event's reference is either verified or null. |
| **Requirements** | FR-RF-01, FR-RF-02, FR-RF-03, FR-RF-04, FR-RF-05, FR-RF-06, FR-RF-07, FR-RF-08, FR-RF-09 |

**Main Flow**

1. While opening a checkout, the provider package calls `ReferenceProof.Fields(reference, secret,
   options)` and puts both entries in the checkout's metadata.
2. The payment provider returns the metadata in the webhooks of what the checkout created.
3. Reading such a webhook, the provider package calls `ReferenceProof.ReadVerified(metadata, secret,
   options)`.
4. The proof verifies in constant time; the reference is returned and set on the subscription or
   purchase.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The proof is missing, empty, of the wrong length, not hexadecimal, or wrong. | `ReadVerified` returns null; the event carries no reference. Nothing throws. |
| AF-02 | The reference field is missing from the metadata. | `ReadVerified` returns null. |
| AF-03 | The app set its own label or field names. | The proof and fields use them, so proofs issued before the app adopted the library still verify. |
| AF-04 | An option is set to null, empty or white space. | `ArgumentException` when the options are created. |
| AF-05 | `Sign` is called with an empty reference or secret. | `ArgumentException`. |

---

### UC-04: Read settings under a prefix

| Field | Value |
| --- | --- |
| **ID** | UC-04 |
| **Name** | Read settings under a prefix |
| **Actors** | Provider package, App operator |
| **Description** | A provider package reads its settings as `{PREFIX}_{NAME}`, with the prefix the app chooses, and fails start-up naming any wrong setting without printing its value. |
| **Preconditions** | The app operator has set the settings; the app registers the provider with its read function and prefix. |
| **Postconditions** | The provider package holds its trimmed settings, or start-up has failed naming what is wrong. |
| **Requirements** | FR-SE-01, FR-SE-02, FR-SE-03, FR-SE-04, FR-SE-05, FR-SE-06 |

**Main Flow**

1. The app registers a provider, passing its read function and its prefix, such as `FORTUNA`.
2. The provider package creates `PrefixedSettings` with them.
3. It calls `Required("PADDLE_API_KEY")`, which reads `FORTUNA_PADDLE_API_KEY` and returns its trimmed
   value.
4. It calls `Optional` for settings that may be absent.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The prefix is null, empty or white space. | `ArgumentException`. |
| AF-02 | A required setting is missing, empty or white space. | Start-up failure naming `FORTUNA_PADDLE_API_KEY`, not any value. |
| AF-03 | An optional setting is missing. | `Optional` returns null. |
| AF-04 | A setting is set but malformed. | The provider package throws `PrefixedSettings.Invalid(name, expected)`, naming the setting and the expected form only. |

---

### UC-05: Read a plan map

| Field | Value |
| --- | --- |
| **ID** | UC-05 |
| **Name** | Read a plan map |
| **Actors** | Provider package, App operator |
| **Description** | A provider package reads the one setting that maps each plan code and cycle, and each one-off product code, to its provider id, and looks codes and ids up both ways. |
| **Preconditions** | The app operator has set the plan map setting. |
| **Postconditions** | The provider package holds a `PlanMap` in which every code and every provider id appears once. |
| **Requirements** | FR-SE-07, FR-SE-08, FR-SE-09, FR-SE-10, FR-SE-11, FR-SE-12, FR-SE-13, FR-SE-14 |

**Main Flow**

1. The provider package reads the setting, for example `pro:pri_m:pri_y, ebook:pri_e`.
2. It calls `PlanMap.Parse(value, settingName, requiredPlanCodes)`.
3. The map holds `pro` monthly → `pri_m`, `pro` yearly → `pri_y`, and the product `ebook` → `pri_e`.
4. Opening a checkout, the provider package asks the map for the id of a code and cycle.
5. Reading an event, it asks the map for the code and cycle of a provider id.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | An entry is not two or three non-empty parts. | Start-up failure naming the setting and the expected form. |
| AF-02 | A code appears twice, in any case. | Start-up failure naming the code. |
| AF-03 | A provider id appears twice. | Start-up failure naming the id. |
| AF-04 | The app passed its plan codes and the map lacks some, or holds others. | Start-up failure naming each. |
| AF-05 | A code or cycle is asked for that the map does not hold. | The lookup returns null; the request is Rejected by UC-02. |
| AF-06 | An event names a provider id the map does not hold. | The lookup returns null; the subscription or purchase is reported with no code. |

---

### UC-06: Read a coupon map

| Field | Value |
| --- | --- |
| **ID** | UC-06 |
| **Name** | Read a coupon map |
| **Actors** | Provider package, App operator |
| **Description** | A provider package reads the setting that maps the app's coupon codes to the provider's discount ids, so the app passes its own codes. |
| **Preconditions** | None: the setting is optional. |
| **Postconditions** | The provider package holds a `CouponMap`, empty when the setting is unset. |
| **Requirements** | FR-SE-15, FR-SE-16, FR-SE-17, FR-SE-18 |

**Main Flow**

1. The provider package reads the optional setting, for example `launch:dsc_01, friends:dsc_02`.
2. It calls `CouponMap.Parse(value, settingName)`.
3. Opening a checkout with coupon code `LAUNCH`, it asks the map and gets `dsc_01`.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The setting is unset or empty. | An empty map; every coupon code is then Rejected by UC-02. |
| AF-02 | An entry is not two non-empty parts. | Start-up failure naming the setting and the expected form. |
| AF-03 | A code, or a discount id, appears twice. | Start-up failure naming it. |
| AF-04 | A code is asked for that the map does not hold. | The lookup returns null; the request is Rejected by UC-02. |

---

### UC-07: Authenticate webhooks safely

| Field | Value |
| --- | --- |
| **ID** | UC-07 |
| **Name** | Authenticate webhooks safely |
| **Actors** | Provider package, Payment provider |
| **Description** | A provider package authenticates a webhook with the shared helpers: headers matched in any case, signatures compared in constant time, and the signing time checked against the `now` the app passes. |
| **Preconditions** | The app has received a webhook and calls `ReadWebhook(headers, body, now)`. |
| **Postconditions** | The provider package knows whether the request is authentic before it reads the body. |
| **Requirements** | FR-WH-01, FR-WH-02, FR-WH-03, FR-WH-04, FR-WH-05, FR-WH-06 |

**Main Flow**

1. The app builds the header dictionary with `WebhookHeaders.From(request headers)`.
2. The provider package looks its signature header up, in any case.
3. It checks the signing time with `WebhookClock.IsWithin(signedAt, now, tolerance)`.
4. It computes the expected signature and compares each candidate with
   `SignatureComparison.FixedTimeEqualsHex` (or `FixedTimeEquals`).
5. A candidate matches; the provider package reads the body.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | A header name arrives twice. | The first value is kept. |
| AF-02 | The signing time is beyond the tolerance, before or after `now`. | `IsWithin` answers false; the reading is Invalid. |
| AF-03 | A candidate signature is null, odd-length or not hexadecimal. | The comparison answers false, without throwing. |
| AF-04 | Candidate and expected differ in length. | The comparison answers false. |
| AF-05 | The tolerance given is zero or negative. | `ArgumentOutOfRangeException`. |

---

### UC-08: Run with billing off

| Field | Value |
| --- | --- |
| **ID** | UC-08 |
| **Name** | Run with billing off |
| **Actors** | App |
| **Description** | An app with no provider registers `NullBillingProvider`, so its billing code runs as if the provider were unreachable. |
| **Preconditions** | The app has chosen to run with billing off. |
| **Postconditions** | `IBillingProvider` resolves to `NullBillingProvider`. |
| **Requirements** | FR-NB-01, FR-NB-02, FR-NB-03, FR-NB-04, FR-NB-05 |

**Main Flow**

1. The app calls `services.AddNullBilling()`.
2. The app resolves `IBillingProvider` and gets the singleton `NullBillingProvider`, named `none`.
3. Every provider call answers Unavailable.
4. Every webhook reads as Invalid.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | No setting is configured at all. | Registration still succeeds: the null provider needs none. |

---

## 3. Use Case — Requirements Traceability

| Use Case | Requirements |
| --- | --- |
| UC-01: Express a provider call's result | FR-CO-01 to FR-CO-12, FR-SS-01 to FR-SS-16 |
| UC-02: Validate a checkout request | FR-CK-01 to FR-CK-18 |
| UC-03: Sign and verify a reference | FR-RF-01 to FR-RF-09 |
| UC-04: Read settings under a prefix | FR-SE-01 to FR-SE-06 |
| UC-05: Read a plan map | FR-SE-07 to FR-SE-14 |
| UC-06: Read a coupon map | FR-SE-15 to FR-SE-18 |
| UC-07: Authenticate webhooks safely | FR-WH-01 to FR-WH-06 |
| UC-08: Run with billing off | FR-NB-01 to FR-NB-05 |

---

## 4. State Diagrams

The library stores nothing; these are the neutral states it reports for what the provider holds.

### 4.1 Checkout Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Open : checkout opened
    Open --> Processing : customer paid, provider confirming
    Open --> Paid : payment confirmed
    Processing --> Paid : payment confirmed
    Processing --> Failed : payment failed
    Open --> Expired : time ran out
    Open --> Canceled : app or provider canceled it
    Paid --> [*]
    Failed --> [*]
    Expired --> [*]
    Canceled --> [*]
```

### 4.2 Subscription Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Incomplete : first payment pending
    [*] --> Trialing : trial started
    [*] --> Active : first payment made
    Incomplete --> Active : first payment made
    Incomplete --> IncompleteExpired : first payment never made
    Trialing --> Active : trial converted
    Trialing --> TrialEnded : trial ended unpaid
    Active --> PastDue : renewal failed
    PastDue --> Active : payment recovered
    PastDue --> Unpaid : retries exhausted
    Active --> Paused : paused
    Paused --> Active : resumed
    Active --> Canceled : canceled
    PastDue --> Canceled : canceled
    Unpaid --> Canceled : canceled
    Paused --> Canceled : canceled
    Trialing --> Canceled : canceled
    IncompleteExpired --> [*]
    TrialEnded --> [*]
    Canceled --> [*]
```

`Unknown` is not a lifecycle state: it is reported for any status a provider does not document, with
the raw status kept.
