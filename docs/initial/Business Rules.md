# Business Rules — ArturRios.Billing

These rules bind the two contracts — `IBillingProvider` in `ArturRios.Billing`, and the payment-gateway
contract in `ArturRios.Billing.Gateway` — and through them every provider and gateway package. The
conformance kit (`ArturRios.Billing.Testing`) checks the ones a package can break. BR-01 to BR-29 are
the billing provider's; BR-30 onward are the gateway's, except BR-42, which changes prices.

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
| **Price** | What a plan costs per cycle, or what a one-off product costs: one amount in minor units for each currency it is sold in. |
| **Billing event** | One authentic webhook event, neutral: id, type, time, and the subscription or purchase it is about, if any. |
| **Webhook reading** | What a provider made of a webhook request: invalid, unreadable, or an event. |
| **Billing result** | How a provider call ended: Ok with a value, Rejected with the provider's error code, or Unavailable. |
| **Plan map** | The setting that maps each plan code and cycle, and each one-off product code, to the provider's own id. |
| **Coupon map** | The setting that maps each of the app's coupon codes to the provider's discount id. |
| **Payment gateway** | One payment company behind `IPaymentGateway`, used by a billing engine (such as Moneta) that owns its own subscriptions: it takes cards in the company's own fields, charges saved methods, starts Pix payments, refunds, and reads the company's notifications. |
| **Billing engine** | An app that runs billing itself — plans, renewals, retries — and uses payment gateways only to move money. Moneta is the first. |
| **Money** | An amount in a currency's minor units with its ISO 4217 code. |
| **Card entry** | What the browser needs to show a company's own card fields for one payment or one saved card. |
| **Entry token** | The opaque value the company's browser library hands back once the customer typed a card; the server confirms the payment or the saved card with it. |
| **Saved method** | A card saved at the company, known to the engine only as the company's token, the company's customer token, brand, last four digits, expiry and issuing country. |
| **Gateway payment** | One payment at the company: its id, amount, state and the saved method it used. |
| **Gateway refund** | One refund of a gateway payment, whole or partial. |
| **Pix charge** | A Pix payment the company started: its QR code payload, an optional image and its expiry. |
| **Gateway event** | One authentic company notification, neutral: the company's event id, its type, the object it names and when it occurred. |
| **Card confirmation** | The outcome of confirming a typed card: its company id, read back once a customer step is done, and the payment, the saved card, or both. |
| **Gateway factory** | What creates a company's gateway for one account from that account's credentials, at run time. |
| **Gateway result** | How a gateway call ended: Succeeded with a value, Declined with a code, NeedsCustomer with what the browser must do, or Unavailable, saying whether the company may still have acted. |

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
| Price | Currency amount | one or more, no currency twice |
| Payment gateway | Gateway result | one result per call |
| Card entry | Card confirmation | one entry is confirmed at most once per idempotency key |
| Saved method | Gateway payment | any number of payments per method |
| Gateway payment | Gateway refund | any number, never more in total than the payment |
| Gateway event | Gateway payment, refund, dispute or saved method | exactly one object named |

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
| BR-30 | Every gateway call returns a gateway result — Succeeded, Declined, NeedsCustomer or Unavailable — and never throws for anything the company or the network does. | A billing engine branches on the outcome, as an app does on a billing result (BR-01). |
| BR-31 | Declined means the request was refused — by the card's issuer, by the company, or by the library before calling it — and carries the refuser's code. Sending it again unchanged, at the same company or another, will not help. | A decline must never trigger fallback to another company: the customer has to act. |
| BR-32 | Unavailable means the company could not answer: network failure, timeout, rate limit, a 5xx-class answer, or an answer the company does not document. It also says whether the company may still have acted (`OutcomeUnknown`), which is assumed unless the gateway knows the request never reached the company or was refused before it acted. After an Unavailable whose outcome is known, the engine may retry or fall back to another company or method; after one whose outcome is unknown, from a call that moves money or saves a card, it first settles what happened (repeating the call with the same idempotency key, reading the company's event, or finding the payment by its reference) and never charges the same bill elsewhere meanwhile. | Fallback is for company failures only (Moneta's BR-11), and a charge that timed out may have charged. |
| BR-33 | NeedsCustomer means only the customer can go on — such as a 3-D Secure step on a charge — and carries what the company's browser library needs to run that step, and the id the engine reads the outcome back by once the customer is done. | An off-session renewal that needs authentication becomes a bill the customer pays, not a decline. |
| BR-34 | Every call that moves money or saves a card carries the engine's idempotency key, non-empty and at most 255 characters, passed to the company. A package documents how long its company keeps a key, after which a repeat is a new request. A company that takes no idempotency key is documented as such by its package, and the engine finds the payment by its reference before any retry. | A retried charge must never charge twice. |
| BR-35 | No card data crosses the contract other than the company's tokens, the brand, the last four digits, the expiry and the issuing country. Cards are typed only into the company's own fields, and the server sees only the entry token. | Card data never reaches the engine's servers, which keeps them out of PCI DSS scope beyond the simplest level. |
| BR-36 | Every gateway amount is Money: whole minor units with an upper-case ISO 4217 code. A charge, a payment and a refund are greater than zero; saving a card carries a zero amount in the currency the card will be charged in. | Floating-point money is wrong money (BR-22), and a saved card must be checked against its future currency. |
| BR-37 | A card issued in Brazil, confirmed or charged in a currency other than BRL, is Declined with `billing.card_currency_mismatch` before the company is asked to charge it. | Brazilian acquirers charge Brazilian cards only in BRL; the customer must be told to pay in BRL, not see a company failure. |
| BR-38 | A Pix charge is in BRL only; a Pix request in any other currency is Declined with `billing.pix_currency_invalid` before any call. | Pix moves only reais. |
| BR-39 | A company's notification is read only after its signature, or the company's equivalent check, verifies against the `now` the caller passes. One that fails is Refused; one that verifies but is of a kind the contract does not map is Ignored; otherwise it is Accepted with one neutral gateway event. Reading never acts on it. | The rules of BR-08 and BR-10, for gateways. |
| BR-40 | Every gateway event carries the company's own event id, so the engine applies each at most once. | Companies resend notifications. |
| BR-41 | A company implements `IPaymentGateway` and only the method interfaces (cards, Pix, Pix Automático) it supports; it never implements one by answering "not supported". A later company with a new way to pay adds an interface, never a member to an existing one. | An engine asks for the capability it needs and finds out at registration, not at checkout; adding a company never changes the others. |
| BR-42 | A price carries one amount for each currency it is sold in: at least one, and never two in the same currency. | Apps sell in several currencies (BRL and USD for the owner's), and the currency is often settled only at checkout. |
| BR-43 | A gateway's company name is a stable, lowercase identifier, and its currencies are the upper-case ISO 4217 codes it can charge. | The engine stores saved methods and payments against the company that holds them. |
| BR-44 | A gateway package's settings follow BR-23 and BR-24: read under the app's prefix, and failing at start-up when missing or wrong. | One rule for every package of the family. |
| BR-45 | An engine holding several accounts at one company creates each account's gateway at run time from that account's credentials, through the company's `IPaymentGatewayFactory`. The factory names the credential fields it needs and which of them are secret, and refuses a missing or malformed field with `billing.credentials_invalid`, naming the field and never its value, before any call to the company. | Moneta keeps each seller's credentials encrypted in its own database, not in start-up settings; a new company brings its factory, and the engine asks for its fields without knowing the company. |
| BR-46 | Every gateway event names one object, by its kind: a payment event the payment, a refund event the refund, a dispute event the disputed payment (with the dispute's own id beside it), a card-saving event the card confirmation, and a saved-method event the saved method. | The engine finds what an event is about without knowing the company. |
| BR-47 | Every provider call that creates or changes something (opening or cancelling a checkout, changing a plan or a quantity, cancelling a subscription) carries the app's idempotency key, non-empty and at most 255 characters. Repeated with the same key, the call does nothing more than the first did. A provider whose API takes keys receives it unchanged. A package whose provider takes none says so, and keeps each call harmless to repeat: a plan, quantity or cancellation already applied changes nothing again (a refusal is answered Rejected, and the app can read the subscription to confirm), and a repeated checkout opens a second, unpaid one, the first never having reached the customer. | A retry after a timeout must never open two checkouts or apply a change twice. |
| BR-48 | A checkout may carry the customer's email, used by the provider to find or create its customer and to fill the email on its page; a customer id, when also given, wins. An email that is set must be well formed. | A first-time customer has no provider id yet, and an app usually knows the email. |
| BR-49 | A subscription is cancelled either at once or at the end of its period, as the caller chooses. Cancelled at the period's end, it keeps its state and reports that it will cancel, with the date (BR-12), until the provider ends it. | Apps let customers keep what they paid for, and still need to end a subscription at once (a refund, an abuse). |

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
| Price amount | Whole number of minor units, zero or more; at least one per price, one per currency. |
| Currency | ISO 4217 three-letter code. |
| Gateway amount | Whole number of minor units: greater than zero for a payment, charge or refund; zero to save a card. |
| Idempotency key | Required on every confirmation, charge, Pix charge and refund; non-empty; at most 255 characters. |
| Entry token, method token, customer token, payment id | Required for the calls that take them; non-empty; opaque. |
| Gateway reference | The engine's own identifier for the payment, as an opaque string of at most 200 characters (BR-04). |
| Pix expiry | Set by the engine; the company refuses one already past. |
| Signing label | Optional; the library's own versioned label when not set. Never empty when set. |

## Permissions

The library has no users or roles; the app calling it holds every operation. What stands in for
permission is cryptographic:

| Check | Who passes it |
|---|---|
| Webhook signature | Only a request signed with the provider's webhook secret, within its timestamp tolerance of `now`. |
| Reference proof | Only a checkout the app opened itself, holding the webhook secret the proof key derives from. |
| Settings | Only a key that matches its environment (sandbox or live), checked at start-up by each provider. |
| Gateway notification | Only a notification verified by the company's signature or equivalent check, within its tolerance of `now`. |

## Lifecycle

- **Checkout:** opened Open; may pass through Processing while a payment is confirmed; ends Paid,
  Failed, Expired when its time runs out, or Canceled when the app or the provider cancels it. A newer
  checkout for the same reference is the app's decision.
- **Subscription:** driven entirely by the provider, and reported through the neutral states of BR-11.
  The library holds no subscription, so it never creates, transitions or deletes one on its own; it
  asks the provider to, and reports what the provider says.
- **Gateway payment:** Pending while the company processes it; NeedsCustomer while the customer must
  act; ends Succeeded, Failed or Canceled. The engine, not the library, decides what a state means for
  its own bills.
- **Gateway refund:** Pending, then Succeeded or Failed.
- **Saved method:** created by a confirmation in PayAndSave or Save mode; removed at the company by the
  engine, or reported removed or updated through a gateway event.
- **Deletion:** not applicable. The library stores nothing.

## Prohibitions

- Never log a customer id, subscription id, checkout id, reference, secret, API key or request body.
  Logs use path templates, never real URLs. (Heimdall removed `HttpClientFactory`'s default logging for
  this reason; every provider keeps that rule.)
- Never let a provider SDK's types into the neutral contract.
- Never depend on an app: no app's name, type, variable or plan code in the library.
- Never throw for a provider's answer or a network failure (BR-01).
- Never credit an event to a reference whose proof does not verify (BR-06).
- Never read a webhook body before its signature verifies (BR-08), and never a gateway notification
  before it verifies (BR-39).
- Never let card data other than BR-35's cross the gateway contract.
- Never answer Unavailable for a decline, or Declined for a company failure (BR-31, BR-32).
- Never use live keys in tests.
