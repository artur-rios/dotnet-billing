# Technology Stack Document — ArturRios.Billing

## 1. Purpose

This document is the **single source of truth for the technologies used to build ArturRios.Billing**
— the runtime platform, language, libraries, cross-cutting concerns, and testing tools, together with
the version each is pinned to and the role it plays.

Every other document in this folder **references this document** for technical choices instead of
restating them, so that:

- The domain documents ([Vision](Vision%20Document.md),
  [System Requirements](System%20Requirements%20Document.md),
  [Use Case Specification](Use%20Case%20Specification%20Document.md)) stay focused on *what* the
  library does.
- The [Operations & Infrastructure Document](Operations%20%26%20Infrastructure%20Document.md) stays
  focused on the repository's structure, build and delivery.
- The [Testing Specification Document](Testing%20Specification%20Document.md) stays focused on *how*
  to test.
- Technology versions and roles are maintained in exactly **one** place.

> **Rule:** when a technology choice changes, it changes here first. Other documents link to this one
> rather than duplicating the detail.

The versions below match the sibling library `dotnet-jwt` as of 2026-12-12, so every `ArturRios.*`
library builds on the same toolchain. Renovate (the owner's shared yggdrasil configuration) proposes
upgrades; an upgrade changes this document in the same pull request.

---

## 2. Platform & Language

| Concern | Choice | Notes |
| --- | --- | --- |
| Runtime / framework | **.NET 10** | The package targets `net10.0`, like every `ArturRios.*` library. |
| SDK | **.NET SDK `10.0.405`** | The version the yggdrasil CI image pins (`mcr.microsoft.com/dotnet/sdk:10.0.405`); locally, the SDK in `~/.dotnet`. |
| Language | **C#, `LangVersion` `latest`** | Tracks the newest language version the SDK supports. |
| Language features | Nullable reference types, implicit usings, XML documentation file generated | Project-wide, in both library projects and both test projects. |

---

## 3. Libraries

| Package | Version | Used by | Role |
| --- | --- | --- | --- |
| **Microsoft.Extensions.DependencyInjection.Abstractions** | `10.0.16` | `ArturRios.Billing`, `ArturRios.Billing.Gateway` | `IServiceCollection`, for `AddNullBilling` and the providers' registration pattern. |
| **.NET base class library — `System.Security.Cryptography`** | ships with .NET 10 | `ArturRios.Billing` | HMAC-SHA256 and `CryptographicOperations.FixedTimeEquals`, for the reference proof and signature comparison. |

The package takes no other dependency: it makes no network call, reads no configuration file and
writes no log.

---

## 4. Cross-Cutting Technologies

| Concern | Technology | Version | How it is used |
| --- | --- | --- | --- |
| Input validation | Hand-written checks (`CheckoutRequestValidator`, `PlanMap`, `CouponMap`, `PrefixedSettings`) | — | Checkout requests are checked before any provider call and answer a `billing.` error code; settings and maps are checked at start-up and fail naming the setting. No validation library. |
| Error / result model | `BillingResult<T>`, `GatewayResult<T>` | — | Every provider call answers Ok, Rejected or Unavailable, and every gateway call Succeeded, Declined, NeedsCustomer or Unavailable; nothing throws for a provider's or a company's answer. |
| Cryptography | .NET's HMAC-SHA256 | ships with .NET 10 | The reference proof and the constant-time comparisons. |
| Configuration | A read function (`Func<string, string?>`) plus an app-chosen prefix | — | Providers read `{PREFIX}_{NAME}` variables through `PrefixedSettings`; the app passes its own reader, usually environment variables. |
| Logging | None | — | The core writes no logs. Providers log through `Microsoft.Extensions.Logging`, per their own stack documents. |

---

## 5. Testing Technologies

These are the technologies mandated for tests. **How** they are applied (naming, structure, coverage,
the per-use-case workflow) is defined in the
[Testing Specification Document](Testing%20Specification%20Document.md); this section is the
canonical list of the tools and versions.

| Concern | Technology | Version | How it is used |
| --- | --- | --- | --- |
| Test framework | **xUnit v3** (`xunit.v3.mtp-off`) | `4.0.4` | Every test; `[Trait("Category", "Unit")]` on every test class. |
| Test runner adapter | **xunit.runner.visualstudio** | `4.0.2` | Runs the xUnit v3 tests under `dotnet test`. |
| Test SDK | **Microsoft.NET.Test.Sdk** | `18.13.0` | The `dotnet test` host. |
| Coverage collection | **coverlet.collector** | `10.1.1` | `--collect:"XPlat Code Coverage"` in `ci/coverage.sh`. |
| Coverage report | **ReportGenerator** (`dotnet-reportgenerator-globaltool`) | `5.6.5` | The HTML report the docs site serves at `/coverage-report/`. |
| Test doubles | Hand-written fakes | — | A fake `IBillingProvider`, a fake `IPaymentGateway` for the validator's tests, and a dictionary-backed settings reader; no mocking library. The reusable fake gateway for engines lives in `ArturRios.Billing.Testing`. |

---

## 6. Documentation Site

| Concern | Technology | Version | How it is used |
| --- | --- | --- | --- |
| Static site generator | **Hugo** (the extended release, downloaded by version and checksum in the `Dockerfile`) | `0.173.2` | Builds the site under `docs/`, as `dotnet-jwt` does. |
| Theme | **Docsy** (`@docsy/theme`) | `0.19.0` | The site's theme. |
| Sass compiler | **sass-embedded** | `1.108.2` | Dart Sass, which Docsy needs, put on `PATH` from `docs/node_modules/.bin`. |
| Node | Node LTS (image `node:26.15.1-bookworm`) | `26.15.1` | Installs the site's npm dependencies. |

---

## 7. Build & Delivery Tools

| Concern | Technology | Version | How it is used |
| --- | --- | --- | --- |
| CI | **Jenkins**, driven by the owner's **yggdrasil** catalog | — | Runs the checks of `yggdrasil.yml` on every pull request and the publish step on a version tag. |
| CI image | `mcr.microsoft.com/dotnet/sdk` | `10.0.405` | The image every .NET check runs in. |
| Package feed | **nuget.org** | — | Where `ArturRios.Billing` and `ArturRios.Billing.Gateway` are published, from `0.1.0`, at one version. |
| Dependency updates | **Renovate**, extending `artur-rios/yggdrasil//renovate/default` | — | Proposes version upgrades as pull requests. |

---

## 8. Version Summary

| Category | Package / Tool | Version |
| --- | --- | --- |
| Platform | .NET (`net10.0`) | `10` |
| SDK | .NET SDK | `10.0.405` |
| Language | C# | `latest` |
| Library | Microsoft.Extensions.DependencyInjection.Abstractions | `10.0.16` |
| Library | System.Security.Cryptography (base class library) | ships with .NET 10 |
| Testing | xunit.v3.mtp-off | `4.0.4` |
| Testing | xunit.runner.visualstudio | `4.0.2` |
| Testing | Microsoft.NET.Test.Sdk | `18.13.0` |
| Testing | coverlet.collector | `10.1.1` |
| Testing | ReportGenerator | `5.6.5` |
| Docs | Hugo | `0.173.2` |
| Docs | Docsy | `0.19.0` |
| Docs | sass-embedded | `1.108.2` |
| Docs | Node | `26.15.1` |
| CI | Jenkins + yggdrasil | — |
| CI | mcr.microsoft.com/dotnet/sdk image | `10.0.405` |
| Delivery | nuget.org | — |
| Maintenance | Renovate | — |
