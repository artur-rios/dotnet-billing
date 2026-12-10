# System Requirements Document — ArturRios.Billing

## 1. Introduction

### 1.1 Purpose

This document specifies the functional and non-functional requirements for **ArturRios.Billing**, the
provider-neutral billing contract library.

The concrete technology stack — platform and language versions, libraries, and tooling — is defined in
the [Technology Stack Document](Technology%20Stack%20Document.md). This document states requirements
and refers to that one for specific technologies and versions rather than restating them.

"The system" below means the `ArturRios.Billing` package. Requirements on provider packages are stated
as what the contract obliges them to do; each provider package's own requirements realize them, and
the conformance kit checks them.

### 1.2 Scope

The system covers seven areas: the provider contract and its result model; the neutral states and
records; checkout requests and their validation; the reference proof; settings and the plan and coupon
maps; webhook authentication helpers; and billing off.

### 1.3 Definitions

| Term | Definition |
| --- | --- |
| **Provider call** | Any asynchronous member of `IBillingProvider`. |
| **Library error code** | A `billing.`-prefixed error code the system itself returns in a Rejected result, never used by a provider. |
| **Provider id** | A provider's own identifier for a price, product or discount, as written in the plan or coupon map. |
| **Setting** | An environment-style variable named `{PREFIX}_{NAME}`, read through the app's read function. |
| **Prefix** | The app-chosen first part of every setting name, such as `HEIMDALL` or `FORTUNA`. |
| **Start-up failure** | An `InvalidOperationException` thrown while a provider is registered, naming the setting at fault and never its value. |

Other terms are defined in the [Vision Document](Vision%20Document.md) §1.3.

---

## 2. System Overview

```mermaid
graph LR
    subgraph Callers
        APP[App]
        PP[Provider packages]
        KIT[Conformance kit]
    end

    subgraph ArturRios.Billing
        CO[Contract and results]
        SS[Neutral states and records]
        CK[Checkout requests]
        RF[Reference proof]
        SE[Settings and maps]
        WH[Webhook helpers]
        NB[Null provider]
    end

    APP --> CO
    APP --> NB
    PP --> CO
    PP --> CK
    PP --> RF
    PP --> SE
    PP --> WH
    KIT --> CO
    CO --> SS
    NB --> CO
```

---

## 3. Functional Requirements

### 3.1 Contract and Results

| ID | Requirement |
| --- | --- |
| FR-CO-01 | The system shall define `IBillingProvider` with exactly the members listed in §5.1. |
| FR-CO-02 | The system shall define `BillingResult<T>` with the properties `Outcome`, `Value` and `ErrorCode`. |
| FR-CO-03 | The system shall define `BillingOutcomes` with exactly the values Ok, Rejected and Unavailable. |
| FR-CO-04 | `BillingResult<T>.Ok(value)` shall produce an Ok result carrying the value and no error code. |
| FR-CO-05 | `BillingResult<T>.Rejected(errorCode)` shall produce a Rejected result carrying the given error code, which may be null when the provider gave none, and no value. |
| FR-CO-06 | `BillingResult<T>.Unavailable()` shall produce an Unavailable result carrying neither a value nor an error code. |
| FR-CO-07 | The system shall document on `IBillingProvider` that a provider call never throws for anything the provider or the network does, and that only the caller's own cancellation of its `CancellationToken` may end a call with `OperationCanceledException`. |
| FR-CO-08 | The system shall document on `BillingOutcomes` that Rejected means the request was refused, by the provider or by the library, and that Unavailable means the call may succeed if tried again later. |
| FR-CO-09 | The system shall document on `IBillingProvider.Name` that it is a stable, lowercase identifier usable as a URL path segment. |
| FR-CO-10 | The system shall define `BillingCycles` with exactly the values Monthly and Yearly. |
| FR-CO-11 | The system shall define `WebhookReading` as a closed hierarchy whose only cases are `Invalid`, `Unreadable` and `Event`. |
| FR-CO-12 | The system shall document on `IBillingProvider.ReadWebhook` that it reads a request without acting on it, and that it parses the body only after the signature verifies against the `now` passed in. |

