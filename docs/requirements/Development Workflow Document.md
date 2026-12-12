# Development Workflow Document — ArturRios.Billing

## 1. Purpose

This document defines **how a use case moves from backlog to merged** — the branch, the issue status
transitions, the review gates, the testing gate, and the pull request. It is the standard every
contributor (human or agent) follows so that each use case in the
[Use Case Specification Document](Use%20Case%20Specification%20Document.md) is delivered the same way.
It is the normative form of [Workflow](../initial/Workflow.md); where the two could differ, that
document wins and this one is corrected.

It complements the [Testing Specification Document](Testing%20Specification%20Document.md), which
defines *how* the tests themselves are written; this document defines *when* they happen in the
delivery flow.

> **One use case = one branch = one issue = one pull request.**

The repository's home is Forgejo, `git.techcraftsmen.net/artur-rios/dotnet-billing`; issues,
milestones and pull requests live there. The GitHub mirror is read-only.

This repository is the first of the billing family: nothing in it depends on `dotnet-billing-testing`,
`dotnet-billing-paddle`, `dotnet-billing-polar` or `dotnet-billing-stripe`, which all build on it. Only
the billing libraries are worked on here; moving an app onto them happens in that app's repository.

## 2. Workflow at a glance

```mermaid
flowchart TD
    A["Pick a use case<br/>(issue in Todo)"] --> B["Load the specifications"]
    B --> C["Refine design and plan"]
    C --> G1{"Approved?"}
    G1 -->|No| C
    G1 -->|Yes| D["Create branch from develop<br/>feature/uc-##-use-case-name"]
    D --> E["Move issue → In Progress"]
    E --> F["Implement, test first"]
    F --> G2{"Approved to test?"}
    G2 -->|No| F
    G2 -->|Yes| H["Move issue → Testing"]
    H --> I["Run the full suite"]
    I --> J{All pass?}
    J -->|No| K["Fix code / tests"]
    K --> I
    J -->|Yes| G3{"Approved to open PR?"}
    G3 -->|Yes| L["Open pull request into develop"]
    L --> M["Human review"]
    M --> N{Approved?}
    N -->|Changes requested| K
    N -->|Yes| O["Human merge, delete branch"]
    O --> G4{"Approved to close?"}
    G4 -->|Yes| P["Move issue → Done and close it"]
```

## 3. Issue status lifecycle

| Order | Status | Set when |
| --- | --- | --- |
| 1 | **Todo** | The use case has not been started (default). |
| 2 | **In Progress** | A branch has been created and implementation has begun. The only transition made without approval. |
| 3 | **Testing** | Implementation is finished and approved; the suite is being run and fixed until green. |
| 4 | **Done** | The pull request has been reviewed and merged; the issue is then **closed**. |

An issue only ever moves **forward** during normal flow. If review requests changes, work continues on
the same branch (still linked to the same issue) until the suite passes again and the pull request is
re-reviewed.

### Review gates

| Gate | Before | Who approves |
| --- | --- | --- |
| Design and plan | Creating the branch and writing code | The owner |
| Code complete | Moving the issue to Testing | The owner |
| Suite green | Opening the pull request | The owner |
| Merged | Moving the issue to Done | The owner |

At each gate the implementer stops, summarizes what the stage completed and what comes next, and waits
for a clear go-ahead. Gates are never batched, except in a milestone the owner authorizes as a batch.

### Milestone batches

The owner may authorize a whole milestone at once, naming its issues. For that milestone, each gate
becomes a check the implementer must pass, and a failed check stops the batch:

| Gate | Becomes | The batch stops when |
| --- | --- | --- |
| Design and plan | Every `AF-xx` maps to a failure path, every cited `FR-xx` exists, the plan is test-first | A cited requirement does not exist, or a flow can be read more than one way |
| Code complete | The main flow and every `AF-xx` are implemented | A flow is missing or partial |
| Suite green | The full suite, unfiltered, run and passing | It still fails after three fix attempts |
| Merged | `branch-policy` and `coverage` pass on Jenkins; the implementer merges with a merge commit, deletes the branch and closes the issue | A check fails, or the merge conflicts or is refused |

Each use case still has its own branch, issue and pull request, and the next starts from an up-to-date
`develop`. When the batch stops, its branch and pull request stay as they are, and the use cases
already merged stay merged. A pull request that changes `yggdrasil.yml` or a Jenkinsfile is still the
owner's to merge, and nothing is force-pushed, self-approved or merged past a protection.

## 4. Step-by-step

### Step 1 — Load the specifications

Read the target use case (actors, pre/postconditions, main flow, every `AF-xx`) in the
[Use Case Specification Document](Use%20Case%20Specification%20Document.md), its `FR-xx` requirements
and the data model in the [System Requirements Document](System%20Requirements%20Document.md), the
[Testing Specification Document](Testing%20Specification%20Document.md) and the
[Technology Stack Document](Technology%20Stack%20Document.md). Locate the use case's issue.

