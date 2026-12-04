---
name: new-backend-feature
description: Step-by-step workflow for adding a backend feature, endpoint, command, or query to the Contract Platform ASP.NET Core API using the project's feature-first MediatR CQRS layout. Use when the user asks to add or implement a new API endpoint, use case, command, query, search/lookup list, or business operation in ContractPlatform.Application / ContractPlatform.Api.
---

# New backend feature

Follow this workflow for new operations. Canonical source: `DEVELOPMENT-CONVENTIONS.md` (§17 inspect first, §23 agent workflow, §24 example). Project rules in `CLAUDE.md`, `.claude/rules/application-cqrs.md`, and `.claude/rules/persistence.md` apply throughout.

## 1. Understand the feature

Identify the business capability, required commands, queries, domain behavior, persistence changes, and HTTP endpoints. If the request is a small change **inside** an existing operation, edit that existing handler/file instead and skip the scaffolding below.

When the workspace checkout is available, read the relevant `../README.md` sections: §2 lifecycle and status machines, §6 domain model, §10 tenant isolation, §13 REST API, §17 how to add functionality, §20 known gaps (do not "fix" gaps by inventing missing systems).

## 2. Inspect the closest existing implementation

Before writing code, read the nearest existing feature end to end: controller → command/query → handler → validator → domain entity and status machine → repository / `IAppDbContext` usage → EF configuration in `ContractPlatform.Infrastructure/Persistence/Configurations.cs`. Good references for the new layout: `Features/Tenants/`, `Features/PartyTypes/`, `Features/Payments/`.

Note the reusable abstractions (`ICurrentUser`, `CurrentUserParties`, `IAuditLogger`, `IFileStorage`, `BaseResult`, access helpers such as `ContractAccess` / `ContractRequestAccess`). Do not create new abstractions first.

## 3. Choose the feature boundary

Use an existing capability folder under `ContractPlatform.Application/Features/` when one matches; create `Features/<Capability>/` only for a genuinely new business capability. Never create a folder per operation at the `Features/` level, and never move or rewrite legacy single-file features.

## 4. Design the contract first

- Response DTO in `Features/<Capability>/Dtos/`: only fields the dashboard displays or binds.
- Request: only fields the backend cannot derive (no tenant/party ids from the client, no stored Party data).
- Table list → `POST .../search` returning `BaseResult<PagedResult<T>>`; dropdown → `POST .../lookup` returning `BaseResult<LookupResult<T>>`.

## 5. Create the operation files

```text
Features/<Capability>/Commands/<Op>/<Op>Command.cs
Features/<Capability>/Commands/<Op>/<Op>CommandHandler.cs
Features/<Capability>/Commands/<Op>/<Op>CommandValidator.cs   # only if there are rules
Features/<Capability>/Queries/<Op>/<Op>Query.cs ...           # same pattern
```

Match the surrounding code: `sealed record` requests, `sealed class` handlers with primary constructors, nullable enabled, `Guid.NewGuid()` ids from the domain, `DateTime.UtcNow`.

## 6. Domain first for business rules

Search `ContractPlatform.Domain/Entities`, `DomainServices` (status machines), `Enums`, and `DomainEvents` before writing any business condition. Reuse or add an entity method that throws `DomainException(code, message)`; do not set `Status` in the handler. Add `IAuditLogger.WriteAsync` in the handler if the action should appear in the audit log.

## 7. Data access

LINQ on `IQueryable` with projection, tenant filters intact, and an N+1 review of every new/changed query (see `.claude/rules/persistence.md`). For entity or schema changes, switch to `/ef-migration`.

## 8. Thin controller

Add the action to the matching controller in `ContractPlatform.Api/Controllers/`: `[Route("api/v1/...")]`, the neighboring `[Authorize]`, `mediator.Send`, `Ok(...)`. Do not touch JWT, SSO, or authorization design.

## 9. Dashboard (only if requested)

Types in `contract-platform-dashboard-app/src/lib/api.ts` (camelCase, matching the minimal DTO); follow that repository's `CLAUDE.md`.

## 10. Verify and finish

- Run `dotnet build ContractPlatform.Api/ContractPlatform.Api.csproj` and fix errors/warnings you introduced.
- Do **not** add tests or test projects. Do not start the API or touch a database without explicit permission.
- Re-check: N+1, `Entity` vs `AggregateRoot` for any new table type, tenant isolation, no business rules in controller/validator.
- Update `../README.md` §13 (REST API) or other affected sections, and `DEVELOPMENT-CONVENTIONS.md` if a convention changed. Keep it compact.
- Summarize the files added/changed and any open questions.