### 3.2 Neutral States and Records

| ID | Requirement |
| --- | --- |
| FR-SS-01 | The system shall define `SubscriptionStates` with exactly the values Incomplete, IncompleteExpired, Trialing, TrialEnded, Active, PastDue, Unpaid, Paused, Canceled and Unknown. |
| FR-SS-02 | The system shall document on `SubscriptionStates.Unknown` that it is reported for a status the provider does not document, and never for a documented one. |
| FR-SS-03 | The system shall define `ProviderSubscription` with the fields of §4.2, its `RawStatus` required and non-empty. |
| FR-SS-04 | `ProviderSubscription` shall carry `CancelsAtPeriodEnd` and the nullable `CancelsAt` date, so a subscription set to cancel is reported as such whatever its state. |
| FR-SS-05 | `ProviderSubscription` shall carry the nullable `TrialEndsAt`, reporting the end of a trial configured at the provider. |
| FR-SS-06 | The system shall define `SubscriptionCancellationStates` with exactly the values NotCanceled and Canceled, and shall document that Canceled is answered only on the provider's own word. |
| FR-SS-07 | The system shall define `CheckoutStates` with exactly the values Open, Processing, Paid, Failed, Expired and Canceled. |
| FR-SS-08 | The system shall define `CheckoutStatus` carrying a `CheckoutStates` value and the provider's non-empty raw status. |
| FR-SS-09 | The system shall define `CheckoutCancellationStates` with exactly the values Canceled, AlreadyExpired, AlreadyPaid and NotCancelable. |
| FR-SS-10 | `CheckoutCancellation` shall carry an `ExpiresAt` time when its state is NotCancelable, and none otherwise; creating one that breaks this shall throw `ArgumentException`. |
| FR-SS-11 | The system shall define `ProviderPurchase` with the fields of §4.4. |
| FR-SS-12 | The system shall define `BillingProviderEvent` with the fields of §4.5; creating one that carries both a subscription and a purchase shall throw `ArgumentException`. |
| FR-SS-13 | The system shall define `Price` with a code, a nullable cycle (null for a one-off product), an amount and a currency code. |
| FR-SS-14 | Creating a `Price` or a `ProviderPurchase` with a negative amount shall throw `ArgumentException`. |
| FR-SS-15 | Creating a `Price` or a `ProviderPurchase` with a currency code that is not three ASCII letters shall throw `ArgumentException`; the code shall be stored upper-case. |
| FR-SS-16 | The system shall document on every `Reference` field of `ProviderSubscription` and `ProviderPurchase` that it is set only when the reference's proof verified, and null otherwise. |

### 3.3 Checkout Requests

