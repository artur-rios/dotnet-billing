# Business Rules — ArturRios.Billing

These rules bind the contract, and through it every provider package. The conformance kit
(`ArturRios.Billing.Testing`) checks the ones a provider can break.

## Domain Entities

| Entity | What it represents |
|---|---|
| **Billing provider** | One payment provider behind `IBillingProvider`: a name, and the operations below. |
| **Reference** | The app's own identifier for whoever is paying (an account, a tenant, an order), as an opaque string. The library never interprets it. |
| **Reference proof** | An HMAC of a reference, sent with the checkout and returned in events, proving the app itself opened that checkout. |
| **Checkout request** | What a checkout is for: a subscription to a plan and cycle, or a one-off purchase of a product; the quantity; an optional coupon; the reference; the provider's customer when known; and the checkout style. |
| **Checkout session** | A checkout the provider opened: its id, and what the app needs to show it — a URL to send the customer to (hosted), or the values the app's own page needs to open it (embedded). |
| **Checkout state** | Where a checkout stands at the provider. |
| **Checkout cancellation** | How a request to cancel a checkout ended. |
| **Subscription** | A subscription as the provider reports it: id, customer, neutral state, raw status, plan code, cycle, quantity, trial end, period end, whether it cancels at period end, and the verified reference. |
| **Purchase** | A completed one-off purchase as the provider reports it: id, customer, product code, quantity, amount and currency, and the verified reference. |
| **Price** | What a plan costs per cycle, or what a one-off product costs: amount in minor units and currency. |
| **Billing event** | One authentic webhook event, neutral: id, type, time, and the subscription or purchase it is about, if any. |
| **Webhook reading** | What a provider made of a webhook request: invalid, unreadable, or an event. |
| **Billing result** | How a provider call ended: Ok with a value, Rejected with the provider's error code, or Unavailable. |
| **Plan map** | The setting that maps each plan code and cycle, and each one-off product code, to the provider's own id. |
| **Coupon map** | The setting that maps each of the app's coupon codes to the provider's discount id. |

## Relationships

| From | To | Cardinality |
|---|---|---|
| Billing provider | Billing result | one result per call |
| Checkout request | Checkout session | one request opens at most one session |
| Checkout session | Checkout state | one current state |
| Subscription | Plan map entry | one plan code and cycle, or none when the provider's id is not in the map |
| Purchase | Plan map entry | one product code, or none when the provider's id is not in the map |
| Billing event | Subscription or purchase | zero or one |
| Reference | Reference proof | one proof per reference and key |
| Plan map entry | Provider id | exactly one each way |

## Rules

