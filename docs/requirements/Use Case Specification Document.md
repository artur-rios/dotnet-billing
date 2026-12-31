# Use Case Specification Document — ArturRios.Billing

## 1. Introduction

### 1.1 Purpose

This document specifies the use cases for **ArturRios.Billing**. Each use case describes actor
interactions, preconditions, postconditions, main flows, and alternative/exception flows.

The library is two contracts, so its use cases are seen from the code that calls them: an app that codes
against `IBillingProvider`, a provider package that implements it with the library's types and helpers,
and — for `ArturRios.Billing.Gateway` (UC-09 to UC-15) — a billing engine that calls `IPaymentGateway`
and a gateway package that implements it. Every id in these flows is the provider's own or the app's own; the library mints none (see
[System Requirements Document](System%20Requirements%20Document.md) §4.0).

### 1.2 Actors

| Actor | Description |
| --- | --- |
| **App** | A .NET application that registers a provider and calls `IBillingProvider`. It may call every operation. |
| **Provider package** | `ArturRios.Billing.Paddle`, `.Polar` or `.Stripe`: implements `IBillingProvider` and uses the library's helpers. |
| **App operator** | Sets the app's provider settings (environment variables) before start-up. |
| **Payment provider** | Paddle, Polar or Stripe: answers the provider package's calls and sends webhooks, which the app hands to `ReadWebhook`. |
| **Billing engine** | An app that owns its subscriptions and bills, such as Moneta, and calls `IPaymentGateway` only to move money. |
| **Gateway package** | `ArturRios.Billing.Stripe.Gateway` (and later Pagar.me, PagBank and PayPal packages): implements `IPaymentGateway` and the method interfaces its company supports. |
| **Payment company** | The company behind a gateway package: answers its calls and sends notifications, which the engine hands to `ReadNotificationAsync`. |
| **Customer** | The person paying, in the browser: types the card into the company's own fields, or pays a Pix QR code. |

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

    subgraph "Payment gateway"
        UC09[UC-09: Describe a gateway and check its credentials]
        UC10[UC-10: Take a card in the company's fields]
        UC11[UC-11: Charge a saved method]
        UC12[UC-12: Start a Pix payment]
        UC13[UC-13: Refund a payment]
        UC14[UC-14: Read a payment and remove a saved method]
        UC15[UC-15: Read a company's notification]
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
| **Requirements** | FR-CO-01, FR-CO-02, FR-CO-03, FR-CO-04, FR-CO-05, FR-CO-06, FR-CO-07, FR-CO-08, FR-CO-09, FR-CO-10, FR-CO-11, FR-CO-12, FR-CO-13, FR-CO-14, FR-SS-01, FR-SS-02, FR-SS-03, FR-SS-04, FR-SS-05, FR-SS-06, FR-SS-07, FR-SS-08, FR-SS-09, FR-SS-10, FR-SS-11, FR-SS-12, FR-SS-13, FR-SS-14, FR-SS-15, FR-SS-16, FR-SS-17 |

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
| AF-08 | A creating or changing call carries a missing or over-long idempotency key. | Rejected, `billing.idempotency_key_missing` or `billing.idempotency_key_too_long`; no provider call. |
| AF-09 | The app repeats a creating or changing call with the same key, after a timeout. | Nothing happens beyond the first call: the provider replays it, or the package's call is safe to repeat (BR-47). |
| AF-10 | The app cancels a subscription AtPeriodEnd. | Ok with true; the subscription keeps its state, `CancelsAtPeriodEnd` is true with `CancelsAt`, and `GetSubscriptionStateAsync` answers NotCanceled until it ends. |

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
| **Requirements** | FR-CK-01, FR-CK-02, FR-CK-03, FR-CK-04, FR-CK-05, FR-CK-06, FR-CK-07, FR-CK-08, FR-CK-09, FR-CK-10, FR-CK-11, FR-CK-12, FR-CK-13, FR-CK-14, FR-CK-15, FR-CK-16, FR-CK-17, FR-CK-18, FR-CK-19, FR-CK-20 |

**Main Flow**

1. The app creates a request with `CheckoutRequest.ForSubscription(planCode, cycle, reference, …)` or
   `CheckoutRequest.ForPurchase(productCode, reference, …)`, optionally setting quantity, customer (its
   provider id or its email), coupon code, `AllowCustomerCoupons` and style.
2. The app calls `CreateCheckoutAsync(request, idempotencyKey)`.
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
| AF-08 | Several checks fail. | The first in the order of AF-01 to AF-07, then AF-10, is answered. |
| AF-09 | A hosted session is built without a URL, or an embedded one with neither a URL nor a client secret. | `ArgumentException` in the provider package. |
| AF-10 | The customer's email is set but malformed or longer than 254 characters. | Rejected, `billing.email_invalid`; no provider call. |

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
| **Description** | A provider package reads the one setting that maps each plan code and cycle, and each one-off product code, to its provider id, looks codes and ids up both ways, and lists the ids. |
| **Preconditions** | The app operator has set the plan map setting. |
| **Postconditions** | The provider package holds a `PlanMap` in which every code and every provider id appears once. |
| **Requirements** | FR-SE-07, FR-SE-08, FR-SE-09, FR-SE-10, FR-SE-11, FR-SE-12, FR-SE-13, FR-SE-14, FR-SE-19 |

**Main Flow**

1. The provider package reads the setting, for example `pro:pri_m:pri_y, ebook:pri_e`.
2. It calls `PlanMap.Parse(value, settingName, requiredPlanCodes)`.
3. The map holds `pro` monthly → `pri_m`, `pro` yearly → `pri_y`, and the product `ebook` → `pri_e`.
4. Opening a checkout, the provider package asks the map for the id of a code and cycle.
5. Reading an event, it asks the map for the code and cycle of a provider id.
6. Reading prices, it asks the map for every provider id it holds, to ask the provider for exactly those.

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

### UC-09: Describe a gateway and check its credentials

| Field | Value |
| --- | --- |
| **ID** | UC-09 |
| **Name** | Describe a gateway and check its credentials |
| **Actors** | Billing engine, Gateway package, Payment company |
| **Description** | A billing engine creates an account's gateway from its stored credentials through the company's factory — or resolves the one registered from settings — learns what it can do — its company, its currencies and the method interfaces it implements — and checks the credentials with the company before relying on them. |
| **Preconditions** | The engine has registered a gateway package: its factory, or a single gateway from settings. |
| **Postconditions** | The engine knows the company's name, currencies and capabilities, and whether its credentials work. |
| **Requirements** | FR-GC-01, FR-GC-04 to FR-GC-13, FR-GC-18 to FR-GC-21, FR-GO-15 |

**Main Flow**

1. The engine reads the factory's `CredentialFields` to ask the account's owner for them, then calls
   `Create` with the stored credentials; the result is Succeeded with the account's `IPaymentGateway`.
   (An engine with a single account may resolve the gateway registered from settings instead.)
2. It reads `Company` (a stable lowercase name) and `Currencies` (upper-case ISO 4217 codes).
3. It tests the gateway for `ICardGateway`, `IPixGateway` and `IPixAutomaticoGateway`, and offers only
   the methods the gateway implements.
4. It calls `CheckCredentialsAsync`.
5. The company accepts the credentials; the result is Succeeded with true.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The company refuses the credentials. | Declined, with the company's code. |
| AF-02 | The company cannot be reached, or answers 5xx. | Unavailable; nothing is thrown. |
| AF-03 | The engine's own `CancellationToken` is canceled. | `OperationCanceledException`, the only exception a gateway call may end with. |
| AF-04 | A credential field is missing, empty or malformed. | `Create` answers Declined with `billing.credentials_invalid`, naming the field and never its value, with no call to the company. |

---

### UC-10: Take a card in the company's fields

| Field | Value |
| --- | --- |
| **ID** | UC-10 |
| **Name** | Take a card in the company's fields |
| **Actors** | Billing engine, Gateway package, Customer, Payment company |
| **Description** | The engine prepares a card entry, the customer types a card into the company's own fields in the browser, and the engine confirms it by the entry token: paying (Pay), paying and saving the card (PayAndSave), or only saving it (Save). |
| **Preconditions** | The gateway implements `ICardGateway`; the engine knows the amount, currency, mode and its reference. |
| **Postconditions** | A payment exists at the company, a card is saved there, or both; the engine holds only tokens, brand, last four digits, expiry and issuing country. |
| **Requirements** | FR-GC-02, FR-GC-09, FR-GC-11, FR-GC-14 to FR-GC-17, FR-GO-01 to FR-GO-07, FR-GO-09, FR-GO-17, FR-GO-18, FR-GO-20, FR-GO-21, FR-GN-06 |

**Main Flow**

1. The engine calls `PrepareCardEntryAsync` with the amount (zero in Save mode), the mode, its reference
   and, for a returning customer, the company's customer token.
2. The gateway validates the request (FR-GC-15) and answers a `CardEntry`: the company, its public key
   and the client data.
3. The engine's page loads the company's browser library with the `CardEntry`; the customer types the
   card, and the library returns an entry token.
4. The engine calls `ConfirmCardAsync` with the entry token, the same amount, mode and reference, and its
   idempotency key.
5. The gateway reads the card's issuing country from the company, checks it against the currency
   (BR-37), and asks the company to confirm.
6. The company confirms; the result is Succeeded with a `CardConfirmation` holding its `ConfirmationId` and
   the payment (Pay), the payment and the saved method (PayAndSave), or the saved method (Save).

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The amount is zero to pay, or above zero to save. | Declined with `billing.amount_invalid`, before any call. |
| AF-02 | The currency is not in `Currencies`. | Declined with `billing.currency_not_supported`, before any call. |
| AF-03 | The reference, the entry token or the idempotency key is missing, or too long. | Declined with the matching `billing.` code, before any call. |
| AF-04 | The card was issued in Brazil and the currency is not BRL. | Declined with `billing.card_currency_mismatch`; the company is not asked to charge it. |
| AF-05 | The issuer declines the card. | Declined with the company's code (and the issuer's, in the message). |
| AF-06 | The company asks for 3-D Secure or another customer step. | NeedsCustomer with the customer action and a pending `CardConfirmation`: its `ConfirmationId`, the payment in the NeedsCustomer state in Pay and PayAndSave, no saved method yet. The page runs the step; the engine then reads the confirmation back with `GetCardConfirmationAsync`, or learns it from the gateway event (PaymentSucceeded or PaymentFailed, MethodSaved or MethodSaveFailed), and gets the saved method from the complete confirmation. |
| AF-07 | The company cannot be reached, and the gateway knows the request never reached it. | Unavailable with `OutcomeUnknown` false; the engine may retry, or fall back to another company. |
| AF-08 | The engine sends the same idempotency key again. | The company answers the first confirmation's result; nothing is charged twice. |
| AF-09 | The call timed out, or the company failed after it may have acted. | Unavailable with `OutcomeUnknown` true; the engine repeats the confirmation with the same idempotency key, waits for the company's event, or finds the payment by its reference (`FindPaymentAsync`, after the package's documented delay), and takes the card nowhere else until it knows. |