| ID | Requirement |
| --- | --- |
| FR-CK-01 | The system shall define `CheckoutKinds` with exactly the values Subscription and Purchase, and `CheckoutStyles` with exactly the values Hosted and Embedded. |
| FR-CK-02 | The system shall define `CheckoutRequest` with the fields of §4.6. |
| FR-CK-03 | `CheckoutRequest.ForSubscription` shall create a Subscription request carrying a plan code and a cycle. |
| FR-CK-04 | `CheckoutRequest.ForPurchase` shall create a Purchase request carrying a product code and no cycle. |
| FR-CK-05 | Both factories shall default the quantity to 1 and `AllowCustomerCoupons` to false when the caller does not set them, and shall require the style, which has no default. |
| FR-CK-06 | `CheckoutRequestValidator` shall answer `billing.reference_missing` for a request whose reference is null, empty or white space. |
| FR-CK-07 | `CheckoutRequestValidator` shall answer `billing.reference_too_long` for a request whose reference is longer than 200 characters. |
| FR-CK-08 | `CheckoutRequestValidator` shall answer `billing.quantity_invalid` for a request whose quantity is below 1. |
| FR-CK-09 | `CheckoutRequestValidator` shall answer `billing.cycle_invalid` for a Subscription request without a cycle, or a Purchase request with one. |
| FR-CK-10 | `CheckoutRequestValidator` shall answer `billing.unknown_plan` for a Subscription request whose plan code and cycle the given plan map does not hold, and `billing.unknown_product` for a Purchase request whose product code it does not hold. |
| FR-CK-11 | `CheckoutRequestValidator` shall answer `billing.unknown_coupon` for a request whose coupon code is empty or not in the given coupon map. |
| FR-CK-12 | `CheckoutRequestValidator` shall answer `billing.style_not_supported` for a request whose style is not among the styles the provider passes as supported. |
| FR-CK-13 | `CheckoutRequestValidator` shall answer no error code for a request that passes every check, and shall make its checks in the order FR-CK-06 to FR-CK-12, answering the first that fails. |
| FR-CK-14 | `CheckoutRequestValidator` shall offer its answer as a Rejected `BillingResult<T>` for any `T`, so a provider can return it unchanged before calling its API. |
| FR-CK-15 | The system shall define `BillingErrorCodes` holding every library error code: `billing.reference_missing`, `billing.reference_too_long`, `billing.quantity_invalid`, `billing.cycle_invalid`, `billing.unknown_plan`, `billing.unknown_product`, `billing.unknown_coupon`, `billing.style_not_supported`, `billing.style_not_configured` and `billing.quantity_not_supported`. |
| FR-CK-16 | Every library error code shall start with `billing.`, a prefix no provider's error code uses. |
| FR-CK-17 | The system shall define `CheckoutSession` with the fields of §4.7; its factory for a Hosted session shall require a URL, and its factory for an Embedded session shall require a URL or a client secret. |
| FR-CK-18 | `CheckoutRequest` shall carry `AllowCustomerCoupons`, asking the provider to let the customer enter a coupon code on its checkout page. |

### 3.4 Reference Proof

| ID | Requirement |
| --- | --- |
| FR-RF-01 | `ReferenceProof.Sign` shall return the lowercase hexadecimal HMAC-SHA256 of the UTF-8 reference, keyed by the HMAC-SHA256 of the UTF-8 label under the UTF-8 webhook secret. |
| FR-RF-02 | `ReferenceProof.Verifies` shall answer true only when the proof given equals the proof `Sign` computes, compared in constant time. |
| FR-RF-03 | `ReferenceProof.Verifies` shall answer false, and never throw, for a null, empty, wrong-length, non-hexadecimal or wrong proof. |
| FR-RF-04 | `ReferenceProofOptions` shall default `Label` to `artur-rios/billing/reference-proof/v1`, `ReferenceField` to `billing_reference` and `ProofField` to `billing_reference_proof`. |
| FR-RF-05 | `ReferenceProofOptions` shall let the app set `Label`, `ReferenceField` and `ProofField`, so proofs an app issued before adopting the library stay valid. |
| FR-RF-06 | Setting a `ReferenceProofOptions` value to null, empty or white space shall throw `ArgumentException`. |
| FR-RF-07 | `ReferenceProof.Sign` shall throw `ArgumentException` for an empty reference or an empty webhook secret. |
| FR-RF-08 | `ReferenceProof.Fields` shall return the two entries a provider puts in a checkout's metadata: the reference under `ReferenceField` and its proof under `ProofField`. |
| FR-RF-09 | `ReferenceProof.ReadVerified` shall return the reference found under `ReferenceField` of a metadata dictionary when the proof under `ProofField` verifies, and null when either is missing or the proof does not verify. |

### 3.5 Settings and Maps

