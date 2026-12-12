# Operations & Infrastructure Document — ArturRios.Billing

## 1. Introduction

### 1.1 Purpose

This document captures **cross-cutting platform concerns** for **ArturRios.Billing** that fall outside
the domain modeled in the [Vision Document](Vision%20Document.md),
[System Requirements Document](System%20Requirements%20Document.md), and
[Use Case Specification Document](Use%20Case%20Specification%20Document.md).

These are capabilities of the *repository and its delivery* rather than of the contract, so they are
documented here to keep the domain documents focused while still tracking the work formally. The
specific technologies and versions this platform is built on are defined once in the
[Technology Stack Document](Technology%20Stack%20Document.md) and referenced from here rather than
duplicated.

### 1.2 Scope

- Technical foundation: the solution, projects and repository files, matching the sibling `ArturRios.*`
  libraries (`dotnet-jwt` is the reference).
- Configuration: what the library reads, which is nothing of its own.
- Logging: none in the core.
- Environments: local, CI and nuget.org.
- Build and delivery: the yggdrasil checks, packing, publishing and the documentation site.

The library has no runtime surface of its own, so it has no health or monitoring endpoints.

---

## 2. Technical Foundation

### 2.1 Overview

The repository holds two packable class libraries, `ArturRios.Billing` and `ArturRios.Billing.Gateway`,
one xUnit test project for each, the CI scripts the owner's yggdrasil catalog runs, and a Hugo
documentation site. The two packages share one version and are published together from one tag. The scaffold establishes the
solution, the package metadata, the test project with its category rule, the CI checks and the release
mechanics; every use case then adds types to the library and tests to the test project.

### 2.2 Solution Architecture

```mermaid
graph TD
    subgraph Solution["src/ArturRios.Billing.sln"]
        LIB[ArturRios.Billing<br/>contract, records, helpers, null provider]
        GW[ArturRios.Billing.Gateway<br/>gateway contract, records, validator]
        TESTS[ArturRios.Billing.Tests<br/>unit tests]
        GWTESTS[ArturRios.Billing.Gateway.Tests<br/>unit tests]
    end

    subgraph Consumers["Other repositories"]
        KIT[ArturRios.Billing.Testing]
        PP[ArturRios.Billing.Paddle / Polar / Stripe]
        APP[Apps]
    end

    TESTS --> LIB
    GWTESTS --> GW
    GW --> LIB
    KIT --> LIB
    KIT --> GW
    GWP[Gateway packages] --> GW
    ENG[Billing engines] --> GW
    PP --> LIB
    APP --> LIB
    LIB --> DI[Dependency-injection abstractions]
```

### 2.3 Repository Layout

```
dotnet-billing/
├── src/
│   ├── ArturRios.Billing.sln
│   ├── ArturRios.Billing/        ArturRios.Billing.csproj: contract, records, helpers
│   └── ArturRios.Billing.Gateway/ ArturRios.Billing.Gateway.csproj: the gateway contract
│                                 (see the Testing Specification §4)
├── tests/
│   ├── ArturRios.Billing.Tests/
│   └── ArturRios.Billing.Gateway.Tests/
├── ci/
│   ├── test.sh                   restore, format check, Release build, category check
│   ├── coverage.sh               every test once with coverage, HTML report
│   ├── pack.sh                   packs the release version on the owner's tag
│   └── branch-policy.sh          release/x.y.z must carry <Version>x.y.z
├── docs/
│   ├── initial/                  the starting documents and the brainstorm
│   ├── requirements/             this folder
│   ├── hugo.toml, content/, layouts/, static/, i18n/, archetypes/, package.json
├── yggdrasil.yml
├── Dockerfile                    builds the documentation site
├── CHANGELOG.md                  Keep a Changelog
├── CONTRIBUTING.md               branching, commits, tests, release flow
├── LICENSE                       Artur Rios Attribution License
├── README.md
├── .editorconfig, .gitignore, .gitattributes, .dockerignore
└── renovate.json
```

### 2.4 Platform Requirements

