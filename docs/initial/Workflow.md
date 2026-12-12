# Workflow — ArturRios.Billing

How a single use case is delivered, from picking it up to closing it out. The formal, normative
version of this process lives in the
[Development Workflow Document](../requirements/Development%20Workflow%20Document.md); this document
is the operational form an implementer follows step by step.

It is the same process the owner's other projects use (see `hermes-api`), adapted to a library.

> **One use case = one branch = one issue = one pull request.**

The repository lives on Forgejo at `git.techcraftsmen.net/artur-rios/dotnet-billing`, with a read-only mirror
on GitHub. Issues, milestones and pull requests are on Forgejo.

## Where this repository sits in the family

The billing libraries are built in order, because each one references the one before it:

1. `dotnet-billing` — the contract, `ArturRios.Billing`.
2. `dotnet-billing-testing` — the conformance kit, `ArturRios.Billing.Testing`.
3. `dotnet-billing-paddle` — the Paddle provider, extracted from Heimdall; the pattern the others follow.
4. `dotnet-billing-polar` and `dotnet-billing-stripe` — the Polar and Stripe providers.

This repository comes first: nothing in it may depend on the others.

Only the billing libraries are worked on here. Moving Heimdall, or any other app, onto them happens in
that app's own repository and session.

## Invocation

Work starts when a use case is named by its identifier, e.g. `UC-03`. If the identifier is missing
or ambiguous, ask which one before doing anything else. One pass handles exactly **one** use case.

## The golden rule: pause at every stage boundary

The work is reviewed before it advances. Therefore:

- **The only status change made unattended is `Todo → In Progress`**, right after the branch is
  created. It signals that work has begun.
- **Every other stage transition requires explicit approval first.** Before moving to **Testing**,
  before opening a **pull request**, and before moving to **Done**, stop, show what was done, and
  ask. Do not batch these.
- **Never merge the pull request, never self-approve, never delete the branch.** Review, merge and
  branch deletion are human actions. An agent may *prepare and push* the pull request. The one
  exception is a milestone the owner authorizes as a batch (below).

When pausing, summarize what the stage completed, state what comes next, and wait for a clear
go-ahead.

## The exception: a milestone the owner authorizes as a batch

The owner may authorize a whole milestone at once, naming its issues. For that milestone only, the
approval gates become checks the implementer must pass, and the implementer carries each use case
through to the end without stopping:

- Each use case is still loaded fresh, designed, planned test-first, implemented with every
  alternative flow, and tested until the full suite is green, on its own branch and pull request.
- Where the owner would have approved, the implementer checks instead: every `AF-xx` maps to a
  failure path and every cited `FR-xx` exists; every flow is implemented; the suite was run unfiltered
  and passed.
- Once the pull request's checks (`branch-policy` and `coverage`) pass on Jenkins, the implementer
  merges it with a merge commit, deletes the branch, closes the issue, and starts the next use case
  from an up-to-date `develop`.
- **The batch stops**, leaving the branch and pull request as they are, when the suite still fails
  after three fix attempts, a check fails, the merge conflicts, a cited requirement does not exist, or
  a flow can be read more than one way. Use cases already merged stay merged.
- A pull request that changes `yggdrasil.yml` or a Jenkinsfile is still the owner's to merge, and
  nothing is ever force-pushed, self-approved, or merged past a protection.

Outside such a milestone, the golden rule above holds.

## Workflow overview

```
Load specs → Refine (design → plan) → [approval] → Branch + issue→In Progress
  → Implement → [approval] → issue→Testing → Test until green → [approval]
  → Open PR → [human review + merge + delete branch] → [approval] → issue→Done
```

Steps 1–2 and every `[approval]` gate are where the implementer stops.

---

## Step 1 — Load the specifications

Read the relevant requirements documents before designing anything. Pull the specifics for this use
case; do not work from memory:

- [Use Case Specification Document](../requirements/Use%20Case%20Specification%20Document.md)
  — the target use case: actors, pre/postconditions, main flow, and every `AF-xx` alternative flow.
- [System Requirements Document](../requirements/System%20Requirements%20Document.md)
  — the `FR-xx` requirements traced to it, plus the data model and the public API surface.
- [Development Workflow Document](../requirements/Development%20Workflow%20Document.md)
  — the normative delivery process.
- [Testing Specification Document](../requirements/Testing%20Specification%20Document.md)
  — how the tests will be written.
- [Technology Stack Document](../requirements/Technology%20Stack%20Document.md)
  — the libraries, versions, and patterns to build with.

Then locate the tracking issue for this use case.

## Step 2 — Refine the design and plan

The specification is the *what*; a repository-specific *how* is still needed before coding.

1. **Design** — turn the specification and its traced requirements into a concrete design for this
   codebase: which types, members and helpers are needed, and how each alternative flow maps to a
   billing result or a reading. Ground it in the patterns already present in the repository.
2. **Plan** — capture the result as a written, step-by-step implementation plan, sequenced
   test-first per the Testing Specification.

**Present the refined design and plan, and wait for approval before writing any code.** This is the
first review gate.

## Step 3 — Branch and move the issue to In Progress

Once the plan is approved, create the branch from an up-to-date `develop` using the naming pattern
`feature/uc-##-use-case-name`:

```bash
git switch develop && git pull
git switch -c feature/uc-03-sign-and-verify-a-reference
```

- `##` — the zero-padded use case number.
- `use-case-name` — the use case name in lower-case kebab-case.

Then — the **one** status change made without asking — move the issue to **In Progress**.

## Step 4 — Implement

Execute the approved plan, following the repository's established patterns. Implement the main flow
**and every alternative flow** from the specification. Write the failing test first, then the code.
Commit on the branch as you go, in lowercase Conventional Commits.

## Step 5 — Pause for review before Testing

When the implementation is code-complete, **stop and ask** before advancing. Summarize what was
built. Only after approval, move the issue to **Testing**.

## Step 6 — Test until green

Following the [Testing Specification Document](../requirements/Testing%20Specification%20Document.md),
complete the tests for this use case (main flow + each applicable `AF-xx`), run the suite, fix
failures, and **re-run until everything passes**:

```bash
dotnet test src/ArturRios.Billing.sln
```

Report the passing results. **Do not open a pull request yet — stop and ask.**

## Step 7 — Open the pull request (after approval)

Once approved, push the branch and open a pull request from `feature/uc-##-…` into `develop`,
referencing the issue so the merge closes it. Add the use case's user-visible change to
`CHANGELOG.md` under `[Unreleased]`. Then **hand off to a human** for review and merge. Do **not**
merge or delete the branch.

## Step 8 — Close out (after the merge)

After the pull request is merged and the branch deleted, **ask** before finishing, then move the
issue to **Done** and confirm it is closed.

---

## Releases

Releases are the owner's call and follow `CONTRIBUTING.md`: a CHANGELOG pull request into `develop`,
then `release/x.y.z` into `main`, and the owner's annotated version tag on the merge commit, which
publishes the package to nuget.org. A release is confirmed when its version is listed on nuget.org.

## Definition of Done

- [ ] Implemented on a `feature/uc-##-use-case-name` branch created from `develop`.
- [ ] Main flow and every alternative flow implemented.
- [ ] Tests cover the use case per the Testing Specification.
- [ ] The full suite passes.
- [ ] `CHANGELOG.md` has the change under `[Unreleased]`.
- [ ] The pull request was reviewed by a human and merged.
- [ ] The branch was deleted.
- [ ] The issue is in **Done** and closed.