| ID | Requirement |
| --- | --- |
| FR-SE-01 | `PrefixedSettings` shall read the setting `{PREFIX}_{NAME}` through the app's read function. |
| FR-SE-02 | Creating `PrefixedSettings` with a null, empty or white-space prefix shall throw `ArgumentException`. |
| FR-SE-03 | `PrefixedSettings.Required` shall return the trimmed value of a setting that is set. |
| FR-SE-04 | `PrefixedSettings.Required` shall throw a start-up failure naming the full setting name when the setting is missing, empty or white space. |
| FR-SE-05 | `PrefixedSettings.Optional` shall return the trimmed value of a setting that is set, and null when it is missing, empty or white space. |
| FR-SE-06 | `PrefixedSettings.Invalid` shall create a start-up failure naming the full setting name and the expected form, and never the setting's value. |
| FR-SE-07 | `PlanMap.Parse` shall read comma-separated entries, `code:monthlyId:yearlyId` for a plan and `code:id` for a one-off product, trimming each part and ignoring empty entries. |
| FR-SE-08 | `PlanMap` shall match plan and product codes case-insensitively and hold them lower-cased. |
| FR-SE-09 | `PlanMap.Parse` shall fail with a start-up failure naming the setting and the expected form for an entry that is not two or three non-empty parts. |
| FR-SE-10 | `PlanMap.Parse` shall fail with a start-up failure naming the code when a code appears more than once. |
| FR-SE-11 | `PlanMap.Parse` shall fail with a start-up failure naming the provider id when a provider id appears more than once. |
| FR-SE-12 | When the app passes its plan codes, `PlanMap.Parse` shall fail with a start-up failure naming every plan code the map lacks, and every plan code it holds that the app did not pass. |
| FR-SE-13 | `PlanMap` shall return the provider id of a plan code and cycle, or of a product code, and null when it holds none. |
| FR-SE-14 | `PlanMap` shall return the plan code and cycle, or the product code, of a provider id, and null when the id is not in the map. |
| FR-SE-15 | `CouponMap.Parse` shall read comma-separated `code:id` entries with the trimming, case and malformed-entry rules of FR-SE-07 to FR-SE-09. |
| FR-SE-16 | `CouponMap.Parse` shall fail with a start-up failure naming the code, or the provider id, that appears more than once. |
| FR-SE-17 | `CouponMap` shall return the provider discount id of a coupon code, and null when it holds none. |
| FR-SE-18 | An empty or unset coupon map setting shall give an empty `CouponMap`. |

### 3.6 Webhook Helpers

| ID | Requirement |
| --- | --- |
| FR-WH-01 | `SignatureComparison.FixedTimeEquals` shall compare two byte sequences in time that does not depend on where they differ, and answer false for sequences of different lengths. |
| FR-WH-02 | `SignatureComparison.FixedTimeEqualsHex` shall compare expected bytes with a hexadecimal candidate, answering false — never throwing — for a candidate that is null, of odd length or not hexadecimal. |
| FR-WH-03 | `WebhookHeaders.From` shall build a read-only header dictionary whose keys match case-insensitively. |
| FR-WH-04 | `WebhookHeaders.From` shall keep the first value of a header name given more than once, in any case. |
| FR-WH-05 | `WebhookClock.IsWithin` shall answer true when a signing time is within the given tolerance of `now`, before or after it, and false otherwise. |
| FR-WH-06 | `WebhookClock.IsWithin` shall throw `ArgumentOutOfRangeException` for a tolerance that is zero or negative. |

### 3.7 Billing Off

| ID | Requirement |
| --- | --- |
| FR-NB-01 | `NullBillingProvider.Name` shall be `none`. |
| FR-NB-02 | Every provider call of `NullBillingProvider` shall answer Unavailable. |
| FR-NB-03 | `NullBillingProvider.ReadWebhook` shall answer `Invalid` for any headers, body and time. |
| FR-NB-04 | `AddNullBilling` shall register `NullBillingProvider` as the `IBillingProvider` service, as a singleton. |
| FR-NB-05 | `NullBillingProvider` shall need no setting and make no network call. |

---

## 4. Data Model

### 4.0 Identifier Strategy

The library mints no identifiers. Two kinds pass through it, both strings: the **provider's** ids
(checkout, subscription, customer, purchase, event, price, product and discount ids), which are opaque
and kept exactly as the provider gave them; and the **app's** codes and reference (plan, product and
coupon codes, and the reference), which the app chooses. Plan, product and coupon codes are compared
case-insensitively and held lower-cased; references and provider ids are compared exactly.

