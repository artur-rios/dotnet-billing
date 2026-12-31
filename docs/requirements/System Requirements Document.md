# System Requirements Document — ArturRios.Billing

## 1. Introduction

### 1.1 Purpose

This document specifies the functional and non-functional requirements for **ArturRios.Billing**, the
provider-neutral billing contract library.

The concrete technology stack — platform and language versions, libraries, and tooling — is defined in
the [Technology Stack Document](Technology%20Stack%20Document.md). This document states requirements
and refers to that one for specific technologies and versions rather than restating them.

"The system" below means the two packages this repository ships: `ArturRios.Billing`, the provider
contract, and `ArturRios.Billing.Gateway`, the payment-gateway contract. Requirements on provider and
gateway packages are stated as what the contracts oblige them to do; each package's own requirements
realize them, and the conformance kit checks them.

### 1.2 Scope

The system covers ten areas: the provider contract and its result model; the neutral states and
records; checkout requests and their validation; the reference proof; settings and the plan and coupon
maps; webhook authentication helpers; billing off; and, in `ArturRios.Billing.Gateway`, the gateway
contract and its results, the gateway operations, and gateway notifications.

### 1.3 Definitions

| Term | Definition |
| --- | --- |
| **Provider call** | Any asynchronous member of `IBillingProvider`. |
| **Gateway call** | Any asynchronous member of `IPaymentGateway` or of an interface extending it. |
| **Gateway package** | A package implementing `IPaymentGateway` for one payment company, such as `ArturRios.Billing.Stripe.Gateway`. |
| **Billing engine** | The app that calls a gateway: it owns its subscriptions and bills, and decides retries and fallback. |
| **Library error code** | A `billing.`-prefixed error code the system itself returns — in a Rejected billing result, or a Declined gateway result — never used by a provider or a company. |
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

    subgraph ArturRios.Billing.Gateway
        GC[Gateway contract and results]
        GO[Gateway operations]
        GN[Gateway notifications]
    end

    ENG[Billing engine] --> GC
    GP[Gateway packages] --> GC
    GP --> GO
    GP --> GN
    GN --> WH
    GO --> CK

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
| FR-CO-13 | `CreateCheckoutAsync`, `CancelCheckoutAsync`, `ChangePlanAsync`, `ChangeQuantityAsync` and `CancelSubscriptionAsync` shall take a required `idempotencyKey`, and the system shall document on each that a repeat with the same key does nothing more than the first call, and that a provider package passes the key to its provider or, for a provider that takes none, says so in its documentation and keeps each call harmless to repeat as BR-47 describes. |
| FR-CO-14 | `IdempotencyKeys.Validate(key)` shall answer `billing.idempotency_key_missing` for a key that is null, empty or white space, `billing.idempotency_key_too_long` for one longer than 255 characters, and no error code otherwise; a provider package checks the key with it, first, and answers its code Rejected with no provider call. |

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
| FR-SS-13 | The system shall define `Price` with a code, a nullable cycle (null for a one-off product) and `Amounts`, a non-empty list of `PriceAmount` (an amount with its currency code), one per currency the price is sold in. |
| FR-SS-14 | Creating a `PriceAmount` or a `ProviderPurchase` with a negative amount, or a `Price` with no amount or with two amounts in the same currency, shall throw `ArgumentException`. |
| FR-SS-15 | Creating a `PriceAmount` or a `ProviderPurchase` with a currency code that is not three ASCII letters shall throw `ArgumentException`; the code shall be stored upper-case. |
| FR-SS-16 | The system shall document on every `Reference` field of `ProviderSubscription` and `ProviderPurchase` that it is set only when the reference's proof verified, and null otherwise. |
| FR-SS-17 | The system shall define `SubscriptionCancellationTimings` with exactly the values Immediately and AtPeriodEnd, and document on `CancelSubscriptionAsync` that Immediately ends the subscription now, and that AtPeriodEnd sets it to cancel at the end of its period, after which it keeps its state, reports `CancelsAtPeriodEnd` and `CancelsAt`, and is answered NotCanceled by `GetSubscriptionStateAsync` until the provider ends it (BR-49). |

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
| FR-CK-13 | `CheckoutRequestValidator` shall answer no error code for a request that passes every check, and shall make its checks in the order FR-CK-06 to FR-CK-12 and then FR-CK-20, answering the first that fails. |
| FR-CK-14 | `CheckoutRequestValidator` shall offer its answer as a Rejected `BillingResult<T>` for any `T`, so a provider can return it unchanged before calling its API. |
| FR-CK-15 | The system shall define `BillingErrorCodes` holding every library error code: `billing.reference_missing`, `billing.reference_too_long`, `billing.quantity_invalid`, `billing.cycle_invalid`, `billing.unknown_plan`, `billing.unknown_product`, `billing.unknown_coupon`, `billing.style_not_supported`, `billing.style_not_configured`, `billing.email_invalid`, `billing.idempotency_key_missing`, `billing.idempotency_key_too_long` and `billing.quantity_not_supported`. |
| FR-CK-16 | Every library error code shall start with `billing.`, a prefix no provider's error code uses. |
| FR-CK-17 | The system shall define `CheckoutSession` with the fields of §4.7; its factory for a Hosted session shall require a URL, and its factory for an Embedded session shall require a URL or a client secret. |
| FR-CK-18 | `CheckoutRequest` shall carry `AllowCustomerCoupons`, asking the provider to let the customer enter a coupon code on its checkout page. |
| FR-CK-19 | `CheckoutRequest` shall carry an optional `CustomerEmail`, which the system shall document a provider uses to find or create its customer and to fill the email on its checkout page, the `CustomerId` winning when both are set (BR-48). |
| FR-CK-20 | `CheckoutRequestValidator` shall answer `billing.email_invalid` for a request whose `CustomerEmail` is set but empty, longer than 254 characters, holds white space, or does not hold exactly one `@` with characters on both sides. |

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
| FR-SE-19 | `PlanMap` shall list every provider id it holds, each once, in the setting's order, as a read-only list. |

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