---

### UC-11: Charge a saved method

| Field | Value |
| --- | --- |
| **ID** | UC-11 |
| **Name** | Charge a saved method |
| **Actors** | Billing engine, Gateway package, Payment company |
| **Description** | The engine charges a card saved at the company, with the customer absent, for a renewal or an overdue bill. |
| **Preconditions** | The engine holds a saved method's token and its customer token at this company. |
| **Postconditions** | A payment exists at the company, Succeeded or Pending, or the engine knows why not. |
| **Requirements** | FR-GC-09, FR-GC-11, FR-GC-15, FR-GC-16, FR-GO-06, FR-GO-08 to FR-GO-10, FR-GO-17, FR-GO-18, FR-GO-20 |

**Main Flow**

1. The engine calls `ChargeSavedMethodAsync` with the method and customer tokens, the amount, its
   reference and its idempotency key.
2. The gateway validates the request, then checks the method's issuing country against the currency
   (BR-37).
3. The company charges the card off-session.
4. The result is Succeeded with the payment, Succeeded or Pending.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The issuer declines the card. | Declined with the company's code; the engine retries on its own schedule, never at another company. |
| AF-02 | The issuer asks for authentication. | NeedsCustomer with the customer action; the engine asks the customer to pay the bill on-session. |
| AF-03 | The payment is still Pending. | Succeeded with a Pending payment; a gateway event or `GetPaymentAsync` settles it. |
| AF-04 | The company cannot be reached, and the gateway knows the request never reached it. | Unavailable with `OutcomeUnknown` false; the engine may retry, or charge the bill's backup method. |
| AF-05 | A Brazilian card is charged in a currency other than BRL. | Declined with `billing.card_currency_mismatch`, before any charge. |
| AF-06 | The call timed out, or the company failed after it may have acted. | Unavailable with `OutcomeUnknown` true; the engine settles what happened (the same call with the same idempotency key within the company's key lifetime, the company's event, or `FindPaymentAsync` by its reference) before it charges the backup method or retries under a new key. |

