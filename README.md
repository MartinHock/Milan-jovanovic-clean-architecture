# Clean Architecture — our .NET 11 development of Milan Jovanović's template

This repository is **our independent adaptation and continued maintenance** of the original **Clean Architecture template created by Milan Jovanović**. Milan is the author of the original template; the changes, tests, CI workflows, dependency upgrades and decisions in this repository are our own and must not be attributed to him.

**Original:** [Milan Jovanović's Clean Architecture template](https://milanjovanovic.tech/templates/clean-architecture). The original is distributed as a ZIP; this repository is **not** a Git fork of a canonical upstream. We compare verified ZIP artifacts and reconcile original functionality while preserving validated local improvements rather than implying shared Git ancestry. See [UPSTREAM_DELTA.md](UPSTREAM_DELTA.md) for the dated, reproducible original-to-main comparison, decisions, limitations and complete file inventory.

## Current implementation

- **.NET 11**, SDK pinned through `global.json`; central package management in `Directory.Packages.props`. EF Core **11.0.1**, Npgsql.EntityFrameworkCore.PostgreSQL **11.0.0** and EFCore.NamingConventions **11.0.0** are centrally managed and validated by the existing build, tests and NuGet security audit.
- **Clean Architecture** with SharedKernel, Domain, Application, Infrastructure and Web.Api; MediatR-free CQRS handlers, decorators, Minimal APIs, PostgreSQL, JWT with refresh-token rotation, permission authorization and HybridCache.
- **Built-in OpenAPI / Scalar**, Serilog and OpenTelemetry; Grafana/Loki/Tempo/Prometheus via the existing LGTM stack. Grafana is mapped to loopback port **3300** by default. The official LGTM 0.42.0 and 0.43.0 candidates were investigated separately and **not approved for adoption**; do not infer an image security clearance from a successful application build.
- **Native xUnit v3 / Microsoft Testing Platform**, Shouldly, architecture/unit/integration tests, PostgreSQL Testcontainers, TRX and Cobertura coverage reporting.
- **GitHub Actions** for build and PR validation, NuGet vulnerability audit, CodeQL, Dependabot grouping and a separate observability E2E workflow. A green ordinary build does **not** establish that the opt-in observability E2E checks ran or that CodeQL analyzed every PR.

## Getting started

Prerequisites: the .NET SDK selected by `global.json` and Docker for PostgreSQL, observability and container-backed integration tests.

```bash
docker compose up -d
dotnet run --project src/Web.Api
```

To run the tests, with Docker running:

```bash
dotnet test CleanArchitecture.slnx
```

The test projects use native Microsoft Testing Platform; for CI-compatible reporting, follow the existing build workflow and its project-specific reporting arguments rather than assuming legacy VSTest flags.

## Attribution, changes and limitations

This README describes **our current main**, not a feature list endorsed or maintained by Milan Jovanović. The verified original ZIP baseline, 65 differing paths, major technical extensions, security/API differences still under review, and historical PR references are documented in [UPSTREAM_DELTA.md](UPSTREAM_DELTA.md). Original-template pagination, login validation, CORS/security headers, idempotency, Scalar and logging-only registration notifications have been reconciled through PRs #86–#93. The final complete ZIP comparison remains pending.

For Milan's own material, see [Pragmatic Clean Architecture](https://www.milanjovanovic.tech/pragmatic-clean-architecture).
