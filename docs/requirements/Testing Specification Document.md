# Testing Specification Document — ArturRios.Billing

## 1. Purpose

This document defines **how a use case is tested once it has been implemented**. It is a standard to
be followed by any human or agent that builds tests for this project, so that every use case in the
[Use Case Specification Document](Use%20Case%20Specification%20Document.md) receives the same shape of
testing, with the same tools, naming, and structure.

The rule is simple:

> **After a use case is developed, tests are built for it in the same change — before it is considered
> done.** A use case without its tests is incomplete. In practice the failing test is written first.

The tools and versions used are defined in the
[Technology Stack Document](Technology%20Stack%20Document.md); when the tests run in the delivery flow
is defined in the [Development Workflow Document](Development%20Workflow%20Document.md).

This repository's tests cover its two packages, each in its own test project. Whether a **provider**
or a **gateway package** behaves as its contract says is tested by the conformance kit,
`ArturRios.Billing.Testing`, which each provider and gateway package runs; it is not duplicated here.

## 2. Testing philosophy

1. **Behavior-driven.** Tests describe *behavior* — what a caller observes — not implementation.
2. **Test at the right layer.** Everything in this package is unit-tested: it does no I/O, so there is
   no integration layer to reach.
3. **Isolation in unit tests.** Nothing is replaced with a mocking library. Where a test needs an
   `IBillingProvider` or a settings reader, it uses a small hand-written fake (a dictionary-backed read
   function, a fake provider) in the test project.
4. **Known answers for cryptography.** The reference proof and the comparisons are checked against
   values computed independently in the test (HMAC-SHA256 of fixed inputs), never against the
   implementation's own output alone.
5. **Same pattern every time.** The workflow in §8 is applied identically to every use case.

## 3. What to test for each use case

| Artifact produced | Test kind | Test location |
| --- | --- | --- |
| Result model (`BillingResult<T>`, `BillingOutcomes`) | Unit | `tests/Results/` |
| Neutral records with rules (`CheckoutCancellation`, `BillingProviderEvent`, `Price`, `PriceAmount`, `ProviderPurchase`, `CheckoutSession`) | Unit | `tests/Records/` |
| Checkout requests and `CheckoutRequestValidator` | Unit | `tests/Checkout/` |
| `ReferenceProof`, `ReferenceProofOptions` | Unit | `tests/References/` |
| `PrefixedSettings`, `PlanMap`, `CouponMap` | Unit | `tests/Settings/` |
| `SignatureComparison`, `WebhookHeaders`, `WebhookClock` | Unit | `tests/Webhooks/` |
| `NullBillingProvider`, `AddNullBilling` | Unit | `tests/NullProvider/` |
| Gateway result model (`GatewayResult<T>`, `GatewayOutcomes`) and `Money` | Unit | `tests/ArturRios.Billing.Gateway.Tests/Results/` |
| Gateway records with rules (`CardConfirmation`, `SavedMethod`, `NotificationResult`, the request records) | Unit | `tests/ArturRios.Billing.Gateway.Tests/Records/` |
| `GatewayRequestValidator`, `GatewayErrorCodes` and `GatewayCredentialField` | Unit | `tests/ArturRios.Billing.Gateway.Tests/Validation/` |
| Enums whose values the requirements fix | Unit | beside the record that uses them |

Deliberately **not** tested: records with no rule of their own (plain data holders such as
`CheckoutStatus` or `ProviderSubscription`), beyond what another test already exercises, and the XML
documentation required by FR-CO-07 to FR-CO-12, FR-GC-10 to FR-GC-12, FR-GC-17, FR-GO-03 to FR-GO-05,
FR-GO-08, FR-GO-10, FR-GO-11, FR-GO-13 to FR-GO-18, FR-GO-20 to FR-GO-22 and FR-GN-04 to FR-GN-08, which is checked in
review.
The gateway interfaces have no behaviour of their own here: each gateway package's behaviour is the
conformance kit's to check.

In the §3 table and §4 tree, `tests/<folder>/` without a project name means
`tests/ArturRios.Billing.Tests/<folder>/`.

## 4. Test project layout

The test tree mirrors the source tree; a source file `X.cs` in a folder has its tests in `XTests.cs` in
the same folder under `tests/`.