---

### UC-12: Start a Pix payment

| Field | Value |
| --- | --- |
| **ID** | UC-12 |
| **Name** | Start a Pix payment |
| **Actors** | Billing engine, Gateway package, Customer, Payment company |
| **Description** | The engine starts a Pix payment and shows the customer its QR code and copy-and-paste code; the payment is confirmed later, by a notification. |
| **Preconditions** | The gateway implements `IPixGateway`; the amount is in BRL. |
| **Postconditions** | The company holds a Pending Pix payment that expires at the time the engine set. |
| **Requirements** | FR-GC-02, FR-GC-03, FR-GC-15, FR-GO-16, FR-GO-17, FR-GO-18, FR-GO-19 |

**Main Flow**

1. The engine calls `StartPixPaymentAsync` with the amount in BRL, its reference, the expiry and its
   idempotency key.
2. The gateway validates the request and asks the company for a Pix payment.
3. The result is Succeeded with a `PixCharge`: the payment id, the QR code payload, an optional image and
   the expiry.
4. The customer pays in their bank app; the company sends a notification, read as PaymentSucceeded
   (UC-15).

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The amount is not in BRL. | Declined with `billing.pix_currency_invalid`, before any call. |
| AF-02 | The expiry has already passed. | Declined with the company's code. |
| AF-03 | The customer never pays. | The company expires the payment; a notification reads as PaymentFailed. |
| AF-04 | The company cannot be reached. | Unavailable. |
| AF-05 | The engine needs a recurring Pix (Pix Automático) instead. | *(later release)* A gateway implementing `IPixAutomaticoGateway` starts a mandate with `StartPixMandateAsync`; the customer approves it in their bank app, and the engine charges the mandate as a saved method (UC-11). |
---