| ID | Rule | Rationale |
|---|---|---|
| BR-01 | Every provider call returns a billing result — Ok, Rejected or Unavailable — and never throws for anything the provider or the network does. | Callers branch on the outcome; an exception from a provider is a bug, not a result. |
| BR-02 | Rejected means the provider refused what was sent (a 4xx-class answer) and carries the provider's error code when it gave one. | The caller must be able to tell a wrong request from a passing failure. |
| BR-03 | Unavailable means the call may succeed later: network failure, timeout, a 5xx-class answer, an answer the provider does not document, or misconfiguration. | Unavailable is the one outcome that is safe to retry. |
| BR-04 | The reference is an opaque string the library never parses, of at most 200 characters. | Apps key their records differently (`Guid`, `long`, or something else). 200 fits every provider's metadata value (Stripe and Polar allow 500) with room for future providers. |
| BR-05 | Every checkout carries its reference together with the reference's proof. | Some providers' client tokens are public, so anyone could open a checkout naming any reference. |
| BR-06 | A reference is reported in an event only when its proof verifies; a missing, malformed or wrong proof reports no reference. | A forged checkout must never be credited to someone else's reference. |
| BR-07 | Reference signing is the same for every provider, and lives in the core: the proof is the HMAC-SHA256 of the reference under a key derived from the provider's webhook secret and a versioned label, compared in constant time. The app may set the label, so proofs an app issued before adopting the library stay valid. | One mechanism, tested once; no extra secret to configure, as in Heimdall's `PaddleAccountProof`. |
| BR-08 | A webhook request is read only after its signature is verified, against the `now` the caller passes. | Tests control the clock, and an unverified body is never trusted. |
| BR-09 | Webhook headers are matched case-insensitively. | HTTP header names are case-insensitive, and hosts differ in how they pass them. |
| BR-10 | Reading a webhook never acts on it: the result is invalid, unreadable, or one neutral event. | Acting on events is the app's job. |
| BR-11 | The neutral subscription state covers every status the providers document: Incomplete, IncompleteExpired, Trialing, TrialEnded, Active, PastDue, Unpaid, Paused and Canceled. A status the provider does not document is Unknown, never a guess. | Nothing a provider reports is lost or misread. |
| BR-12 | Every subscription also carries the provider's raw status, and whether it is set to cancel at the end of its period, with that date. | Apps can act on details the neutral state does not hold, and a subscription that is canceling still reads Active at some providers. |
| BR-13 | Only the provider's own word that a subscription is canceled answers Canceled when the app asks; a subscription that cannot be read, or an undocumented status, is Unavailable. | Reading a subscription as canceled by mistake could suspend a customer who still pays. |
| BR-14 | Cancelling a checkout reports what happened: Canceled; AlreadyExpired; AlreadyPaid; or NotCancelable, with the time the checkout expires. | The app must know whether the customer can still pay, and until when. |
| BR-15 | A checkout's state is one of Open, Processing (the customer has paid but the provider has not confirmed it), Paid, Failed, Expired or Canceled, and carries the provider's raw status. A status the provider does not document is Unavailable, never a guess. | An expired checkout and a canceled one mean different things to the app, and a payment still processing must not be read as unpaid. |
| BR-16 | A checkout is either for a subscription (a plan code and a cycle, Monthly or Yearly) or for a one-off purchase (a product code); never both. | One-off products have no cycle. |
| BR-17 | A checkout's quantity is a whole number of at least one. | A seat count of zero or less sells nothing. |
| BR-18 | A coupon is passed as the app's own coupon code, which the coupon map resolves to the provider's discount id; a code not in the map, or a discount the provider refuses (unknown, expired, used up), is Rejected, not ignored. A checkout may also let the customer enter a code on the provider's page. | No provider's API takes the customer-facing code; a customer must not be charged full price while believing a discount applied. |
| BR-19 | The app chooses the checkout style, hosted or embedded, on each checkout, and the session returned carries what that style needs. A provider may support only some styles; a style it does not support is Rejected with the library's own error code. | Apps differ in how their UIs open a checkout; Paddle has no checkout page of its own. |
| BR-20 | Every plan code and cycle, and every one-off product code, maps to exactly one provider id, and every provider id appears once in the map. | An event naming a provider id must resolve to one plan or product. |
| BR-21 | A provider id that is not in the plan map is reported with no plan code, never guessed. | A price created at the provider by hand must not be read as one of the app's plans. |
| BR-22 | Prices are amounts in the currency's minor units (cents), with an ISO 4217 currency code. | Floating-point money is wrong money. |
| BR-23 | Each provider's settings are read under a prefix the app chooses, so two apps never share variable names. | Heimdall keeps `HEIMDALL_PADDLE_*`; Fortuna can use `FORTUNA_PADDLE_*`. |
| BR-24 | A missing or wrong setting fails at start-up, naming the setting and never its value. | Misconfiguration is found at deploy time, and secrets stay out of logs. |
| BR-25 | With billing off, `NullBillingProvider` answers every call Unavailable and reads every webhook as invalid. | An app with billing off behaves as if the provider were unreachable. |
| BR-26 | The provider's name is a stable, lowercase identifier, also usable as the webhook route's `{provider}` segment. | Apps hold billing ids against the provider that issued them. |
| BR-27 | Every coupon code maps to exactly one provider discount id, and every discount id appears once in the coupon map. | The plan map's rule, for coupons. |
| BR-28 | Trials are configured on the provider's price or product; the contract reports a subscription's trial (Trialing, TrialEnded and the trial's end) and does not set a trial length per checkout. | Paddle sets trials on the price only; one rule holds for every provider. |
| BR-29 | A request the library itself refuses before calling the provider — a reference too long, a quantity below one, a code not in a map, an unsupported style — is Rejected with an error code of the library's own, distinct from any provider's. | The caller can tell the library's refusal from the provider's. |

## Validation Constraints

| Field | Constraints |
|---|---|
| Reference | Required on every checkout; non-empty; at most 200 characters, checked before any call. |
| Plan code / product code | Required (one or the other, per BR-16); must be in the plan map. |
| Cycle | Required for a subscription checkout; Monthly or Yearly; absent for a one-off purchase. |
| Quantity | Whole number, at least 1. |
| Coupon code | Optional; when given, non-empty and in the coupon map. |
| Customer id | Optional; the provider's own id for a returning customer. |
| Checkout id, subscription id | Required for the calls that take them; non-empty. |
| Price amount | Whole number of minor units, zero or more. |
| Currency | ISO 4217 three-letter code. |
| Signing label | Optional; the library's own versioned label when not set. Never empty when set. |

## Permissions

The library has no users or roles; the app calling it holds every operation. What stands in for
permission is cryptographic:

| Check | Who passes it |
|---|---|
| Webhook signature | Only a request signed with the provider's webhook secret, within its timestamp tolerance of `now`. |
| Reference proof | Only a checkout the app opened itself, holding the webhook secret the proof key derives from. |
| Settings | Only a key that matches its environment (sandbox or live), checked at start-up by each provider. |

## Lifecycle

- **Checkout:** opened Open; may pass through Processing while a payment is confirmed; ends Paid,
  Failed, Expired when its time runs out, or Canceled when the app or the provider cancels it. A newer
  checkout for the same reference is the app's decision.
- **Subscription:** driven entirely by the provider, and reported through the neutral states of BR-11.
  The library holds no subscription, so it never creates, transitions or deletes one on its own; it
  asks the provider to, and reports what the provider says.
- **Deletion:** not applicable. The library stores nothing.

## Prohibitions

- Never log a customer id, subscription id, checkout id, reference, secret, API key or request body.
  Logs use path templates, never real URLs. (Heimdall removed `HttpClientFactory`'s default logging for
  this reason; every provider keeps that rule.)
- Never let a provider SDK's types into the neutral contract.
- Never depend on an app: no app's name, type, variable or plan code in the library.
- Never throw for a provider's answer or a network failure (BR-01).
- Never credit an event to a reference whose proof does not verify (BR-06).
- Never read a webhook body before its signature verifies (BR-08).
- Never use live keys in tests.
