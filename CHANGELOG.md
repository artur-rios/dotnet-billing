# Changelog

All notable changes to `ArturRios.Billing` and `ArturRios.Billing.Gateway` are recorded in this file. The two
packages share one version.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.4.0] - 2026-12-31

### Added

- `PlanMap.ProviderIds`: every provider id the map holds, each once, in the setting's order (a plan's monthly id,
  then its yearly id), as a read-only list (FR-SE-19). A provider package can now ask its provider for exactly the
  prices the app sells, and name a mapped id its provider no longer lists; until now the map could only look an id
  up.

## [0.3.0] - 2026-12-15

### Added

- `GatewayEvent.DisputeOutcome` and `GatewayDisputeOutcomes` (Won, Lost): a DisputeClosed event says how the dispute
  ended, so an engine can act on a lost one, such as suspending the subscription it was paid for (FR-GN-09). The
  constructor takes it as its last, optional argument.

### Upgrading from 0.2.x

- A gateway package passes the outcome when it creates a DisputeClosed event: creating one without it, or another
  event with one, throws `ArgumentException`.

## [0.2.0] - 2026-12-14

### Added

- `IPaymentGateway.GetSavedMethodAsync` reads a saved method as the company holds it now, so an engine can take a
  card's new expiry or number after a MethodUpdated event (FR-GO-22): Succeeded with the `SavedMethod`, Declined with
  the company's code for a method the company no longer holds, or Unavailable.

### Upgrading from 0.1.x

- A gateway package implements `GetSavedMethodAsync`; nothing changes for an engine that does not call it.

## [0.1.0] - 2026-12-12

### Added

- The `ArturRios.Billing` and `ArturRios.Billing.Gateway` packages, released together under one version, and
  their documentation site.
- The provider contract, `IBillingProvider`, and what its calls answer: `BillingResult<T>` with its outcomes
  (Ok, Rejected, Unavailable); the neutral states (`SubscriptionStates`, `SubscriptionCancellationStates`,
  `SubscriptionCancellationTimings`, `CheckoutStates`, `CheckoutCancellationStates`, `BillingCycles`); the records
  `ProviderSubscription`, `ProviderPurchase`, `CheckoutStatus`, `CheckoutCancellation`, `Price`, `PriceAmount` and
  `BillingProviderEvent`, which refuse with `ArgumentException` what a provider package must never build; and
  `WebhookReading` (Invalid, Unreadable or an Event).
- Checkout requests and sessions: `CheckoutRequest.ForSubscription` and `ForPurchase`, `CheckoutSession.Hosted` and
  `Embedded`, `CheckoutKinds` and `CheckoutStyles`.
- `BillingErrorCodes`, every `billing.` code the library answers, and `IdempotencyKeys.Validate`, which a provider
  package calls first on every creating or changing call.
- Billing off: `NullBillingProvider`, named `none`, answers Unavailable to every call and reads every webhook as
  Invalid, and `services.AddNullBilling()` registers it as the `IBillingProvider` singleton. It needs no setting.
- `PrefixedSettings`, which reads a provider package's settings as `{PREFIX}_{NAME}` through the app's read
  function, trimmed: `Required` fails start-up with an `InvalidOperationException` naming the missing setting in
  full, `Optional` answers null, and `Invalid` creates the failure for a malformed setting, naming it and the form
  expected but never its value.
- `PlanMap`, which reads the setting mapping each plan code and cycle (`code:monthlyId:yearlyId`) and each
  one-off product code (`code:id`) to the provider's id, and looks them up both ways (`IdFor`, `Find`). It fails
  start-up on a malformed entry, a repeated code or provider id, or, when the app passes its plan codes, any plan
  the map lacks or holds beyond them.
- `CouponMap`, which reads the optional setting mapping the app's coupon codes to the provider's discount ids
  (`code:id`), empty when unset (`CouponMap.Empty`), and answers `IdFor(code)` in any case. It fails start-up on a
  malformed entry or a repeated code or discount id.
- `CheckoutRequestValidator`, which a provider package calls before opening a checkout: `Validate` answers the
  first failing check's `billing.` code (reference, quantity, cycle, plan or product, coupon, style, email) or
  none, and `AsResult<T>` offers it as a Rejected result of any type.