### UC-13: Refund a payment

| Field | Value |
| --- | --- |
| **ID** | UC-13 |
| **Name** | Refund a payment |
| **Actors** | Billing engine, Gateway package, Payment company |
| **Description** | The engine refunds a payment, whole or in part. |
| **Preconditions** | The engine holds the company's payment id. |
| **Postconditions** | The company holds a refund, Pending or Succeeded. |
| **Requirements** | FR-GC-15, FR-GO-11, FR-GO-12, FR-GO-17 |

**Main Flow**

1. The engine calls `RefundAsync` with the payment id, the amount and its idempotency key.
2. The gateway validates the request and asks the company to refund.
3. The result is Succeeded with the `GatewayRefund`, Pending or Succeeded; a notification settles a
   Pending one.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The amount is more than is left to refund. | Declined with the company's code. |
| AF-02 | The amount is zero. | Declined with `billing.amount_invalid`, before any call. |
| AF-03 | The refund later fails at the company. | A notification reads as RefundFailed. |
| AF-04 | The company cannot be reached. | Unavailable; the engine retries with the same idempotency key. |

---

### UC-14: Read a payment, read and remove a saved method

| Field | Value |
| --- | --- |
| **ID** | UC-14 |
| **Name** | Read a payment, read and remove a saved method |
| **Actors** | Billing engine, Gateway package, Payment company |
| **Description** | The engine reads a payment's current state, before retrying it or when a notification is late; reads a saved method's card details again when the company reports it updated; and removes a saved method at the company when the customer removes it or their data is erased. |
| **Preconditions** | The engine holds the payment id, or the method's token. |
| **Postconditions** | The engine knows the payment's state or the method's current card details, or the method no longer exists at the company. |
| **Requirements** | FR-GO-13, FR-GO-14, FR-GO-20, FR-GO-22 |

**Main Flow**

1. The engine calls `GetPaymentAsync` with the payment id; the result is Succeeded with the payment and
   its state.
2. The engine calls `RemoveSavedMethodAsync` with the method's token; the result is Succeeded with true.
3. After a MethodUpdated event, the engine calls `GetSavedMethodAsync` with the method's token; the result is
   Succeeded with the method and its card details as the company holds them now.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The company does not know the payment id. | Declined with the company's code. |
| AF-02 | The company no longer holds the method. | Succeeded with false. |
| AF-03 | The company cannot be reached. | Unavailable. |
| AF-04 | The engine holds only its reference, after an unknown outcome. | `FindPaymentAsync` answers the payment the company holds under that reference, or null; a null before the package's documented delay settles nothing. |
| AF-05 | The company no longer holds the method the engine reads. | Declined with the company's code. |

---

### UC-15: Read a company's notification