### 4.1 Entity Relationship Diagram

```mermaid
erDiagram
    CHECKOUT_REQUEST ||--o| CHECKOUT_SESSION : opens
    CHECKOUT_SESSION ||--|| CHECKOUT_STATUS : "stands at"
    CHECKOUT_SESSION ||--o| CHECKOUT_CANCELLATION : "cancel answers"
    WEBHOOK_READING ||--o| BILLING_PROVIDER_EVENT : "Event carries"
    BILLING_PROVIDER_EVENT ||--o| PROVIDER_SUBSCRIPTION : about
    BILLING_PROVIDER_EVENT ||--o| PROVIDER_PURCHASE : about
    PLAN_MAP ||--o{ PRICE : "codes of"
    PLAN_MAP ||--o{ PROVIDER_SUBSCRIPTION : "resolves plan of"
    PLAN_MAP ||--o{ PROVIDER_PURCHASE : "resolves product of"
    COUPON_MAP ||--o{ CHECKOUT_REQUEST : "resolves coupon of"
```

### 4.2 ProviderSubscription Fields

| Field | Type | Constraints | Description |
| --- | --- | --- | --- |
| Id | string | required | The provider's subscription id. |
| CustomerId | string? | optional | The provider's customer id. |
| State | SubscriptionStates | required | The neutral state. |
| RawStatus | string | required, non-empty | The status exactly as the provider reported it. |
| PlanCode | string? | null when the provider id is not in the plan map | The app's plan code. |
| Cycle | BillingCycles? | null with PlanCode | The plan's cycle. |
| Quantity | int | at least 1 | Seats. |
| TrialEndsAt | DateTimeOffset? | optional | End of the trial, when there is one. |
| PeriodEndsAt | DateTimeOffset? | optional | End of the current billing period. |
| CancelsAtPeriodEnd | bool | required | Whether the subscription is set to cancel when its period ends. |
| CancelsAt | DateTimeOffset? | optional | When a scheduled cancellation takes effect. |
| Reference | string? | set only when its proof verified | The app's reference. |

### 4.3 CheckoutStatus and CheckoutCancellation Fields

| Record | Field | Type | Constraints | Description |
| --- | --- | --- | --- | --- |
| CheckoutStatus | State | CheckoutStates | required | The neutral checkout state. |
| CheckoutStatus | RawStatus | string | required, non-empty | The provider's status. |
| CheckoutCancellation | State | CheckoutCancellationStates | required | How the cancel ended. |
| CheckoutCancellation | ExpiresAt | DateTimeOffset? | set exactly when NotCancelable | When the checkout expires on its own. |

### 4.4 ProviderPurchase Fields

| Field | Type | Constraints | Description |
| --- | --- | --- | --- |
| Id | string | required | The provider's id of the purchase (transaction, order or session). |
| CustomerId | string? | optional | The provider's customer id. |
| ProductCode | string? | null when the provider id is not in the plan map | The app's product code. |
| Quantity | int | at least 1 | Units bought. |
| Amount | long | zero or more | Amount paid, in minor units. |
| CurrencyCode | string | three letters, upper-case | ISO 4217 currency. |
| Reference | string? | set only when its proof verified | The app's reference. |

### 4.5 BillingProviderEvent Fields

| Field | Type | Constraints | Description |
| --- | --- | --- | --- |
| EventId | string | required | The provider's event id, for the app's de-duplication. |
| EventType | string | required | The provider's event type, as sent. |
| OccurredAt | DateTimeOffset | required | When the provider says the event occurred. |
| Subscription | ProviderSubscription? | not with Purchase | The subscription the event is about. |
| Purchase | ProviderPurchase? | not with Subscription | The one-off purchase the event is about. |

### 4.6 CheckoutRequest Fields

