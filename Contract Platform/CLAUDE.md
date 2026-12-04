# CLAUDE.md

Contract Platform backend: ASP.NET Core 10 (`net10.0`) modular monolith with Clean Architecture folders, MediatR, FluentValidation, EF Core 10 on SQL Server. User-facing error messages are often Persian.

Canonical rules for new code: `DEVELOPMENT-CONVENTIONS.md` (read the relevant section before a non-trivial change). In the full workspace checkout, `../README.md` holds the as-built domain, API, DB, and config reference; it is not part of this repository. `Contract-Platform-Architecture.md` is a draft vision, not the running system.

## Before starting a task

- Read only the docs relevant to the task: the matching `DEVELOPMENT-CONVENTIONS.md` sections, the `.claude/rules/` file for the area (it loads when you open matching files), the workflow skill if one applies, and the workspace `../README.md` only if it exists. This repo has no `AGENTS.md`.
- Inspect the closest existing implementation before deciding anything (`DEVELOPMENT-CONVENTIONS.md` §17).
- Docs can be outdated. Check documented behavior against the code; if they disagree, follow the verified code, report the mismatch, and fix the doc when it is part of the change.
- Before editing docs, search for the same information and update that section instead of adding a duplicate (`DEVELOPMENT-CONVENTIONS.md` §22).
- If a significant architectural decision cannot be resolved from the docs and code, explain the ambiguity and ask before proceeding.

## Build and verify

```bash
dotnet build ContractPlatform.Api/ContractPlatform.Api.csproj   # builds Api, Application, Domain, Infrastructure
```

There is no test project. **Do not add tests**, test projects, test packages, or test infrastructure. Verification is the build plus reading the changed code paths; still run the build after a code change.

`dotnet run` / starting the API runs `Database.MigrateAsync()` and `DbSeeder` against the configured SQL Server. Do not start the API, run `dotnet ef database update`, or otherwise touch a database unless the user explicitly asks. `appsettings*.json` contain real secrets: never copy them into new files, docs, or output.

## Projects

`Api → Application, Infrastructure` · `Infrastructure → Application` · `Application → Domain` · `Domain →` nothing (no NuGet packages).

- **Api:** HTTP, routing, binding, existing `[Authorize]`, `mediator.Send`, HTTP result. Thin controllers, no business rules.
- **Application:** use cases (commands/queries/handlers), feature DTOs, FluentValidation for request shape only. Rules: `.claude/rules/application-cqrs.md`.
- **Domain:** invariants, state transitions, aggregates, status machines (`DomainServices/*StatusMachine`), `DomainException`, domain events. No Infrastructure dependency.
- **Infrastructure:** EF Core, repositories, file storage, external HTTP (Sepid SSO, Bale), Redis (OTP store, permission snapshot cache), MassTransit SMS publisher. No business rules. Rules: `.claude/rules/persistence.md`.

## Scope (applies to every change)