| Field | Value |
| --- | --- |
| **ID** | UC-15 |
| **Name** | Read a company's notification |
| **Actors** | Payment company, Billing engine, Gateway package |
| **Description** | The engine hands a notification it received to the gateway, which verifies it against `now` and reads it as one neutral event, without acting on it. |
| **Preconditions** | The engine received a request at the account's notification address. |
| **Postconditions** | The engine holds one verified event to apply at most once, or knows the request was refused or ignored. |
| **Requirements** | FR-GN-01 to FR-GN-09 |

**Main Flow**

1. The engine builds a `GatewayNotification` from the request's headers (with `WebhookHeaders.From`) and
   body.
2. It calls `ReadNotificationAsync` with the notification and `now`.
3. The gateway verifies the signature within its tolerance of `now`, then parses the body.
4. The result is Accepted with a `GatewayEvent`: the company's event id, its type, the object's id, the
   engine's reference on that object, and when it occurred.
5. The engine applies the event once, by its event id.

**Alternative Flows**

| ID | Condition | Outcome |
| --- | --- | --- |
| AF-01 | The signature is missing, malformed, wrong or outside the tolerance. | Refused; the body is not parsed. |
| AF-02 | The notification verifies but is of a kind the contract does not map. | Ignored. |
| AF-03 | The company signs nothing and cannot be reached to read the object back. | Unavailable; the engine answers so the company resends. |
| AF-04 | The company sends the same event again. | Accepted again with the same event id; the engine applies it once. |
| AF-05 | The notification is about a dispute. | Accepted with a Dispute event naming the disputed payment, the dispute's id in `DisputeId` (BR-46), and, on DisputeClosed, how it ended in `DisputeOutcome`: Won or Lost (FR-GN-09). |

---

## 3. Use Case — Requirements Traceability

| Use Case | Requirements |
| --- | --- |
| UC-01: Express a provider call's result | FR-CO-01 to FR-CO-14, FR-SS-01 to FR-SS-17 |
| UC-02: Validate a checkout request | FR-CK-01 to FR-CK-20 |
| UC-03: Sign and verify a reference | FR-RF-01 to FR-RF-09 |
| UC-04: Read settings under a prefix | FR-SE-01 to FR-SE-06 |
| UC-05: Read a plan map | FR-SE-07 to FR-SE-14, FR-SE-19 |
| UC-06: Read a coupon map | FR-SE-15 to FR-SE-18 |
| UC-07: Authenticate webhooks safely | FR-WH-01 to FR-WH-06 |
| UC-08: Run with billing off | FR-NB-01 to FR-NB-05 |
| UC-09: Describe a gateway and check its credentials | FR-GC-01, FR-GC-04 to FR-GC-13, FR-GC-18 to FR-GC-21, FR-GO-15 |
| UC-10: Take a card in the company's fields | FR-GC-02, FR-GC-09, FR-GC-11, FR-GC-14 to FR-GC-17, FR-GO-01 to FR-GO-07, FR-GO-09, FR-GO-17, FR-GO-18, FR-GO-20, FR-GO-21, FR-GN-06 |
| UC-11: Charge a saved method | FR-GC-09, FR-GC-11, FR-GC-15, FR-GC-16, FR-GO-06, FR-GO-08 to FR-GO-10, FR-GO-17, FR-GO-18, FR-GO-20 |
| UC-12: Start a Pix payment | FR-GC-02, FR-GC-03, FR-GC-15, FR-GO-16, FR-GO-17, FR-GO-18, FR-GO-19 |
| UC-13: Refund a payment | FR-GC-15, FR-GO-11, FR-GO-12, FR-GO-17 |
| UC-14: Read a payment, read and remove a saved method | FR-GO-13, FR-GO-14, FR-GO-20, FR-GO-22 |
| UC-15: Read a company's notification | FR-GN-01 to FR-GN-09 |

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

### 4.3 Gateway Payment Lifecycle

The company holds the payment; the gateway reports its state, and the engine decides what it means for
its own bill.

```mermaid
stateDiagram-v2
    [*] --> Pending : charge or confirmation accepted, not settled
    [*] --> Succeeded : charged at once
    [*] --> NeedsCustomer : company asks for a customer step
    Pending --> Succeeded : company settles it
    Pending --> Failed : declined or expired (Pix)
    NeedsCustomer --> Succeeded : customer completed the step
    NeedsCustomer --> Failed : customer failed or abandoned it
    Pending --> Canceled : canceled at the company
    Succeeded --> [*]
    Failed --> [*]
    Canceled --> [*]
```

A refund is Pending, then Succeeded or Failed; it never changes the payment's own state.