| Field | Type | Constraints | Description |
| --- | --- | --- | --- |
| Kind | CheckoutKinds | required | Subscription or Purchase. |
| Code | string | required, in the plan map | Plan code or product code. |
| Cycle | BillingCycles? | required for Subscription, absent for Purchase | The plan's cycle. |
| Quantity | int | at least 1; default 1 | Seats or units. |
| Reference | string | required, 1 to 200 characters | The app's reference. |
| CustomerId | string? | optional | The provider's id of a returning customer. |
| CouponCode | string? | optional; in the coupon map when set | The app's coupon code. |
| AllowCustomerCoupons | bool | default false | Let the customer enter a code on the provider's page. |
| Style | CheckoutStyles | required | Hosted or Embedded; no default, since not every provider supports both. |

### 4.7 CheckoutSession and Price Fields

| Record | Field | Type | Constraints | Description |
| --- | --- | --- | --- | --- |
| CheckoutSession | Id | string | required | The provider's checkout id. |
| CheckoutSession | Style | CheckoutStyles | required | The style the session was opened in. |
| CheckoutSession | Url | Uri? | required for Hosted | Where to send the customer, or what the app's page opens. |
| CheckoutSession | ClientSecret | string? | Embedded only | What an embedded checkout needs, when the provider uses one. |
| CheckoutSession | ExpiresAt | DateTimeOffset? | optional | When the provider expires the checkout. |
| Price | Code | string | required | Plan or product code. |
| Price | Cycle | BillingCycles? | null for a one-off product | The plan's cycle. |
| Price | Amount | long | zero or more | Minor units. |
| Price | CurrencyCode | string | three letters, upper-case | ISO 4217 currency. |

---

## 5. Public API Surface

### 5.1 IBillingProvider

| Member | Description | Requirement |
| --- | --- | --- |
| `string Name` | Stable lowercase provider name. | FR-CO-09 |
| `CreateCheckoutAsync(CheckoutRequest, CancellationToken)` → `BillingResult<CheckoutSession>` | Opens a checkout. | FR-CO-01, FR-CK-17 |
| `GetCheckoutStateAsync(string checkoutId, CancellationToken)` → `BillingResult<CheckoutStatus>` | Reads where a checkout stands. | FR-CO-01, FR-SS-08 |
| `CancelCheckoutAsync(string checkoutId, CancellationToken)` → `BillingResult<CheckoutCancellation>` | Cancels a checkout and reports how. | FR-CO-01, FR-SS-10 |
| `ChangePlanAsync(string subscriptionId, string planCode, BillingCycles cycle, CancellationToken)` → `BillingResult<bool>` | Moves a subscription to another plan and cycle. | FR-CO-01 |
| `ChangeQuantityAsync(string subscriptionId, int quantity, CancellationToken)` → `BillingResult<bool>` | Changes a subscription's seats. | FR-CO-01 |
| `CancelSubscriptionAsync(string subscriptionId, CancellationToken)` → `BillingResult<bool>` | Cancels a subscription at once. | FR-CO-01 |
| `GetSubscriptionStateAsync(string subscriptionId, CancellationToken)` → `BillingResult<SubscriptionCancellationStates>` | Reads whether the provider canceled a subscription. | FR-CO-01, FR-SS-06 |
| `CreatePortalSessionAsync(string customerId, string? subscriptionId, CancellationToken)` → `BillingResult<Uri>` | Opens the customer portal. | FR-CO-01 |
| `GetPricesAsync(CancellationToken)` → `BillingResult<IReadOnlyList<Price>>` | Reads every configured price. | FR-CO-01, FR-SS-13 |
| `ReadWebhook(IReadOnlyDictionary<string, string> headers, string body, DateTimeOffset now)` → `WebhookReading` | Authenticates and reads a webhook. | FR-CO-11, FR-CO-12 |

### 5.2 Result, State and Record Types

