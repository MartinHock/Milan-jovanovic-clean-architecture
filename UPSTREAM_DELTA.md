# Upstream reconciliation — current result

## 2026-12-17 reconciliation checkpoint

PO decision: restore all original template functionality while preserving validated local improvements. The historical selective-import decision below is superseded.

Reference ZIP SHA-256 B0C4B43C217E42811AFCBC14CC81BA2F17B92B2672F77A6B41EF71F29469535A was reverified on Surface. Exported main commit 5f90de5b4a1cff8aa1f12f9849b55b413f3c2830 with git archive into an isolated temporary directory and compared against the extracted original using git -c core.autocrlf=false diff --no-index --name-status. No tracked working copy changed.

Path inventory: 189 original paths, zero missing; 44 modified original paths, 145 without reported differences, 10 local-only paths (199 total). These are Git diff counts, not a fresh per-file SHA-256 inventory or exhaustive behavioral proof.

| Decision | Scope | Evidence |
| --- | --- | --- |
| ADAPT | Bounded pagination, search/sort, compatible response, stable ordering; reuse original generic PagedList | #86, #90, #97 |
| REUSE | Login validator and original validation tests | #87, #93 |
| ADAPT | CORS and security headers | #88 |
| ADAPT | Built-in OpenAPI and Scalar, including launch URLs | #89, #97 |
| ADAPT | Original HybridCache idempotency, scoped by user and operation, hashed key; one-hour rejection, not durable exactly-once or response replay | #91 |
| REUSE | Registration event and logging-only email sender, additional unit test | #92 |
| ADAPT | Original skills, complete index, CLAUDE guidance and Cursor consolidation | #94, #97 |
| KEEP | .NET 11, native xUnit v3/MTP, Shouldly, CI reporting, dependency upgrades, security audit, observability and loopback bindings | Existing validated baseline |

All three workflows passed for #97 before squash merge. No claim that CodeQL ran for every PR. No actual email delivery added. Remaining modified files include package/project settings, CI, Docker/observability, endpoint/validation helpers, pagination and idempotency, documentation and test-platform adaptations. Historical inventory below is retained for provenance, not current counts. Final review classification of the 44 modified original paths at 5f90de5:

- ADAPT (3): .claude/skills/add-migration/SKILL.md, CLAUDE.md, README.md — SDK/tool guidance, local conventions and attribution; refresh stale README counts and native MTP solution command in this PR.
- KEEP (5): .github/dependabot.yml, .github/workflows/build.yml, Directory.Build.props, Directory.Packages.props, docker-compose.yml — grouped updates, native MTP CI, .NET 11, security/dependency updates, loopback telemetry and Grafana port.
- ADAPT (1): docker-compose.dcproj — final review found stale Swagger URL; restore original Scalar URL in this PR.
- KEEP (3): src/Application/Application.csproj, src/Infrastructure/Infrastructure.csproj, src/Web.Api/Web.Api.csproj — remove redundant direct references, retain transitive functionality, security pin and Scalar.
- ADAPT (4): src/Application/Abstractions/Pagination/PagedList.cs, src/Application/Todos/Get/GetTodosQuery.cs, src/Application/Todos/Get/GetTodosQueryHandler.cs, src/Web.Api/Endpoints/Todos/Get.cs — overflow-safe metadata, compatibility response, no tracking, stable sorting, bounds.
- KEEP (5): src/Application/Abstractions/Behaviors/ValidationDecorator.cs, src/Application/Users/Login/LoginUserCommandValidator.cs, src/Web.Api/Extensions/MiddlewareExtensions.cs, src/Web.Api/Extensions/OpenTelemetryExtensions.cs, src/Web.Api/Extensions/ServiceCollectionExtensions.cs — equivalent syntax, formatting or comments.
- KEEP (2): src/Web.Api/DependencyInjection.cs, src/Web.Api/Dockerfile — API explorer and .NET 11 images.
- ADAPT (3): src/Web.Api/Endpoints/Todos/Create.cs, src/Web.Api/Extensions/EndpointExtensions.cs, src/Web.Api/Infrastructure/IdempotencyFilter.cs — direct filter registration (RETIRE redundant WithIdempotency wrapper), scoped keys and original rejection semantics.
- ADAPT (18): all modified original test paths — three test csproj files, eight application unit-test files (CompleteTodo, CreateTodo, GetTodoById, UpdateTodo, LoginUserCommandHandler, LoginUserCommandValidator, RefreshToken, RegisterUser), ArchitectureTests/GlobalUsings.cs and Layers/LayerTests.cs, IntegrationTests/BaseIntegrationTest.cs, IntegrationTestWebAppFactory.cs, Todos/TodosTests.cs, Users/LoginValidationTests.cs and Users/UsersTests.cs. Native MTP, cancellation, Shouldly and expanded equivalent scenarios.