| ID | Requirement |
| --- | --- |
| IR-01 | The solution shall be `src/ArturRios.Billing.sln`, holding the library projects `src/ArturRios.Billing/ArturRios.Billing.csproj` and `src/ArturRios.Billing.Gateway/ArturRios.Billing.Gateway.csproj` and the test projects `tests/ArturRios.Billing.Tests/ArturRios.Billing.Tests.csproj` and `tests/ArturRios.Billing.Gateway.Tests/ArturRios.Billing.Gateway.Tests.csproj`, one folder per project. |
| IR-02 | The library shall target the framework of the [Technology Stack Document](Technology%20Stack%20Document.md), with nullable reference types on, `LangVersion` `latest`, and its XML documentation file generated. |
| IR-03 | The library shall be packable with `PackageId` `ArturRios.Billing`, its `<Version>` in the project file, starting at `0.1.0`, and the license, README and repository URL in its package metadata. |
| IR-04 | The test project shall reference the library and the test packages of the Technology Stack Document, and every test shall carry a `Category` trait. |
| IR-05 | `ci/test.sh` shall restore, check formatting with `dotnet format --verify-no-changes`, build in Release, and fail when any test has no `Category` trait. The `coverage` check runs it first; it runs no test itself. |
| IR-06 | `ci/coverage.sh` shall run every test once with coverage collected, fail when any test is skipped, and write the HTML coverage report. |
| IR-07 | `ci/pack.sh` shall pack the library in Release with the version of the owner's tag, and fail when the project's `<Version>` differs. |
| IR-08 | `ci/branch-policy.sh` shall fail a `release/x.y.z` pull request into `main` whose project `<Version>` is not `x.y.z`. |
| IR-09 | `yggdrasil.yml` shall declare the `coverage` check alone, which runs `ci/test.sh` before the tests (there is no separate `test` check, as in `dotnet-jwt`), the `branchPolicy` step, the documentation site's `deploy.inputs` on `coverage`, and the `publish.nuget` step, in the images of the Technology Stack Document. |
| IR-10 | The repository shall hold `CHANGELOG.md` (Keep a Changelog, with an `[Unreleased]` section), `CONTRIBUTING.md` (branching, commits, tests and release flow), `LICENSE` (Artur Rios Attribution License), `README.md`, `.editorconfig` and `renovate.json`, as `dotnet-jwt` does. |
| IR-11 | A Hugo documentation site under `docs/`, built by the repository's `Dockerfile`, shall document the package and serve the coverage report at `/coverage-report/`. |
| IR-12 | The library shall reference no logging package and write no log. |
| IR-13 | The repository shall build and its tests pass with only the .NET SDK installed: no database, container or network service is needed. |
| IR-14 | `ArturRios.Billing.Gateway` shall be packable with `PackageId` `ArturRios.Billing.Gateway`, reference `ArturRios.Billing` as a project reference (a package dependency at the same version once packed), and carry the same `<Version>` and package metadata as `ArturRios.Billing`. |
| IR-15 | `ci/pack.sh` shall pack both libraries with the version of the owner's tag, and fail when either project's `<Version>` differs from it or from the other's; `ci/branch-policy.sh` shall check both projects' `<Version>`. |
| IR-16 | `yggdrasil.yml`'s `publish.nuget` step shall push both packages from the one tag. |
| IR-17 | The gateway library shall reference no logging package and write no log, as IR-12. |

---

## 3. Configuration

The library reads no configuration of its own. It gives provider packages the means to read theirs:

| Concern | Mechanism | Notes |
| --- | --- | --- |
| Provider settings | `PrefixedSettings` over the app's read function | Names are `{PREFIX}_{NAME}`; the prefix is the app's. The app usually passes `Environment.GetEnvironmentVariable`. |
| Plan map | One setting per provider, parsed by `PlanMap` | `code:monthlyId:yearlyId` and `code:id` entries. |
| Coupon map | One optional setting per provider, parsed by `CouponMap` | `code:id` entries. |
| Reference proof | `ReferenceProofOptions`, passed in code at registration | The label and field names; the key derives from the provider's webhook secret, so there is no secret of its own. |
| Billing off | `AddNullBilling()` | Reads no setting. |

Secrets (API keys, webhook secrets) are the provider packages' settings; the library never logs them
and never puts them in an exception message.

---

## 4. Logging & Monitoring

The core writes no log: it does no I/O worth logging, and what it handles — references, proofs,
setting values — must never reach a log.

| Concern | Approach |
| --- | --- |
| Log format | Not applicable to the core; providers log structured messages through `Microsoft.Extensions.Logging`. |
| Destination | The app's logging configuration, for provider packages. |
| Never logged | Customer, subscription and checkout ids, references, proofs, API keys, webhook secrets, request and response bodies — by any package of the family. |

---

## 5. Environments

| Environment | Purpose | Differences |
| --- | --- | --- |
| Local | Development on the owner's machines | The .NET SDK of `~/.dotnet`; `dotnet build` and `dotnet test` on `src/ArturRios.Billing.sln`. |
| CI | Every pull request on Forgejo | Jenkins runs `yggdrasil.yml`'s checks in the pinned SDK image and reports them as commit statuses. |
| Documentation | The published docs site | Built from `docs/` with the coverage report of the `coverage` check. |
| nuget.org | The published package | Receives a version only from the owner's tag on `main`. |

---

## 6. Build & Delivery

1. **Pull request into `develop`:** Jenkins runs `coverage` (`ci/coverage.sh`, which runs
   `ci/test.sh` first), and yggdrasil's branch policy. Every check must be green before a human merges.
2. **Release:** a CHANGELOG pull request into `develop`, then `release/x.y.z` into `main`, where the
   branch policy also runs `ci/branch-policy.sh`.
3. **Publish:** the owner's annotated tag `x.y.z` on `main`'s merge commit runs `publish.nuget`:
   `ci/pack.sh` packs both libraries at that version without credentials, and yggdrasil pushes both
   packages to nuget.org.
4. **Documentation:** the docs site deploys with the `coverage` check's report as its input.
5. **Confirmation:** the version is listed at both
   `https://api.nuget.org/v3-flatcontainer/arturrios.billing/index.json` and
   `https://api.nuget.org/v3-flatcontainer/arturrios.billing.gateway/index.json`.

Adding the repository to the yggdrasil catalog (`catalog.yaml`) and setting up the GitHub mirror are the
owner's steps, outside this repository.

---

## 7. Traceability

| Platform capability | Requirements |
| --- | --- |
| Solution and projects | IR-01 through IR-04 |
| CI scripts and pipeline | IR-05 through IR-09 |
| Repository files and documentation site | IR-10 through IR-11 |
| Self-containment | IR-12 through IR-13 |
| The gateway package | IR-14 through IR-17 |