| Type | Description | Requirement |
| --- | --- | --- |
| `BillingResult<T>`, `BillingOutcomes` | The result model. | FR-CO-02 to FR-CO-08 |
| `BillingCycles` | Monthly, Yearly. | FR-CO-10 |
| `WebhookReading` (`Invalid`, `Unreadable`, `Event`) | A webhook's reading. | FR-CO-11 |
| `SubscriptionStates`, `SubscriptionCancellationStates` | Neutral subscription states. | FR-SS-01, FR-SS-02, FR-SS-06 |
| `ProviderSubscription` | A subscription as reported. | FR-SS-03 to FR-SS-05, FR-SS-16 |
| `CheckoutStates`, `CheckoutStatus` | Neutral checkout state. | FR-SS-07, FR-SS-08 |
| `CheckoutCancellationStates`, `CheckoutCancellation` | How a cancel ended. | FR-SS-09, FR-SS-10 |
| `ProviderPurchase` | A one-off purchase as reported. | FR-SS-11, FR-SS-14 to FR-SS-16 |
| `BillingProviderEvent` | One authentic event. | FR-SS-12 |
| `Price` | A plan or product price. | FR-SS-13 to FR-SS-15 |
| `CheckoutKinds`, `CheckoutStyles`, `CheckoutRequest`, `CheckoutSession` | Checkout requests and sessions. | FR-CK-01 to FR-CK-05, FR-CK-17, FR-CK-18 |

### 5.3 Helpers

| Type | Members | Requirement |
| --- | --- | --- |
| `CheckoutRequestValidator` | `Validate(request, planMap, couponMap, supportedStyles)` → error code or none; `AsResult<T>()` | FR-CK-06 to FR-CK-14 |
| `BillingErrorCodes` | The `billing.` constants | FR-CK-15, FR-CK-16 |
| `ReferenceProof`, `ReferenceProofOptions` | `Sign`, `Verifies`, `Fields`, `ReadVerified` | FR-RF-01 to FR-RF-09 |
| `PrefixedSettings` | `Required`, `Optional`, `Invalid` | FR-SE-01 to FR-SE-06 |
| `PlanMap` | `Parse`, `IdFor`, `Find` | FR-SE-07 to FR-SE-14 |
| `CouponMap` | `Parse`, `IdFor` | FR-SE-15 to FR-SE-18 |
| `SignatureComparison` | `FixedTimeEquals`, `FixedTimeEqualsHex` | FR-WH-01, FR-WH-02 |
| `WebhookHeaders` | `From` | FR-WH-03, FR-WH-04 |
| `WebhookClock` | `IsWithin` | FR-WH-05, FR-WH-06 |
| `NullBillingProvider`, `AddNullBilling(IServiceCollection)` | Billing off | FR-NB-01 to FR-NB-05 |

---

## 6. Non-Functional Requirements

| ID | Category | Requirement |
| --- | --- | --- |
| NFR-01 | Security | The system shall write no log entries. |
| NFR-02 | Security | The system shall compare every signature and proof in constant time. |
| NFR-03 | Security | No exception message the system creates shall contain a setting's value, a secret, a reference or a proof. |
| NFR-04 | Portability | The system shall reference no app and no provider package or SDK. |
| NFR-05 | Portability | The system shall make no network call and read no file. |
| NFR-06 | Compatibility | The system shall target the framework the [Technology Stack Document](Technology%20Stack%20Document.md) names. |
| NFR-07 | Maintainability | Every public type and member shall carry XML documentation, and the build shall produce the documentation file. |
| NFR-08 | Maintainability | The source shall pass `dotnet format --verify-no-changes`. |
| NFR-09 | Testability | No member of the system shall read the system clock; every time it needs is passed in. |
| NFR-10 | Versioning | The package shall follow semantic versioning, starting at `0.1.0`, with every user-visible change recorded in `CHANGELOG.md`. |
| NFR-11 | Thread safety | Every type of the system shall be immutable once created, or safe to use from several threads at once. |

No performance target is defined: the system does no I/O and holds no state.

---

## 7. Cryptographic Checks

The library has a single kind of caller, the app, which may call every operation; there is no
authorization matrix. These checks stand in for it:

| Check | Passes when | Requirement |
| --- | --- | --- |
| Webhook signature | The request is signed with the provider's webhook secret, within its tolerance of `now`, compared in constant time. | FR-CO-12, FR-WH-01, FR-WH-02, FR-WH-05 |
| Reference proof | The proof is the HMAC of the reference under the key derived from the webhook secret and label. | FR-RF-01 to FR-RF-03, FR-RF-09 |
| Key and environment | A provider's key matches its sandbox or live environment; each provider package checks it at start-up. | FR-SE-06 |