The ten local-only paths are KEEP: .cursorrules, .github/observability-e2e.compose.yml, .github/workflows/{codeql-analysis,nuget-security-audit,observability-e2e}.yml, UPSTREAM_DELTA.md, global.json, tests/Application.UnitTests/Users/UserRegisteredDomainEventHandlerTests.cs, tests/IntegrationTests/ObservabilityIntegrationTests.cs and SecurityHeadersTests.cs.

Review evidence: source and configuration diffs against extracted ZIP, original test scenario comparison and successful #97 CI. No missing paths. No exhaustive proof of all runtime behavior, no dedicated Scalar endpoint smoke test, no actual outbound email and no distributed exactly-once guarantee. Final PR validation remains required.

---

# Upstream delta — Milan Jovanović Clean Architecture template

Status: initial verified baseline, 2026-12-13 (Europe/Berlin); documentation only. This describes **our main compared to the supplied original**, not a list of defects or an approval to change code.

## 1. Authority and reproducibility

- Reference: original template delivered by Milan's email confirmation/download link on 2026-12-13, HTTP 200, application/zip, 122,733 bytes, 189 entries.
- SHA-256: `B0C4B43C217E42811AFCBC14CC81BA2F17B92B2672F77A6B41EF71F29469535A`.
- Surface/iCloud Drive Downloads: `milan-clean-architecture-download-20261213-004519.zip`; byte-identical by SHA-256 to `clean-architecture 5.zip` saved 2026-11-01 14:59 local time. No newer artifact was delivered by that link. Exact author release date/version not established; ZIP internal timestamps are not reliable publication evidence.
- Implementation baseline: [main 983fef5b833673cc8ed535e50e14e11c7de680b3](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/tree/983fef5b833673cc8ed535e50e14e11c7de680b3), verified remote before comparison. This document itself is excluded from that pre-documentation baseline.
- The repo is not a Git fork of a canonical upstream. Template-first means original ZIP comparison and selective imports; no artificial upstream history, new tooling or synchronization infrastructure.
- Previous [#14](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/14) attempted import (189 entries, closed unmerged); [#16](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/16) remains the experimental migration. The exact #14 import-tree equivalence has not been separately established. A feature absent from main may be a newer upstream feature not yet adopted, not an intentional deletion.
- Secondary repositories (genoher, ErginTIRAVOGLU, GeorgeLeithead) are not authoritative; no content from them was used in this comparison. The coordination restart contract remains separate in MartinHock/CleanArchitectures.

Method: fetch the exact main commit into the existing local repository (no branch checkout or tracked working-tree change), export with git archive into an isolated temporary directory, extract both archives, enumerate relative file paths including hidden files, compare SHA-256 per file, check valid UTF-8 CRLF-to-LF normalization for differing files, and inspect git diff --no-index. Main's 183 exported files match the git ls-tree path count. Review selected historical PR descriptions and git log for provenance. No build, test, SQL, Docker, package restore or code execution from either tree. No original archive or application sources committed.

## 2. Quantitative baseline

| Classification | Files |
| --- | ---: |
| Byte-identical | 131 |
| Only CRLF/LF differences | 0 |
| Same path, changed content | 45 |
| Main-only | 7 |
| Original-only (absent from main) | 13 |
| Original total | 189 |
| Main total | 183 |
| Total differing paths | 65 |

Git diff --no-index: 65 files, 662 insertions, 762 deletions (includes tests, documentation, configuration and source; not a measure of removable production LOC). 131/189 original files are byte-identical. Diff includes some BOM/formatting changes alongside substantive changes. Counts are path/content-based, not a proof of behavioral equivalence, security clearance, or historic intent.

## 3. Decision register

Dispositions below are recommendations pending PO review. KEEP = retain justified local difference for now; RECONCILE = assess existing original/experiment before adopting or retaining a difference; RETIRE-CANDIDATE = removal/simplification to investigate, not permission to remove; DEFER = no current action. Priority P1 security/contract, P2 maintenance, P3 documentation/tooling. All exact file paths are enumerated in section 5.

| Area | Original → our main (verified) | Reason / historical evidence | Proposed disposition |
| --- | --- | --- | --- |
| Framework / SDK | net10.0 → net11.0, Docker SDK and runtime 10→11; new global.json SDK 11.0.100 latestPatch | [#35](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/35): minimal framework upgrade, retain EF 10 initially; redundant direct Logging.Abstractions reference removed after NU1510 | KEEP P2; do not infer EF 11 compatibility |
| Package versions | EF Core 10.0.9→10.0.15; Npgsql EF 10.0.2→10.0.4; HybridCache 10.7.0→10.11.1; OTel 1.15/1.16→1.21; ASP.NET JwtBearer, OpenApi and Mvc.Testing 10.0.9→11.0.0; other minor/patch upgrades | [#6](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/6), [#10](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/10), [#12](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/12), [#13](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/13), [#58](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/58), [#59](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/59). #59 explicitly resolved Swashbuckle/OpenAPI version conflict in coordinated group; EF 11 excluded due to Npgsql incompatibility in #46 | KEEP P2 existing compatible baseline; no new updates here; review dependency groups later |
| Test runner | xUnit 2.9.3 + VSTest/Test SDK 18.7.0 + VS runner 3.1.5 + coverlet.collector 10.0.1 → native xUnit v3 4.0.4/MTP executable projects, TRX 2.5.3, CodeCoverage 18.12.0. Shouldly 4.3.0 already in original and unchanged. NSubstitute 5.3.0→6.2.0; PostgreSQL Testcontainers 4.14.0→4.17.0 | [#7](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/7), [#55](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/55): reuse Ardalis native MTP config, preserve reports and reject legacy package refs | KEEP P2; native platform APIs instead of new test infrastructure |
| Test adaptation | TestContext.Current.CancellationToken passed to EF, HTTP, JSON, container start and migration; ValueTask async lifecycle; explicit Xunit import and NetArchTest TestResult alias | xUnit v3 migration; exact per-line attribution not fully established | KEEP P2; original feature-specific tests missing separately (below) |
| Build / Dependabot | Original daily NuGet and main build; local adds 10 PR limit, grouped Microsoft/test/other minor+patch, majors ungrouped; PR Build trigger, pinned SDK, legacy VSTest guard, per-project minimum tests and TRX/Cobertura artifact upload | #8 grouping and PR validation; #55 native MTP reporting | KEEP P2; reuse existing workflows |
| Security CI | Original has no separate NuGet audit or CodeQL workflow in this ZIP; main adds both; NuGet audit direct+transitive high severity as errors; CodeQL C# security-and-quality, monthly/manual, PR path filter limited to its workflow file | [#53](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/53) security baseline | KEEP P1; do not claim CodeQL runs for every code PR; verify coverage/policy separately |
| Observability | Both already use grafana/otel-lgtm:0.29.1 and OTLP. Main binds Grafana 127.0.0.1:3300 and OTLP ports to loopback instead of broad 3000/4317/4318 binds; adds isolated compose and 153-line E2E test file with two Facts plus workflow | [#15](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/15) replaced Seq in our earlier baseline, avoids local port 3000 collision, verifies log/span/metric ingestion; new original has independently adopted LGTM. #55 preserves E2E/TRX | KEEP P1 loopback and real telemetry checks; no justification for a separate fork of the observability stack solely to use Grafana |
| API documentation | Original built-in ASP.NET OpenAPI + Scalar 2.16.15 and JWT document transformer; main Swashbuckle 11.0.1/Swagger, security definition and requirement; launch URLs differ. Main also has separate Swagger registrations and AddControllers | #14 unmerged; #59 solves current dependency compatibility, not a documented decision to reject Scalar. Historical reason for retaining Swagger not verified | RECONCILE P2: compare existing #16 and built-in/Scalar option; RETIRE-CANDIDATE redundant registration and unused MVC, do not introduce new wrappers |
| Todo query contract | Original search/sort/pagination (default page 1, size 10), PagedList and total count; main returns unpaged list, retains owner check | #14/#16 not merged; no PO decision to reject pagination found in inspected evidence | RECONCILE P1: response-shape compatibility, bounded queries, input validation; reuse upstream implementation only after review |
| Idempotency | Original POST todos opt-in endpoint filter using HybridCache, one-hour duplicate-key rejection (409), no response replay; main filter/extension/use and original integration assertion absent | #16 explicitly requires API contract and security review, especially idempotency | RECONCILE P1: evaluate necessity, identity/operation scoping, concurrency, failures and persistence semantics before import. Not full durable idempotency; do not blindly copy or build another filter |
| Login validation | Original FluentValidation email nonempty/format and password nonempty, 4 unit + 2 integration Facts; main lacks validator and those test files | #14/#16 unmerged; no intentional rejection evidenced | RECONCILE P1; evaluate error semantics and reuse existing upstream validator/tests, not custom validation |
| Security response headers / CORS | Original middleware adds five response headers; configuration-based origin allowlist with headers/methods/credentials and UseCors; main lacks those specific registrations/middleware/config | #14/#16 unmerged; no deliberate rejection evidenced | RECONCILE P1: inspect actual exposure/hosting needs and native mechanisms; missing CORS is not automatically insecure and enabling credentials requires care; do not claim exploitability from static delta |
| Registration / notifications | Original event includes email and invokes logging-only IEmailSender; main event carries ID only and has two no-op event handler classes with TODOs; no notification interface/DI implementation | git log shows initial baseline dbd6ebc for retained older code; no documented decision to retain duplicates or omit newer stub | RETIRE-CANDIDATE P2: duplicate no-op handlers if no requirement; do not import logging-only sender merely for parity or start real email infrastructure; decide purpose and privacy first |
| C# style | ValidationDecorator and EndpointExtensions use ToArray rather than collection expressions; some BOMs and comments | git log identifies initial baseline/tooling history; no performance or architectural reason verified | DEFER P3; align only if touching code for justified work; no style-only churn |
| AI instructions | Original CLAUDE.md and migration/background-job/bootstrap skills absent; main has .cursorrules with outdated ASP.NET 8/C#12 and controller preference, skill index shortened | tooling history includes ef92a3b; reason for missing newer skills not proven | RECONCILE P3; RETIRE-CANDIDATE obsolete/contradictory rules; do not install tools just for parity; Minimal APIs remain current implementation |
| README | Main still describes .NET 10, Swagger, port 3300; original also .NET 10 but Scalar and port 3000 | docs lag #35; main README describes original template in first person | RECONCILE P3; clearly distinguish original and local configuration in later scoped docs change |
| Existing analyzer settings | SonarAnalyzer present on both (version updated); NU1608 suppression and warnings-as-errors present in both | not our newly added suppression; reason not established here | RECONCILE P2: assess necessity with existing evidence; never blanket remove without compatible dependencies |

Additional test gap: original TodosTests includes pagination and idempotency Facts not present on main, in addition to the 6 login validation Facts above. Main adds two observability Facts that return early when RUN_OBSERVABILITY_TESTS is not 1; an ordinary green Build therefore does not prove runtime telemetry. No claim that these eight absent Facts were deleted from a previously merged baseline.

## 4. Proposed next work (WIP=1; separate GO required)

1. Preserve verified ZIP and this delta. Do not repeat initial inventory for the same SHA/ZIP. #66/#67 remain the next authorized-by-separate-GO technical investigation: official LGTM 0.42.0 with existing audit before any split stack or custom rebuild. Current main still uses 0.29.1, and no diagnostic security success is implied here. [#66](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/issues/66), [#67](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/67) (diagnostic, never merge).
2. After #66/#67, scoped review of API/security differences; prioritize security headers, login validation, pagination/resource bounds and idempotency contract according to actual requirements. Reuse existing #16 work and its security findings before any new implementation. #36-#42 were merged into experiment, not main: observability/MVC cleanup, FluentValidation cancellation, email-enumeration tests/fix, .NET 11, PostgreSQL zlib/gosu rebuilds. Preserve evidence; no blanket merge. Existing #43 split-stack draft remains parked.
3. RETIRE before Refactor: investigate redundant no-op handlers, unnecessary MVC/Swagger registrations, obsolete Cursor rules, and custom image rebuilds (outside main). No quantified removable production LOC yet; decide requirement first. Keep native MTP and useful tests, existing CI and security evidence. Compare official replacement before introducing dependencies.
4. Address docs drift and later dependency compatibility as separately approved tasks. Review against original ZIP, not generic downstream repositories. Re-evaluate only on a changed template digest or meaningful local delta.

## 5. Complete differing-path inventory

The following lists all 65 differing paths grouped by direction. Paths are relative to repository root; the list is for reproducibility, not a separate maintenance system.

### Main-only (7)

- `.cursorrules`
- `.github/observability-e2e.compose.yml`
- `.github/workflows/codeql-analysis.yml`
- `.github/workflows/nuget-security-audit.yml`
- `.github/workflows/observability-e2e.yml`
- `global.json`
- `tests/IntegrationTests/ObservabilityIntegrationTests.cs`

### Original-only (13)

- `.claude/skills/add-background-job/SKILL.md`
- `.claude/skills/add-migration/SKILL.md`
- `.claude/skills/bootstrap/SKILL.md`
- `CLAUDE.md`
- `src/Application/Abstractions/Notifications/IEmailSender.cs`
- `src/Application/Abstractions/Pagination/PagedList.cs`
- `src/Application/Users/Login/LoginUserCommandValidator.cs`
- `src/Infrastructure/Notifications/LoggingEmailSender.cs`
- `src/Web.Api/Extensions/BearerSecuritySchemeTransformer.cs`
- `src/Web.Api/Infrastructure/IdempotencyFilter.cs`
- `src/Web.Api/Middleware/SecurityHeadersMiddleware.cs`
- `tests/Application.UnitTests/Users/LoginUserCommandValidatorTests.cs`
- `tests/IntegrationTests/Users/LoginValidationTests.cs`

### Modified (45)

Configuration and documentation (8):

- `.claude/skills/README.md`
- `.github/dependabot.yml`
- `.github/workflows/build.yml`
- `Directory.Build.props`
- `Directory.Packages.props`
- `docker-compose.dcproj`
- `docker-compose.yml`
- `README.md`

Application, Domain and Infrastructure (8):

- `src/Application/Abstractions/Behaviors/ValidationDecorator.cs`
- `src/Application/Application.csproj`
- `src/Application/Todos/Get/GetTodosQuery.cs`
- `src/Application/Todos/Get/GetTodosQueryHandler.cs`
- `src/Application/Users/Register/RegisterUserCommandHandler.cs`
- `src/Application/Users/Register/UserRegisteredDomainEventHandler.cs`
- `src/Domain/Users/UserRegisteredDomainEvent.cs`
- `src/Infrastructure/DependencyInjection.cs`

Web API (13):

- `src/Web.Api/appsettings.json`
- `src/Web.Api/DependencyInjection.cs`
- `src/Web.Api/Dockerfile`
- `src/Web.Api/Endpoints/Todos/Create.cs`
- `src/Web.Api/Endpoints/Todos/Get.cs`
- `src/Web.Api/Extensions/ApplicationBuilderExtensions.cs`
- `src/Web.Api/Extensions/EndpointExtensions.cs`
- `src/Web.Api/Extensions/MiddlewareExtensions.cs`
- `src/Web.Api/Extensions/OpenTelemetryExtensions.cs`
- `src/Web.Api/Extensions/ServiceCollectionExtensions.cs`
- `src/Web.Api/Program.cs`
- `src/Web.Api/Properties/launchSettings.json`
- `src/Web.Api/Web.Api.csproj`

Tests (16):

- `tests/Application.UnitTests/Application.UnitTests.csproj`
- `tests/Application.UnitTests/Todos/CompleteTodoCommandHandlerTests.cs`
- `tests/Application.UnitTests/Todos/CreateTodoCommandHandlerTests.cs`
- `tests/Application.UnitTests/Todos/GetTodoByIdQueryHandlerTests.cs`
- `tests/Application.UnitTests/Todos/UpdateTodoCommandHandlerTests.cs`
- `tests/Application.UnitTests/Users/LoginUserCommandHandlerTests.cs`
- `tests/Application.UnitTests/Users/RefreshTokenCommandHandlerTests.cs`
- `tests/Application.UnitTests/Users/RegisterUserCommandHandlerTests.cs`
- `tests/ArchitectureTests/ArchitectureTests.csproj`
- `tests/ArchitectureTests/GlobalUsings.cs`
- `tests/ArchitectureTests/Layers/LayerTests.cs`
- `tests/IntegrationTests/BaseIntegrationTest.cs`
- `tests/IntegrationTests/IntegrationTests.csproj`
- `tests/IntegrationTests/IntegrationTestWebAppFactory.cs`
- `tests/IntegrationTests/Todos/TodosTests.cs`
- `tests/IntegrationTests/Users/UsersTests.cs`

## 6. Maintenance and evidence limits

Update this file via ordinary reviewed PR when a new original ZIP is received or a material local decision changes the delta. Record source SHA-256, exact main SHA, observed differences, PR evidence, and disposition. Avoid duplicate ADR/checkpoint structures for the same facts. The coordination checkpoint can link to this document after merge; do not duplicate this manifest there.

This baseline is a full file comparison plus thematic source review, not a completed independent architectural/security review or commit-by-commit provenance audit. PR descriptions are historical evidence of intent, not new validation. Unknown rationale is explicitly marked. Runtime behavior, dependency closure, full original import ancestry, current security status, required checks and actual artifacts were not validated in this docs-only task. No implementation authorized by this document. No merges without PO GO.

Reuse before Build. Template first. RETIRE before Refactor. KISS.


## 6. Documentation reconciliation — 2026-12-17

**Authorship and ownership.** The original Clean Architecture template was created by **Milan Jovanović** and distributed via his [template page](https://milanjovanovic.tech/templates/clean-architecture). This independent GitHub repository is our adaptation, not Milan's official repository or a Git fork of a canonical template upstream. Our README now explicitly separates his original authorship from our changes and links back to this evidence register. Neither the ZIP nor secondary GitHub repositories establish a Git upstream history.

**Status of this comparison.** Sections 1–5 preserve the original, dated 2026-12-13 comparison unchanged, including its ZIP digest, baseline commit, 65 differing paths and proposed decisions. They are a historical snapshot, **not** a fresh 2026-12-17 re-diff. The implementation and version details in the revised README reflect the documented main baseline; later updates require fresh verification.

**Our established extensions (KEEP unless separately reviewed):**

- Target framework and SDK: .NET 11; EF Core/Npgsql remain on the compatible 10.x provider line.
- Native xUnit v3/Microsoft Testing Platform, Shouldly, TRX/Cobertura reporting, and integration/architecture tests.
- Existing build/PR checks, NuGet audit, CodeQL, Dependabot grouping and observability E2E workflow.
- Loopback-bound Grafana/OTLP ports and Grafana port 3300, avoiding broad host exposure.
- Compatible dependency updates; no claim that all packages are on major 11.

**Original-template differences requiring separate decisions (RECONCILE, not automatic imports):** built-in OpenAPI/Scalar versus current Swagger; Todo search/sort/pagination and response shape; login validation; idempotency semantics; security headers and CORS; no-op event handlers and outdated Cursor rules. Existing experimental PR #16 is research material, not approved for a blanket merge. RETIRE candidates remain proposals only.

### Observability decision after 2026-12-13

The separately authorized investigation of [issue #66](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/issues/66) and diagnostic [PR #67](https://github.com/MartinHock/Milan-jovanovic-clean-architecture/pull/67) evaluated official LGTM candidates **0.42.0** and **0.43.0**. Recorded vulnerability counts improved only from **236 HIGH** to **235 HIGH**, with **0 CRITICAL** in each candidate. Both candidates remain **NO-GO** under the existing fail-closed security policy. A passing runtime E2E result for these candidates has not been established. These findings do **not** mean the current 0.29.1 image is vulnerability-free; do not merge the diagnostic PR or weaken security gates. The split-stack experiment and custom image rebuilds remain deferred pending an independently justified decision.

### Documentation-only decision

**KEEP:** original ZIP provenance, SHA-256, path inventory, historical PR references and the distinction between verified facts and proposed dispositions. **ADAPT:** README authorship, .NET 11 accuracy, actual test/CI setup, LGTM limitations and direct link to this delta. **REJECT:** new documentation files, automatic upstream imports, additional synchronization tooling, package/code/infrastructure changes or speculative security claims within this documentation task.

Scope: `README.md` and `UPSTREAM_DELTA.md` only. No tests or container scans are implied by documentation changes. The PO must approve the PR before merge.