### Step 2 — Refine the design and plan

Turn the specification into a concrete design for this codebase — which types, members and helpers,
and how each alternative flow maps to a billing result, an error code or an exception — and a written,
test-first implementation plan. **Present both and wait for approval.**

### Step 3 — Branch from `develop`

Every use case is implemented on its own branch, created from an up-to-date `develop`:

```bash
git switch develop
git pull
git switch -c feature/uc-03-sign-and-verify-a-reference
```

**Branch naming pattern:**

```
feature/uc-##-use-case-name
```

`##` is the zero-padded use case number; `use-case-name` is the use case's name in lower-case
kebab-case.

| Use case | Branch |
| --- | --- |
| UC-01: Express a provider call's result | `feature/uc-01-express-a-provider-calls-result` |
| UC-03: Sign and verify a reference | `feature/uc-03-sign-and-verify-a-reference` |
| UC-08: Run with billing off | `feature/uc-08-run-with-billing-off` |

`develop` and `main` are protected: nothing is pushed to them directly.

### Step 4 — Move the issue to **In Progress**

As soon as the branch exists, set the issue to **In Progress**. This is the one status change made
without asking.

### Step 5 — Implement

Implement the main flow and every alternative flow, following the repository's patterns. Write the
failing test first, then the code. Commit on the branch as you go, in lowercase Conventional Commits
(`feat`, `fix`, `docs`, `chore`, `build`, `test`, `refactor`), with a subject of at most 50 characters
and a body that says why.

When code-complete, **stop and ask** before moving on. After approval, set the issue to **Testing**.

### Step 6 — Test until green

Following the [Testing Specification Document](Testing%20Specification%20Document.md):

1. Complete the tests for the main flow and each applicable `AF-xx` alternative flow.
2. **Run the suite** (`dotnet test src/ArturRios.Billing.sln`).
3. **Fix** any failures — in the implementation or the tests.
4. **Re-run**, and repeat until every test passes.

A use case does not leave the Testing stage until the full suite is green. Report the results and
**stop and ask** before opening the pull request.

### Step 7 — Open a pull request

With approval, push the branch and open a pull request from `feature/uc-##-…` into `develop` on
Forgejo. The description says what changes and why, how it was tested, and anything to do after
merging, references the issue (`Closes #<issue-number>`), and ends with the Claude Code line when an
agent wrote it. The use case's user-visible change goes into `CHANGELOG.md` under `[Unreleased]`.
Jenkins runs the `coverage` and branch-policy checks and reports them on the pull request.

### Step 8 — Human review and merge

- The pull request is **reviewed by a human**. Requested changes are addressed on the same branch
  (back to Step 6 whenever code changes, so the suite stays green).
- Once approved, and only with every check green, a human **merges the pull request** with a merge
  commit.
- The **branch is deleted** after the merge.

> Review and merge are **human actions**. An agent may prepare and push the pull request, but must not
> self-approve, merge it, or delete its branch, except in a milestone batch (§3), where it merges once
> the checks pass.

### Step 9 — Close the issue

After the merge, **ask**, then set the issue to **Done** and **close** it. In a milestone batch, the
implementer closes it without asking.

## 5. Releases

Releases are the owner's call and follow `CONTRIBUTING.md`:

1. A pull request into `develop` moves the `[Unreleased]` entries of `CHANGELOG.md` under the new
   version.
2. A `release/x.y.z` branch and its pull request into `main`; the branch policy check requires the
   `<Version>` of both library projects to be `x.y.z`.
3. Once merged, the owner's annotated tag `x.y.z` on the merge commit publishes both packages,
   `ArturRios.Billing` and `ArturRios.Billing.Gateway`, to nuget.org.
4. The release is confirmed when the version is listed at both
   `https://api.nuget.org/v3-flatcontainer/arturrios.billing/index.json` and
   `https://api.nuget.org/v3-flatcontainer/arturrios.billing.gateway/index.json`.

A tag is never moved or deleted.

## 6. Definition of Done

A use case is done only when **all** of the following hold:

- [ ] Implemented on a `feature/uc-##-use-case-name` branch created from `develop`.
- [ ] Main flow and every alternative flow from the specification are implemented.
- [ ] Tests cover it per the Testing Specification.
- [ ] The full test suite passes.
- [ ] `CHANGELOG.md` has the change under `[Unreleased]`.
- [ ] A pull request was reviewed by a human and merged.
- [ ] The branch was deleted.
- [ ] The issue is in **Done** and closed.

## 7. References

- [Workflow](../initial/Workflow.md) — the operational form of this process.
- [Use Case Specification Document](Use%20Case%20Specification%20Document.md) — the use case definitions and their flows.
- [Testing Specification Document](Testing%20Specification%20Document.md) — how the tests are written.
- [System Requirements Document](System%20Requirements%20Document.md) — functional/non-functional requirements.
- [Technology Stack Document](Technology%20Stack%20Document.md) — technologies and versions used.