- Reference signing: `ReferenceProof.Fields` puts the app's reference and its HMAC-SHA256 proof, keyed from the
  webhook secret and a versioned label, in a checkout's metadata, and `ReadVerified` reads the reference back only
  when its proof verifies in constant time. `ReferenceProofOptions` lets an app keep its own label and field
  names, so proofs it issued before adopting the library stay valid.
- Webhook helpers: `SignatureComparison` compares signatures in constant time (`FixedTimeEqualsHex` never
  throws for a malformed candidate), `WebhookHeaders.From` builds a read-only header dictionary matched in any
  case, keeping a repeated name's first value, and `WebhookClock.IsWithin` checks a signing time against the
  `now` the app passes.
- The payment-gateway contract's first part: `IPaymentGatewayFactory`, which names an account's credential fields
  (`GatewayCredentialField`) and creates its gateway with no network call, and `IPaymentGateway`, with its
  company, its currencies and `CheckCredentialsAsync`. Its calls answer `GatewayResult<T>`, whose outcomes
  (Succeeded, Declined, NeedsCustomer, Unavailable) tell a decline from a company failure and say whether the
  company may have acted; amounts are `Money`, in minor units with an upper-case currency code.
- Cards, through `ICardGateway`: `PrepareCardEntryAsync` returns the `CardEntry` the browser needs for the
  company's own card fields, `ConfirmCardAsync` confirms the typed card by its entry token to pay, pay and save,
  or only save it (`CardEntryModes`), and `GetCardConfirmationAsync` reads a confirmation back after a customer
  step such as 3-D Secure. `CardConfirmation.Complete` refuses what its mode does not produce, and
  `CardConfirmation.Pending` holds the payment waiting for the customer. `SavedMethod` carries only the tokens,
  brand, last four digits, expiry and issuing country, and `GatewayPayment` a payment and its
  `GatewayPaymentStates`.
- `GatewayErrorCodes`, every `billing.` code the gateway contract answers, and `GatewayRequestValidator`, which a
  gateway package calls before its company: `Validate` answers the first failing check's code (reference, token,
  idempotency key, amount, currency) or none, and `AsResult<T>` offers it as a Declined result.
- Charging a saved card with the customer absent: `IPaymentGateway.ChargeSavedMethodAsync` takes a
  `SavedMethodCharge` and answers the payment, which may still be Pending, or NeedsCustomer when the issuer asks
  for authentication. `GatewayRequestValidator` checks the charge's tokens and amount too.
- Pix, through `IPixGateway`: `StartPixPaymentAsync` takes a `PixChargeRequest` and answers the `PixCharge`
  to show the customer (its QR code payload, an optional image and the expiry); the payment is confirmed later,
  by an event or a read. `GatewayRequestValidator` answers `billing.pix_currency_invalid` for a Pix request not
  in BRL.
- Refunds: `IPaymentGateway.RefundAsync` refunds a payment, whole or in part, from a `RefundRequest`, and
  answers the `GatewayRefund` with its `GatewayRefundStates` (Pending, Succeeded, Failed).
  `GatewayRequestValidator` checks the refund's payment id, key, amount and currency.
- Reading and removing: `IPaymentGateway.GetPaymentAsync` reads a payment's state by its id,
  `FindPaymentAsync` finds the payment the company holds under the engine's reference after an unknown outcome,
  and `RemoveSavedMethodAsync` removes a saved card, answering false when the company no longer held it.
- Company notifications: `IPaymentGateway.ReadNotificationAsync` verifies a `GatewayNotification` (headers
  matched in any case, and the raw body) against the `now` the engine passes, and reads it as a
  `NotificationResult`: Accepted with one `GatewayEvent`, or Refused, Ignored or Unavailable. A `GatewayEvent`
  carries the company's event id, its `GatewayEventTypes` type, the object it names, the engine's reference and
  when it occurred, with the dispute's id on Dispute events only.

[Unreleased]: https://git.techcraftsmen.net/artur-rios/dotnet-billing/compare/0.4.0...develop
[0.4.0]: https://git.techcraftsmen.net/artur-rios/dotnet-billing/compare/0.3.0...0.4.0
[0.3.0]: https://git.techcraftsmen.net/artur-rios/dotnet-billing/compare/0.2.0...0.3.0
[0.2.0]: https://git.techcraftsmen.net/artur-rios/dotnet-billing/compare/0.1.0...0.2.0
[0.1.0]: https://git.techcraftsmen.net/artur-rios/dotnet-billing/src/tag/0.1.0
