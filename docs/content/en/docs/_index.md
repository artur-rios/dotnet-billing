---
title: Documentation
linkTitle: Documentation
weight: 20
description: >-
  The provider-neutral billing contract for .NET apps, and the payment-gateway contract billing engines use to move money.
---

This repository ships two packages, at one version:

| Package | What it is |
| --- | --- |
| `ArturRios.Billing` | The provider contract: `IBillingProvider`, its neutral types and results, the helpers every provider package shares, and a null provider for running with billing off. |
| `ArturRios.Billing.Gateway` | The payment-gateway contract a billing engine uses to move money through a payment company: cards, saved methods, payments, refunds and notifications. |

> The packages are being built. Their first release, `0.1.0`, publishes both to nuget.org; until then
> this page describes what they will hold, and the
> [specifications](https://git.techcraftsmen.net/artur-rios/dotnet-billing/src/branch/develop/docs/requirements)
> are the reference.

## Requirements

- .NET 10.0 or later

## Installation

```bash
dotnet add package ArturRios.Billing
dotnet add package ArturRios.Billing.Gateway
```

## Legal Details

This project is licensed under the [Artur Rios Attribution License](https://github.com/artur-rios/dotnet-billing/blob/main/LICENSE). It is free and open source: you may view, use, fork, modify, and extend it, provided you credit the author, Artur Rios, with a link to [artur-rios.tech](https://artur-rios.tech) or [github.com/artur-rios](https://github.com/artur-rios).