### 3.8 Gateway Contract and Results (GC)

| ID | Requirement |
| --- | --- |
| FR-GC-01 | The system shall define `IPaymentGateway` with exactly the members listed in §5.4. |
| FR-GC-02 | The system shall define `ICardGateway` and `IPixGateway`, each extending `IPaymentGateway` with exactly the members listed in §5.4. |
| FR-GC-03 | **(later release)** The system shall define `IPixAutomaticoGateway`, extending `IPixGateway` with exactly the member listed in §5.4, for companies that take Pix Automático mandates. No company the family supports offers it to a Brazilian account yet (Stripe's support pages, 2026-12-12), so it ships with the first gateway package that implements it. |
| FR-GC-04 | The system shall define `GatewayResult<T>` with the properties `Outcome`, `Value`, `Code`, `Message`, `CustomerAction` and `OutcomeUnknown`. |
| FR-GC-05 | The system shall define `GatewayOutcomes` with exactly the values Succeeded, Declined, NeedsCustomer and Unavailable. |
| FR-GC-06 | `GatewayResult<T>.Succeeded(value)` shall produce a Succeeded result carrying the value and no code, message or customer action. |
| FR-GC-07 | `GatewayResult<T>.Declined(code, message)` shall produce a Declined result carrying the code, which is required and non-empty, the optional message, and no value. |
| FR-GC-08 | `GatewayResult<T>.NeedsCustomer(customerAction, value)` shall produce a NeedsCustomer result carrying the customer action, which is required and non-empty, and the optional value (such as the payment waiting for the customer). |
| FR-GC-09 | `GatewayResult<T>.Unavailable(message, outcomeUnknown)` shall produce an Unavailable result carrying the optional message, `OutcomeUnknown` as given (true when omitted), and no value, code or customer action; every other outcome has `OutcomeUnknown` false. A gateway package passes false only when it knows the request never reached the company or was refused before the company acted (a refused connection, a rate limit, rejected credentials). |
| FR-GC-10 | The system shall document on `IPaymentGateway` that a gateway call never throws for anything the company or the network does, and that only the caller's own cancellation of its `CancellationToken` may end a call with `OperationCanceledException`. |
| FR-GC-11 | The system shall document on `GatewayOutcomes` that Declined is never to be retried unchanged nor sent to another company; that an Unavailable whose outcome is known may be retried or sent to another company or method; that after an Unavailable whose outcome is unknown, from a call that moves money or saves a card, the engine settles what happened (by the same call with the same idempotency key, the company's event, or `FindPaymentAsync`) before charging the bill anywhere else; and that NeedsCustomer waits for a step only the customer can take. |
| FR-GC-12 | The system shall document on `IPaymentGateway.Company` that it is a stable, lowercase identifier usable as a URL path segment, and on `IPaymentGateway.Currencies` that it is a non-empty set of the upper-case ISO 4217 codes the company can charge on the configured account. |
| FR-GC-13 | The system shall define `Money` with `Amount` (whole minor units) and `CurrencyCode`; creating one with a negative amount, or a currency code that is not three ASCII letters, shall throw `ArgumentException`, and the code shall be stored upper-case. |
| FR-GC-14 | The system shall define `GatewayErrorCodes` holding every library error code the gateway contract uses: `billing.credentials_invalid`, `billing.reference_missing`, `billing.reference_too_long`, `billing.token_missing`, `billing.idempotency_key_missing`, `billing.idempotency_key_too_long`, `billing.amount_invalid`, `billing.currency_not_supported`, `billing.pix_currency_invalid` and `billing.card_currency_mismatch`; `billing.reference_missing`, `billing.reference_too_long`, `billing.idempotency_key_missing` and `billing.idempotency_key_too_long` shall equal `BillingErrorCodes`' constants of the same name. |
| FR-GC-15 | `GatewayRequestValidator` shall check a gateway request against the gateway's `Currencies` and answer, in this order, the first that applies: `billing.reference_missing` or `billing.reference_too_long` (as FR-CK-06 and FR-CK-07); `billing.token_missing` for an empty entry, method, customer or payment token the request requires; `billing.idempotency_key_missing` or `billing.idempotency_key_too_long` (over 255 characters); `billing.amount_invalid` (FR-GO-02, FR-GO-08, FR-GO-11); `billing.pix_currency_invalid` for a Pix request not in BRL; `billing.currency_not_supported` for a currency not in `Currencies`. |
| FR-GC-16 | `GatewayRequestValidator` shall answer no code for a request that passes every check, and shall offer its answer as a Declined `GatewayResult<T>` for any `T`, so a gateway package can return it unchanged before calling the company. |
| FR-GC-17 | The system shall document that `billing.card_currency_mismatch` is answered by the gateway package, from the card's issuing country the company reports, before it asks the company to charge the card, since the library cannot know the country (BR-37). |
| FR-GC-18 | The system shall define `IPaymentGatewayFactory` with exactly the members listed in §5.4, and `GatewayCredentialField` with a `Name`, a `Label` and `IsSecret`. |
| FR-GC-19 | `IPaymentGatewayFactory.Create` shall answer Succeeded with a gateway for the account the credentials name, whose `Company` equals the factory's. |
| FR-GC-20 | `IPaymentGatewayFactory.Create` shall answer Declined with `billing.credentials_invalid` for a credential field that is missing, empty or malformed, its message naming the field and never its value. |
| FR-GC-21 | The system shall document that `IPaymentGatewayFactory.Create` makes no network call, and that the engine checks the credentials with the company through the created gateway's `CheckCredentialsAsync`. |

### 3.9 Gateway Operations (GO)

| ID | Requirement |
| --- | --- |
| FR-GO-01 | The system shall define `CardEntryModes` with exactly the values Pay, PayAndSave and Save. |
| FR-GO-02 | The system shall define `CardEntryRequest` and `CardConfirmationRequest` with the fields of §4.8; their amount shall be greater than zero in the Pay and PayAndSave modes and zero in the Save mode, which the validator answers `billing.amount_invalid` otherwise. |
| FR-GO-03 | The system shall define `CardEntry` with the fields of §4.8, and document that its `ClientKey` and `ClientData` are safe to send to the browser and never hold a secret key. |
| FR-GO-04 | The system shall document on `ICardGateway.PrepareCardEntryAsync` that it returns what the browser needs to show the company's card fields and charges nothing. |
| FR-GO-05 | The system shall document on `ICardGateway.ConfirmCardAsync` that it confirms the card the customer typed, by its entry token: a Succeeded answer carries a `CardConfirmation` with its `ConfirmationId` and, in Pay mode, a payment; in PayAndSave mode, a payment and the saved method; in Save mode, the saved method only. Creating a complete `CardConfirmation` that breaks this shall throw `ArgumentException`. |
| FR-GO-06 | `ConfirmCardAsync` and `ChargeSavedMethodAsync` shall answer NeedsCustomer, with the company's customer action, when the company asks for a step only the customer can take: `ChargeSavedMethodAsync` with the payment in the NeedsCustomer state, and `ConfirmCardAsync`, in every mode, with a pending `CardConfirmation` holding its `ConfirmationId`, the payment in the NeedsCustomer state in Pay and PayAndSave modes, and no saved method. |
| FR-GO-07 | The system shall define `SavedMethod` with the fields of §4.8; creating one whose `Last4` is not four digits, whose `ExpiryMonth` is not 1 to 12, or whose `IssuerCountry` is set but not two ASCII letters shall throw `ArgumentException`; the country shall be stored upper-case. |
| FR-GO-08 | The system shall define `SavedMethodCharge` with the fields of §4.8, its amount greater than zero, and document on `ChargeSavedMethodAsync` that it charges the saved method with the customer absent (off-session). |
| FR-GO-09 | The system shall define `GatewayPayment` with the fields of §4.8, and `GatewayPaymentStates` with exactly the values Pending, Succeeded, Failed, NeedsCustomer and Canceled. |
| FR-GO-10 | The system shall document that a charge answered Succeeded may carry a payment still Pending, which only a gateway event or `GetPaymentAsync` settles. |
| FR-GO-11 | The system shall define `RefundRequest` with the fields of §4.8, its amount greater than zero, and document on `RefundAsync` that it refunds the whole payment or part of it, and that a refund beyond what is left to refund is Declined with the company's code. |
| FR-GO-12 | The system shall define `GatewayRefund` with the fields of §4.8, and `GatewayRefundStates` with exactly the values Pending, Succeeded and Failed. |
| FR-GO-13 | The system shall document on `GetPaymentAsync` that it reads a payment's current state at the company, and that a payment id the company does not know is Declined with the company's code. |
| FR-GO-14 | The system shall document on `RemoveSavedMethodAsync` that it answers Succeeded with true when the company removed the method, and Succeeded with false when the company no longer held it. |
| FR-GO-15 | The system shall document on `CheckCredentialsAsync` that it answers Succeeded with true when the company accepts the configured credentials, Declined when it refuses them, and Unavailable when it cannot be reached. |
| FR-GO-16 | The system shall define `PixChargeRequest` and `PixCharge` with the fields of §4.8, and document on `IPixGateway.StartPixPaymentAsync` that it returns the QR code payload to show the customer, and that the payment is confirmed only by a gateway event or `GetPaymentAsync`. |
| FR-GO-17 | The system shall document that a gateway package passes every request's idempotency key to the company, or, for a company that takes none, says so in its documentation so the engine finds the payment by its reference before a retry, and documents how long its company keeps an idempotency key (BR-34). |
| FR-GO-18 | The system shall document that a gateway package stores every request's `Reference` with the company's object, and reports it in the gateway events about that object. |
| FR-GO-19 | **(later release)** The system shall define `PixMandateRequest` and `PixMandate` with the fields of §4.8, and document on `StartPixMandateAsync` that it starts a Pix Automático authorization the customer approves in their bank app, after which the mandate is charged through `ChargeSavedMethodAsync` with the mandate as the saved method. |
| FR-GO-20 | The system shall document on `FindPaymentAsync` that it answers Succeeded with the payment the company holds under the engine's reference, the latest when there are several, or Succeeded with null when it holds none; and that a package documents how soon after a request the company can find it by reference, before which a null answer settles nothing. |
| FR-GO-21 | The system shall document on `ICardGateway.GetCardConfirmationAsync` that it reads a card confirmation by its `ConfirmationId`: Succeeded with the complete `CardConfirmation` (FR-GO-05) once the customer's step succeeded; NeedsCustomer with the customer action while it is still open; Declined with the company's code when it failed; and Declined with the company's code for an id the company does not know. |
| FR-GO-22 | The system shall document on `GetSavedMethodAsync` that it reads a saved method as the company holds it now, such as after a MethodUpdated event: Succeeded with the `SavedMethod` (FR-GO-07), its card details as the company holds them; and Declined with the company's code for a token the company does not know or a method it no longer holds. |

### 3.10 Gateway Notifications (GN)

| ID | Requirement |
| --- | --- |
| FR-GN-01 | The system shall define `GatewayNotification` with the fields of §4.8, its headers built with `WebhookHeaders.From`, so they match case-insensitively. |
| FR-GN-02 | The system shall define `NotificationOutcomes` with exactly the values Accepted, Refused, Ignored and Unavailable, and `NotificationResult` carrying the outcome and an event set exactly when the outcome is Accepted; creating one that breaks this shall throw `ArgumentException`. |
| FR-GN-03 | The system shall define `GatewayEvent` with the fields of §4.8, and `GatewayEventTypes` with exactly the values PaymentSucceeded, PaymentFailed, PaymentNeedsCustomer, RefundSucceeded, RefundFailed, DisputeOpened, DisputeUpdated, DisputeClosed, MethodSaved, MethodSaveFailed, MethodUpdated and MethodRemoved. |
| FR-GN-04 | The system shall document on `ReadNotificationAsync` that it parses a notification's body only after the signature, or the company's equivalent check, verifies against the `now` passed in, and answers Refused for a missing, malformed, stale or wrong signature, without throwing. |
| FR-GN-05 | The system shall document that a verified notification of a kind `GatewayEventTypes` does not cover is Ignored. |
| FR-GN-06 | The system shall document that an Accepted event carries the company's own event id, the id of the object it names, the reference the engine set on that object when there is one, and the time the company says it occurred; and that the object is, by type, the payment (Payment events), the refund (Refund events), the disputed payment, with the dispute's id in `DisputeId` (Dispute events), the card confirmation's `ConfirmationId` (MethodSaved, MethodSaveFailed), or the saved method's token (MethodUpdated, MethodRemoved) (BR-46). |
| FR-GN-07 | The system shall document that a company which signs nothing is verified by reading the named object back from the company, and that a reading that cannot reach the company answers Unavailable, so the engine is asked again. |
| FR-GN-08 | The system shall document on `ReadNotificationAsync` that it never acts on a notification. |
| FR-GN-09 | The system shall define `GatewayDisputeOutcomes` with exactly the values Won and Lost, and require a DisputeClosed event to carry how the dispute ended in `DisputeOutcome`, which no other event carries; creating an event that breaks this shall throw `ArgumentException`. |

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
| CustomerEmail | string? | optional; well formed when set, at most 254 characters | The customer's email, for a provider to find or create its customer; `CustomerId` wins when both are set. |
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
| Price | Amounts | IReadOnlyList&lt;PriceAmount&gt; | at least one; no currency twice | One amount per currency the price is sold in. |
| PriceAmount | Amount | long | zero or more | Minor units. |
| PriceAmount | CurrencyCode | string | three letters, upper-case | ISO 4217 currency. |

### 4.8 Gateway Records

```mermaid
erDiagram
    CARD_ENTRY_REQUEST ||--|| CARD_ENTRY : prepares
    CARD_CONFIRMATION_REQUEST ||--|| CARD_CONFIRMATION : confirms
    CARD_CONFIRMATION ||--o| GATEWAY_PAYMENT : "pays (Pay, PayAndSave)"
    CARD_CONFIRMATION ||--o| SAVED_METHOD : "saves (PayAndSave, Save)"
    SAVED_METHOD ||--o{ GATEWAY_PAYMENT : "charged by SavedMethodCharge"
    GATEWAY_PAYMENT ||--o{ GATEWAY_REFUND : refunded
    PIX_CHARGE ||--|| GATEWAY_PAYMENT : "is a"
    NOTIFICATION_RESULT ||--o| GATEWAY_EVENT : "Accepted carries"
```

| Record | Field | Type | Constraints | Description |
| --- | --- | --- | --- | --- |
| Money | Amount | long | zero or more | Minor units. |
| Money | CurrencyCode | string | three letters, upper-case | ISO 4217 currency. |
| GatewayResult&lt;T&gt; | Outcome | GatewayOutcomes | required | How the call ended. |
| GatewayResult&lt;T&gt; | Value | T? | Succeeded; optional with NeedsCustomer | What the call produced. |
| GatewayResult&lt;T&gt; | Code | string? | Declined only, required there | The refuser's code: the company's, the issuer's, or a `billing.` code. |
| GatewayResult&lt;T&gt; | Message | string? | optional | The company's message, for the engine's records; never shown to customers as is. |
| GatewayResult&lt;T&gt; | CustomerAction | string? | NeedsCustomer only, required there | What the company's browser library needs to run the customer's step. |
| GatewayResult&lt;T&gt; | OutcomeUnknown | bool | true only with Unavailable | The company may have acted: the engine settles what happened before charging elsewhere (BR-32). |
| CardEntryRequest | Amount | Money | above zero to pay; zero to save | What will be charged, or the currency a saved card will be charged in. |
| CardEntryRequest | Mode | CardEntryModes | required | Pay, PayAndSave or Save. |
| CardEntryRequest | Reference | string | 1 to 200 characters | The engine's identifier for the payment or method. |
| CardEntryRequest | CustomerToken | string? | optional | The company's customer, when the engine already has one. |
| CardEntry | Company | string | required | The gateway's company name. |
| CardEntry | ClientKey | string | required | The company's publishable or public key. |
| CardEntry | ClientData | IReadOnlyDictionary&lt;string, string&gt; | may be empty | Anything else the company's browser library needs (amount, currency, mode). |
| CardConfirmationRequest | EntryToken | string | required | The opaque token the browser library returned. |
| CardConfirmationRequest | Amount | Money | as CardEntryRequest | The same amount the entry was prepared for. |
| CardConfirmationRequest | Mode | CardEntryModes | required | As prepared. |
| CardConfirmationRequest | Reference | string | 1 to 200 characters | As prepared. |
| CardConfirmationRequest | IdempotencyKey | string | 1 to 255 characters | The engine's key for this confirmation. |
| CardConfirmationRequest | CustomerToken | string? | optional | As prepared. |
| CardConfirmation | ConfirmationId | string | required | The company's id for this confirmation, read back by `GetCardConfirmationAsync`. |
| CardConfirmation | Payment | GatewayPayment? | set in Pay and PayAndSave | The payment made, or waiting for the customer. |
| CardConfirmation | Method | SavedMethod? | set in PayAndSave and Save once complete; unset while the customer's step is open | The card saved. |
| SavedMethod | Token | string | required | The company's token for the card. |
| SavedMethod | CustomerToken | string | required | The company's customer the card is saved to. |
| SavedMethod | Brand | string | required | The card brand, as the company names it. |
| SavedMethod | Last4 | string | four digits | The card's last four digits. |
| SavedMethod | ExpiryMonth | int | 1 to 12 | Expiry month. |
| SavedMethod | ExpiryYear | int | four digits | Expiry year. |
| SavedMethod | IssuerCountry | string? | two letters, upper-case, when known | The card issuer's ISO 3166-1 country. |
| SavedMethodCharge | MethodToken | string | required | The saved method to charge. |
| SavedMethodCharge | CustomerToken | string | required | Its customer. |
| SavedMethodCharge | Amount | Money | above zero | What to charge. |
| SavedMethodCharge | Reference | string | 1 to 200 characters | The engine's identifier for the payment. |
| SavedMethodCharge | IdempotencyKey | string | 1 to 255 characters | The engine's key for this charge. |
| GatewayPayment | PaymentId | string | required | The company's payment id. |
| GatewayPayment | Amount | Money | above zero | What the payment is for. |
| GatewayPayment | State | GatewayPaymentStates | required | Pending, Succeeded, Failed, NeedsCustomer or Canceled. |
| GatewayPayment | MethodToken | string? | optional | The saved method charged, when there is one. |
| RefundRequest | PaymentId | string | required | The payment to refund. |
| RefundRequest | Amount | Money | above zero | What to refund. |
| RefundRequest | IdempotencyKey | string | 1 to 255 characters | The engine's key for this refund. |
| GatewayRefund | RefundId | string | required | The company's refund id. |
| GatewayRefund | PaymentId | string | required | The payment refunded. |
| GatewayRefund | Amount | Money | above zero | What was refunded. |
| GatewayRefund | State | GatewayRefundStates | required | Pending, Succeeded or Failed. |
| PixChargeRequest | Amount | Money | above zero, BRL | What to charge. |
| PixChargeRequest | Reference | string | 1 to 200 characters | The engine's identifier for the payment. |
| PixChargeRequest | ExpiresAt | DateTimeOffset | required | When the QR code stops being payable. |
| PixChargeRequest | IdempotencyKey | string | 1 to 255 characters | The engine's key for this charge. |
| PixCharge | PaymentId | string | required | The company's payment id. |
| PixCharge | QrCodePayload | string | required | The copy-and-paste code, also encoded in the QR code. |
| PixCharge | QrCodeImage | Uri? | optional | An image of the QR code, when the company hosts one. |
| PixCharge | ExpiresAt | DateTimeOffset | required | When the company stops accepting it. |
| PixMandateRequest *(later release)* | MaximumAmount | Money | above zero, BRL | The most one charge may take. |
| PixMandateRequest *(later release)* | Schedule | string | the company's schedule name, such as `monthly` | How often the engine may charge. |
| PixMandateRequest *(later release)* | StartsOn | DateOnly | the company's minimum notice | First day a charge may happen. |
| PixMandateRequest *(later release)* | Reference | string | 1 to 200 characters | The engine's identifier for the authorization. |
| PixMandateRequest *(later release)* | IdempotencyKey | string | 1 to 255 characters | The engine's key for this request. |
| PixMandate *(later release)* | MandateToken | string | required | The company's token for the mandate, charged as a saved method. |
| PixMandate *(later release)* | CustomerAction | string | required | What the customer must approve in their bank app. |
| GatewayNotification | Headers | IReadOnlyDictionary&lt;string, string&gt; | case-insensitive | The request's headers. |
| GatewayNotification | Body | string | required | The request's body, unparsed. |
| NotificationResult | Outcome | NotificationOutcomes | required | Accepted, Refused, Ignored or Unavailable. |
| NotificationResult | Event | GatewayEvent? | set exactly when Accepted | The neutral event. |
| GatewayEvent | EventId | string | required | The company's event id, for applying each at most once. |
| GatewayEvent | Type | GatewayEventTypes | required | What happened. |
| GatewayEvent | ObjectId | string | required | The object it names, by type (FR-GN-06): a payment, a refund, the disputed payment, a card confirmation or a saved method. |
| GatewayEvent | DisputeId | string? | set on Dispute events only | The company's dispute id. |
| GatewayEvent | DisputeOutcome | GatewayDisputeOutcomes? | set on DisputeClosed events only | How the dispute ended: Won when the seller keeps the money, Lost when it went back to the customer's bank. |
| GatewayEvent | Reference | string? | optional | The reference the engine set on that object. |
| GatewayEvent | OccurredAt | DateTimeOffset | required | When the company says it occurred. |

---

## 5. Public API Surface

### 5.1 IBillingProvider

| Member | Description | Requirement |
| --- | --- | --- |
| `string Name` | Stable lowercase provider name. | FR-CO-09 |
| `CreateCheckoutAsync(CheckoutRequest, string idempotencyKey, CancellationToken)` → `BillingResult<CheckoutSession>` | Opens a checkout. | FR-CO-01, FR-CO-13, FR-CK-17 |
| `GetCheckoutStateAsync(string checkoutId, CancellationToken)` → `BillingResult<CheckoutStatus>` | Reads where a checkout stands. | FR-CO-01, FR-SS-08 |
| `CancelCheckoutAsync(string checkoutId, string idempotencyKey, CancellationToken)` → `BillingResult<CheckoutCancellation>` | Cancels a checkout and reports how. | FR-CO-01, FR-CO-13, FR-SS-10 |
| `ChangePlanAsync(string subscriptionId, string planCode, BillingCycles cycle, string idempotencyKey, CancellationToken)` → `BillingResult<bool>` | Moves a subscription to another plan and cycle. | FR-CO-01, FR-CO-13 |
| `ChangeQuantityAsync(string subscriptionId, int quantity, string idempotencyKey, CancellationToken)` → `BillingResult<bool>` | Changes a subscription's seats. | FR-CO-01, FR-CO-13 |
| `CancelSubscriptionAsync(string subscriptionId, SubscriptionCancellationTimings timing, string idempotencyKey, CancellationToken)` → `BillingResult<bool>` | Cancels a subscription at once or at the end of its period. | FR-CO-01, FR-CO-13, FR-SS-17 |
| `GetSubscriptionStateAsync(string subscriptionId, CancellationToken)` → `BillingResult<SubscriptionCancellationStates>` | Reads whether the provider canceled a subscription. | FR-CO-01, FR-SS-06 |
| `CreatePortalSessionAsync(string customerId, string? subscriptionId, CancellationToken)` → `BillingResult<Uri>` | Opens the customer portal. | FR-CO-01 |
| `GetPricesAsync(CancellationToken)` → `BillingResult<IReadOnlyList<Price>>` | Reads every configured price, each with its amount in every currency it is sold in. | FR-CO-01, FR-SS-13 |
| `ReadWebhook(IReadOnlyDictionary<string, string> headers, string body, DateTimeOffset now)` → `WebhookReading` | Authenticates and reads a webhook. | FR-CO-11, FR-CO-12 |

### 5.2 Result, State and Record Types

| Type | Description | Requirement |
| --- | --- | --- |
| `BillingResult<T>`, `BillingOutcomes` | The result model. | FR-CO-02 to FR-CO-08 |
| `BillingCycles` | Monthly, Yearly. | FR-CO-10 |
| `WebhookReading` (`Invalid`, `Unreadable`, `Event`) | A webhook's reading. | FR-CO-11 |
| `SubscriptionStates`, `SubscriptionCancellationStates`, `SubscriptionCancellationTimings` | Neutral subscription states, and when a cancellation applies. | FR-SS-01, FR-SS-02, FR-SS-06, FR-SS-17 |
| `ProviderSubscription` | A subscription as reported. | FR-SS-03 to FR-SS-05, FR-SS-16 |
| `CheckoutStates`, `CheckoutStatus` | Neutral checkout state. | FR-SS-07, FR-SS-08 |
| `CheckoutCancellationStates`, `CheckoutCancellation` | How a cancel ended. | FR-SS-09, FR-SS-10 |
| `ProviderPurchase` | A one-off purchase as reported. | FR-SS-11, FR-SS-14 to FR-SS-16 |
| `BillingProviderEvent` | One authentic event. | FR-SS-12 |
| `Price`, `PriceAmount` | A plan or product price, one amount per currency. | FR-SS-13 to FR-SS-15 |
| `CheckoutKinds`, `CheckoutStyles`, `CheckoutRequest`, `CheckoutSession` | Checkout requests and sessions. | FR-CK-01 to FR-CK-05, FR-CK-17, FR-CK-18 |

### 5.3 Helpers

| Type | Members | Requirement |
| --- | --- | --- |
| `CheckoutRequestValidator` | `Validate(request, planMap, couponMap, supportedStyles)` → error code or none; `AsResult<T>()` | FR-CK-06 to FR-CK-14, FR-CK-20 |
| `IdempotencyKeys` | `Validate(key)` → error code or none | FR-CO-14 |
| `BillingErrorCodes` | The `billing.` constants | FR-CK-15, FR-CK-16 |
| `ReferenceProof`, `ReferenceProofOptions` | `Sign`, `Verifies`, `Fields`, `ReadVerified` | FR-RF-01 to FR-RF-09 |
| `PrefixedSettings` | `Required`, `Optional`, `Invalid` | FR-SE-01 to FR-SE-06 |
| `PlanMap` | `Parse`, `IdFor`, `Find`, `ProviderIds` | FR-SE-07 to FR-SE-14, FR-SE-19 |
| `CouponMap` | `Parse`, `IdFor` | FR-SE-15 to FR-SE-18 |
| `SignatureComparison` | `FixedTimeEquals`, `FixedTimeEqualsHex` | FR-WH-01, FR-WH-02 |
| `WebhookHeaders` | `From` | FR-WH-03, FR-WH-04 |
| `WebhookClock` | `IsWithin` | FR-WH-05, FR-WH-06 |
| `NullBillingProvider`, `AddNullBilling(IServiceCollection)` | Billing off | FR-NB-01 to FR-NB-05 |

### 5.4 Gateway Interfaces (`ArturRios.Billing.Gateway`)

| Interface | Member | Description | Requirement |
| --- | --- | --- | --- |
| `IPaymentGatewayFactory` | `string Company` | The company whose gateways it creates. | FR-GC-18 |
| `IPaymentGatewayFactory` | `IReadOnlyList<GatewayCredentialField> CredentialFields` | The credential fields an account needs, and which are secret. | FR-GC-18 |
| `IPaymentGatewayFactory` | `Create(IReadOnlyDictionary<string, string> credentials)` → `GatewayResult<IPaymentGateway>` | Creates one account's gateway, with no network call. | FR-GC-19 to FR-GC-21 |
| `IPaymentGateway` | `string Company` | Stable lowercase company name. | FR-GC-12 |
| `IPaymentGateway` | `IReadOnlySet<string> Currencies` | The currencies the account can charge. | FR-GC-12 |
| `IPaymentGateway` | `CheckCredentialsAsync(CancellationToken)` → `GatewayResult<bool>` | Checks the configured credentials with the company. | FR-GO-15 |
| `IPaymentGateway` | `ChargeSavedMethodAsync(SavedMethodCharge, CancellationToken)` → `GatewayResult<GatewayPayment>` | Charges a saved method off-session. | FR-GO-06, FR-GO-08, FR-GO-10 |
| `IPaymentGateway` | `RefundAsync(RefundRequest, CancellationToken)` → `GatewayResult<GatewayRefund>` | Refunds a payment, whole or in part. | FR-GO-11 |
| `IPaymentGateway` | `GetPaymentAsync(string paymentId, CancellationToken)` → `GatewayResult<GatewayPayment>` | Reads a payment's state. | FR-GO-13 |
| `IPaymentGateway` | `FindPaymentAsync(string reference, CancellationToken)` → `GatewayResult<GatewayPayment?>` | Finds the payment the company holds under the engine's reference. | FR-GO-20 |
| `IPaymentGateway` | `GetSavedMethodAsync(string methodToken, CancellationToken)` → `GatewayResult<SavedMethod>` | Reads a saved method as the company holds it now. | FR-GO-22 |
| `IPaymentGateway` | `RemoveSavedMethodAsync(string methodToken, CancellationToken)` → `GatewayResult<bool>` | Removes a saved method at the company. | FR-GO-14 |
| `IPaymentGateway` | `ReadNotificationAsync(GatewayNotification, DateTimeOffset now, CancellationToken)` → `NotificationResult` | Verifies and reads a company notification. | FR-GN-04 to FR-GN-08 |
| `ICardGateway` | `PrepareCardEntryAsync(CardEntryRequest, CancellationToken)` → `GatewayResult<CardEntry>` | What the browser needs for the company's card fields. | FR-GO-04 |
| `ICardGateway` | `ConfirmCardAsync(CardConfirmationRequest, CancellationToken)` → `GatewayResult<CardConfirmation>` | Confirms the typed card: pays, saves, or both. | FR-GO-05, FR-GO-06 |
| `ICardGateway` | `GetCardConfirmationAsync(string confirmationId, CancellationToken)` → `GatewayResult<CardConfirmation>` | Reads a confirmation back once the customer's step is done. | FR-GO-21 |
| `IPixGateway` | `StartPixPaymentAsync(PixChargeRequest, CancellationToken)` → `GatewayResult<PixCharge>` | Starts a Pix payment. | FR-GO-16 |
| `IPixAutomaticoGateway` *(later release)* | `StartPixMandateAsync(PixMandateRequest, CancellationToken)` → `GatewayResult<PixMandate>` | Starts a Pix Automático authorization. | FR-GC-03, FR-GO-19 |

### 5.5 Gateway Types and Helpers

| Type | Description | Requirement |
| --- | --- | --- |
| `GatewayResult<T>`, `GatewayOutcomes` | The gateway result model. | FR-GC-04 to FR-GC-11 |
| `Money` | An amount in minor units with its currency. | FR-GC-13 |
| `GatewayCredentialField` | One credential field a company needs. | FR-GC-18 |
| `GatewayErrorCodes` | The gateway's `billing.` constants. | FR-GC-14, FR-GC-17 |
| `GatewayRequestValidator` | `Validate(request, currencies)` → code or none; `AsResult<T>()` | FR-GC-15, FR-GC-16 |
| `CardEntryModes`, `CardEntryRequest`, `CardEntry`, `CardConfirmationRequest`, `CardConfirmation` | Card entry and confirmation. | FR-GO-01 to FR-GO-06, FR-GO-21 |
| `SavedMethod`, `SavedMethodCharge` | Saved methods and their charges. | FR-GO-07, FR-GO-08 |
| `GatewayPayment`, `GatewayPaymentStates` | Payments. | FR-GO-09, FR-GO-10, FR-GO-20 |
| `RefundRequest`, `GatewayRefund`, `GatewayRefundStates` | Refunds. | FR-GO-11, FR-GO-12 |
| `PixChargeRequest`, `PixCharge` | Pix payments. | FR-GO-16 |
| `PixMandateRequest`, `PixMandate` *(later release)* | Pix Automático authorizations. | FR-GO-19 |
| `GatewayNotification`, `NotificationResult`, `NotificationOutcomes`, `GatewayEvent`, `GatewayEventTypes`, `GatewayDisputeOutcomes` | Notifications. | FR-GN-01 to FR-GN-03, FR-GN-09 |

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
| NFR-12 | Portability | `ArturRios.Billing.Gateway` shall reference only `ArturRios.Billing` and the abstractions `ArturRios.Billing` already uses; `ArturRios.Billing` shall not reference `ArturRios.Billing.Gateway`. |
| NFR-13 | Versioning | The two packages shall share one version and be released together, from one tag. |
| NFR-14 | Security | No type of `ArturRios.Billing.Gateway` shall have a field for a card number, a security code or any card data beyond BR-35's. |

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
| Gateway notification | The notification is verified by the company's signature, within its tolerance of `now`, or, for a company that signs nothing, by reading the object back from the company. | FR-GN-04, FR-GN-07, FR-WH-01, FR-WH-05 |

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
| F-01 Provider contract and results | FR-CO-01 through FR-CO-14 |
| F-02 Neutral states and records | FR-SS-01 through FR-SS-17 |
| F-03 Checkout requests | FR-CK-01 through FR-CK-20 |
| F-04 Signed references | FR-RF-01 through FR-RF-09 |
| F-05 Provider settings and maps | FR-SE-01 through FR-SE-19 |
| F-06 Webhook authentication helpers | FR-WH-01 through FR-WH-06 |
| F-07 Billing off | FR-NB-01 through FR-NB-05 |
| F-08 Payment-gateway contract | FR-GC-01 through FR-GC-21, FR-GO-01 through FR-GO-22, FR-GN-01 through FR-GN-09 |
| F-09 Prices in several currencies | FR-SS-13 through FR-SS-15 |

| Area | Code |
| --- | --- |
| Contract and Results | CO |
| Neutral States and Records | SS |
| Checkout Requests | CK |
| Reference Proof | RF |
| Settings and Maps | SE |
| Webhook Helpers | WH |
| Billing Off | NB |
| Gateway Contract and Results | GC |
| Gateway Operations | GO |
| Gateway Notifications | GN |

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
| BR-30 | FR-GC-04, FR-GC-10 |
| BR-31 | FR-GC-07, FR-GC-11, FR-GC-16 |
| BR-32 | FR-GC-04, FR-GC-09, FR-GC-11, FR-GO-20 |
| BR-33 | FR-GC-08, FR-GO-06, FR-GO-21 |
| BR-34 | FR-GC-15, FR-GO-17, FR-GO-20 |
| BR-35 | FR-GO-03, FR-GO-07 |
| BR-36 | FR-GC-13, FR-GO-02, FR-GO-08, FR-GO-11 |
| BR-37 | FR-GC-14, FR-GC-17 |
| BR-38 | FR-GC-15, FR-GO-16 |
| BR-39 | FR-GN-02, FR-GN-04, FR-GN-05, FR-GN-07, FR-GN-08 |
| BR-40 | FR-GN-06 |
| BR-41 | FR-GC-01, FR-GC-02, FR-GC-03 |
| BR-42 | FR-SS-13, FR-SS-14 |
| BR-43 | FR-GC-12 |
| BR-44 | FR-SE-01, FR-SE-04 |
| BR-45 | FR-GC-18, FR-GC-19, FR-GC-20, FR-GC-21 |
| BR-46 | FR-GN-03, FR-GN-06, FR-GN-09 |
| BR-47 | FR-CO-13, FR-CO-14 |
| BR-48 | FR-CK-19, FR-CK-20 |
| BR-49 | FR-SS-17 |