- Conventions apply to **new code**. Do not refactor, reorganize, or rewrite existing handlers, controllers, DTOs, or domain logic to match them. Legacy single-file features (`Features/Contracts/Contracts.cs`, `ContractRequests/ContractRequests.cs`, `Templates/Templates.cs`, `Parties/Parties.cs`, `Dashboard/Dashboard.cs`, `Auth/*.cs`) stay as they are; small tweaks to an existing operation go in its existing file, new operations go in new CQRS folders beside it.
- Keep the change limited to the requested feature: no unrelated cleanup, renames, package upgrades, or new architecture.
- **Authorization is permission-based only** (`DEVELOPMENT-CONVENTIONS.md` §12). Every new MediatR request needs an entry in `Application/Common/RequestPermissions.cs` (startup fails otherwise), plus the handler's record checks: view = party member or `*.ViewAll`, act = party member. No roles or admin shortcuts. Do not change the JWT, SSO or permission model itself unless explicitly requested.
- **No extra response data.** Endpoints return only what the screen uses, as a purpose-specific DTO; never entities, navigation graphs, hashes, storage paths, or other parties' tokens. Do not ask the client for values the backend can derive. (`DEVELOPMENT-CONVENTIONS.md` §6)
- **Tenant isolation is mandatory.** The chain is Tenant 1–N Party 1–N User: `Party.TenantId` is the only tenant column on the party/user side, and a user's tenant is always `User → Party → Tenant`. Business tables are filtered through their contract-side Party (`X.RequesterParty.TenantId`, `X.OwnerParty.TenantId`). Do not bypass filters (`IgnoreQueryFilters` only on existing system paths: platform-admin and user-admin handlers, login/SSO lookup, permission snapshots, seeding, background jobs), drop `ICurrentUser` checks, or put `TenantId` on business entities. Exceptions: the tenant-owned lookups `PartyType` and `PartyTypeContractRule`, and `AuditLog`, carry a required `TenantId` (details: `.claude/rules/persistence.md`).
- **Sides on Party, actors on User.** Columns naming a contract side stay Party FKs (`Requester/TargetPartyId`, `Payer/PayeePartyId`, `OwnerPartyId`, `Signature.PartyId`). Columns recording who did something are User FKs only (`CreatedByUserId`, `UploadedByUserId`, `AuthorUserId`, `SignedByUserId`); read the actor's party through the user. A user acts only for its own party (`RequireMemberOf`, `RequireActingParty`); a `*.ViewAll` holder can view other parties' records but not act for them.
- Simple > clever. Existing pattern > new abstraction. No new interfaces, base classes, generic repositories, managers, or NuGet packages without a real need.
- Keep new files small and focused, and code simple and readable (short methods, clear names, early returns). Do not split existing large files just for size. (`DEVELOPMENT-CONVENTIONS.md` §14)

## Domain rules

- Handler flow: load data → use-case checks ("which entity?") → **call a domain method** → persist → infrastructure side effects → DTO.
- Never set status in a handler (`contract.Status = ...`); call the entity method (`contract.AcceptCurrentVersion()`) and its status machine.
- Before adding a business `if`, search Domain entities, status machines, and domain services. Do not duplicate one rule across controller, handler, validator, and repository.
- "Cannot sign before finalized" is a Domain rule, not FluentValidation.

## Infrastructure

Existing infrastructure may be used and extended when a feature needs it: SQL Server/EF Core, Redis (OTP store and the `IPermissionService` snapshot cache), MassTransit/RabbitMQ (currently publishes OTP `SmsEvent` to SMSService only), local file storage via `IFileStorage`, `IAuditLogger`, Docker/compose files, GitLab CI. Do not remove, disable, or replace it.

Do not introduce new brokers, queue consumers, new Redis uses, an outbox processor, or other new infrastructure without a demonstrated requirement. Domain events are written to `OutboxMessages` on save and **nothing consumes them**; do not assume a raised event is handled.

## Data access (summary; details in `.claude/rules/persistence.md`)

LINQ on `IQueryable` with filtering/paging/projection in SQL; no raw SQL unless LINQ cannot express it. Every new or changed query gets an N+1 review. Guid table types inherit `Entity`; only consistency boundaries inherit `AggregateRoot`.

## After a change

- **Dead code:** only within a refactor the user explicitly requested. Then search the whole workspace (including the dashboard if present) and delete now-unused types, handlers, DTOs, endpoints, DI registrations, mappings, and usings. Do not delete code in normal feature work just because it looks unused.
- **Docs:** if a business rule, architecture, workflow, API, or convention changed, update the matching README (`../README.md` in the workspace) and/or `DEVELOPMENT-CONVENTIONS.md`, and drop obsolete text. READMEs are compact agent context (rules, constraints, pitfalls), not a file dump. Skip docs for insignificant internal changes.

## Workflows

- New feature / endpoint / operation: `/new-backend-feature`.
- Entity, mapping, or schema change: `/ef-migration`.