---

## 8. Lifecycle Strategy

The library stores nothing, so nothing is created or deleted by it. The lifecycles it reports are the
provider's, through the neutral states:

```mermaid
flowchart TD
    A[Provider reports a status] --> B{Documented by the provider?}
    B -->|No, subscription| C[SubscriptionStates.Unknown, raw status kept]
    B -->|No, checkout| D[Unavailable]
    B -->|Yes| E[Mapped one to one to its neutral state, raw status kept]
    E --> F{Set to cancel at period end?}
    F -->|Yes| G[CancelsAtPeriodEnd true, CancelsAt set]
    F -->|No| H[CancelsAtPeriodEnd false]
```

A subscription asked about with `GetSubscriptionStateAsync` is Canceled only on the provider's own word;
a checkout's cancel reports Canceled, AlreadyExpired, AlreadyPaid or NotCancelable with its expiry.

---

## 9. Traceability

| Feature | Requirements |
| --- | --- |
| F-01 Provider contract and results | FR-CO-01 through FR-CO-12 |
| F-02 Neutral states and records | FR-SS-01 through FR-SS-16 |
| F-03 Checkout requests | FR-CK-01 through FR-CK-18 |
| F-04 Signed references | FR-RF-01 through FR-RF-09 |
| F-05 Provider settings and maps | FR-SE-01 through FR-SE-18 |
| F-06 Webhook authentication helpers | FR-WH-01 through FR-WH-06 |
| F-07 Billing off | FR-NB-01 through FR-NB-05 |

| Area | Code |
| --- | --- |
| Contract and Results | CO |
| Neutral States and Records | SS |
| Checkout Requests | CK |
| Reference Proof | RF |
| Settings and Maps | SE |
| Webhook Helpers | WH |
| Billing Off | NB |

| Business Rule | Realized by |
| --- | --- |
| BR-01 | FR-CO-02, FR-CO-07 |
| BR-02 | FR-CO-05, FR-CO-08 |
| BR-03 | FR-CO-06, FR-CO-08 |
| BR-04 | FR-CK-06, FR-CK-07 |
| BR-05 | FR-RF-08 |
| BR-06 | FR-RF-03, FR-RF-09, FR-SS-16 |
| BR-07 | FR-RF-01, FR-RF-02, FR-RF-04, FR-RF-05 |
| BR-08 | FR-CO-12, FR-WH-05 |
| BR-09 | FR-WH-03, FR-WH-04 |
| BR-10 | FR-CO-11, FR-CO-12, FR-SS-12 |
| BR-11 | FR-SS-01, FR-SS-02 |
| BR-12 | FR-SS-03, FR-SS-04 |
| BR-13 | FR-SS-06 |
| BR-14 | FR-SS-09, FR-SS-10 |
| BR-15 | FR-SS-07, FR-SS-08 |
| BR-16 | FR-CK-03, FR-CK-04, FR-CK-09 |
| BR-17 | FR-CK-05, FR-CK-08 |
| BR-18 | FR-CK-11, FR-CK-18, FR-SE-17 |
| BR-19 | FR-CK-12, FR-CK-17 |
| BR-20 | FR-SE-10, FR-SE-11, FR-SE-12, FR-SE-13 |
| BR-21 | FR-SE-14 |
| BR-22 | FR-SS-13, FR-SS-14, FR-SS-15 |
| BR-23 | FR-SE-01, FR-SE-02 |
| BR-24 | FR-SE-04, FR-SE-06, FR-SE-09 |
| BR-25 | FR-NB-02, FR-NB-03 |
| BR-26 | FR-CO-09, FR-NB-01 |
| BR-27 | FR-SE-15, FR-SE-16 |
| BR-28 | FR-SS-05 |
| BR-29 | FR-CK-13, FR-CK-14, FR-CK-15, FR-CK-16 |