```
src/
├── ArturRios.Billing.sln
├── ArturRios.Billing/
│   ├── ArturRios.Billing.csproj
│   ├── IBillingProvider.cs
│   ├── Results/        BillingResult.cs, BillingOutcomes.cs
│   ├── Records/        ProviderSubscription.cs, ProviderPurchase.cs, Price.cs, PriceAmount.cs, …
│   ├── Checkout/       CheckoutRequest.cs, CheckoutSession.cs, CheckoutRequestValidator.cs, BillingErrorCodes.cs
│   ├── References/     ReferenceProof.cs, ReferenceProofOptions.cs
│   ├── Settings/       PrefixedSettings.cs, PlanMap.cs, CouponMap.cs
│   ├── Webhooks/       WebhookReading.cs, SignatureComparison.cs, WebhookHeaders.cs, WebhookClock.cs
│   └── NullProvider/   NullBillingProvider.cs, NullBillingRegistration.cs
└── ArturRios.Billing.Gateway/
    ├── ArturRios.Billing.Gateway.csproj
    ├── IPaymentGateway.cs, ICardGateway.cs, IPixGateway.cs
    ├── Results/        GatewayResult.cs, GatewayOutcomes.cs, Money.cs
    ├── Records/        CardEntryRequest.cs, CardEntry.cs, CardConfirmation.cs, SavedMethod.cs, GatewayPayment.cs, …
    ├── Notifications/  GatewayNotification.cs, NotificationResult.cs, GatewayEvent.cs, …
    └── Validation/     GatewayRequestValidator.cs, GatewayErrorCodes.cs
tests/
├── ArturRios.Billing.Tests/
│   ├── ArturRios.Billing.Tests.csproj
│   ├── Results/        BillingResultTests.cs
│   ├── Records/        CheckoutCancellationTests.cs, PriceTests.cs, …
│   ├── Checkout/       CheckoutRequestTests.cs, CheckoutRequestValidatorTests.cs
│   ├── References/     ReferenceProofTests.cs
│   ├── Settings/       PrefixedSettingsTests.cs, PlanMapTests.cs, CouponMapTests.cs
│   ├── Webhooks/       SignatureComparisonTests.cs, WebhookHeadersTests.cs, WebhookClockTests.cs
│   └── NullProvider/   NullBillingProviderTests.cs
└── ArturRios.Billing.Gateway.Tests/
    ├── ArturRios.Billing.Gateway.Tests.csproj
    ├── Results/        GatewayResultTests.cs, MoneyTests.cs
    ├── Records/        CardConfirmationTests.cs, SavedMethodTests.cs, NotificationResultTests.cs, …
    └── Validation/     GatewayRequestValidatorTests.cs
```

## 5. Naming & structure

Every test is named with the **Given-When-Then** pattern:

```
GivenAReferenceLongerThan200Characters_WhenTheRequestIsValidated_ThenItIsRejectedAsTooLong
```

Every test class carries `[Trait("Category", "Unit")]`; CI fails a test that has no category. Every
test body follows the Arrange / Act / Assert shape:

```csharp
[Trait("Category", "Unit")]
public class CheckoutRequestValidatorTests
{
    [Fact]
    public void GivenAReferenceLongerThan200Characters_WhenTheRequestIsValidated_ThenItIsRejectedAsTooLong()
    {
        // Arrange: a subscription request whose reference has 201 characters
        var request = CheckoutRequest.ForSubscription("pro", BillingCycles.Monthly, new string('r', 201),
            CheckoutStyles.Hosted);

        // Act
        var code = CheckoutRequestValidator.Validate(request, PlanMaps.Pro, CouponMap.Empty, AllStyles);

        // Assert
        Assert.Equal(BillingErrorCodes.ReferenceTooLong, code);
    }
}
```

## 6. Unit testing standard

### 6.1 Scope of a unit test

One test exercises one public member of the library through its public API, with one set of inputs,
and asserts one behavior. Tests never reach into private members, never read the system clock, the
environment or a file, and never open a network connection.

### 6.2 Test doubles

| Collaborator | Double |
| --- | --- |
| The app's settings read function | A `Func<string, string?>` over a dictionary built in the test. |
| An `IBillingProvider` | A hand-written fake in the test project, where a test needs one. |
| The current time | A fixed `DateTimeOffset` passed in. |

No mocking library is added: the library's seams are delegates and interfaces small enough to fake by
hand.

### 6.3 Coverage per unit

For each production unit, walk this checklist:

- [ ] The main flow of the use case, with the smallest valid input.
- [ ] Each alternative flow `AF-xx` of the use case that the unit can produce.
- [ ] Each validation failure, with the exact error code or exception type the requirement names.
- [ ] Each boundary: 200 and 201 characters of reference; quantity 0 and 1; tolerance exactly at,
      just inside and just beyond, before and after `now`.
- [ ] Each "never throws" requirement, with the inputs that would make a naive implementation throw
      (null, empty, odd-length, non-hexadecimal).
- [ ] Each "never names the value" requirement: the exception message holds the setting's name and not
      a secret value planted in the test.
- [ ] Case-insensitivity wherever the requirements state it (codes, header names).

## 7. Per-use-case workflow

Apply this every time:

1. List the use case's `FR-xx` and `AF-xx` from the specification.
2. Write one failing test per requirement behavior and per alternative flow, named Given-When-Then.
3. Implement until those tests pass.
4. Walk the checklist of §6.3 for every unit the use case touched, adding the missing tests.
5. Run the whole suite, and fix until it is green.
6. Check that every new test has its `Category` trait.

## 8. Running the suites

```bash
dotnet test src/ArturRios.Billing.sln
```

| Suite | Command |
| --- | --- |
| Unit | `dotnet test src/ArturRios.Billing.sln --filter "Category=Unit"` |
| With coverage, as CI runs it | `ci/coverage.sh` |
| Format, build and category check, as CI runs it | `ci/test.sh` |

Categories are separated by the xUnit `Category` trait. This package has only `Unit` tests; the
`Functional` category the house scripts also recognize is not used here. There is no coverage
threshold, but `ci/coverage.sh` fails if any test is skipped: every test must run.
