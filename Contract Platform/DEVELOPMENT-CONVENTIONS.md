# Development Architecture & Coding Conventions

Use this document as the architectural and coding convention for all **new development** in this project.

The canonical copy lives in the backend repository. The workspace `README.md` summarizes how these rules relate to the **current** implementation.

## CRITICAL SCOPE RULES

These rules are extremely important:

1. **DO NOT refactor existing code.**
2. **DO NOT reorganize existing features or files** just to match these conventions.
3. **DO NOT rewrite existing handlers, controllers, services, DTOs, or domain logic** unless the requested feature explicitly requires changing them.
4. These conventions apply primarily to **new code/features**.
5. If a new feature needs to interact with existing code, use the existing code as it is rather than refactoring it to fit the new convention.
6. **Authorization is permission-based (§12).** Every new request gets a `RequestPermissions` entry and the matching record checks.
7. Do not add roles or role-like shortcuts.
8. Do not modify the authentication/authorization architecture (JWT, SSO, the permission model) unless explicitly requested.
9. **DO NOT add tests.** This project does not require test implementation.
10. Keep changes focused on the requested feature.
11. Do not perform unrelated cleanup or architectural refactoring.

The goal is to establish a clean architecture for **future development**, without destabilizing the existing implementation.

---

# 1. FEATURE-FIRST ORGANIZATION

Every NEW business feature must have its own folder under:

```text
ContractPlatform.Application/Features/
```

A "feature" means a **business capability**, not an individual command or query.

For example:

```text
Features/
├── ContractDrafts/
├── ContractRequests/
├── Contracts/
├── ContractSigning/
├── Templates/
├── Parties/
└── Dashboard/
```

Do NOT interpret every operation as a feature.

For example, this is NOT preferred:

```text
Features/
├── CreateContract/
├── UpdateContract/
├── DeleteContract/
└── GetContract/
```

Instead:

```text
Features/
└── Contracts/
    ├── Commands/
    └── Queries/
```

Commands and queries belong inside the business feature they operate on.

Use existing business terminology when deciding the feature name.

Existing features currently live as a **single file per capability** (for example `Features/Contracts/Contracts.cs`). Leave those files alone. The folder structure above is for **new** features and **new** operations added as new files.

---

# 2. STANDARD FEATURE STRUCTURE

For new features, use this structure:

```text
Features/
└── FeatureName/
    ├── Dtos/
    │
    ├── Commands/
    │   ├── CreateSomething/
    │   │   ├── CreateSomethingCommand.cs
    │   │   ├── CreateSomethingCommandHandler.cs
    │   │   └── CreateSomethingCommandValidator.cs
    │   │
    │   └── UpdateSomething/
    │       ├── UpdateSomethingCommand.cs
    │       ├── UpdateSomethingCommandHandler.cs
    │       └── UpdateSomethingCommandValidator.cs
    │
    └── Queries/
        ├── GetSomething/
        │   ├── GetSomethingQuery.cs
        │   ├── GetSomethingQueryHandler.cs
        │   └── GetSomethingQueryValidator.cs
        │
        └── GetSomethings/
            ├── GetSomethingsQuery.cs
            ├── GetSomethingsQueryHandler.cs
            └── GetSomethingsQueryValidator.cs
```

The exact operations depend on the feature.

Do not create unnecessary files.

For example, if a query genuinely has no validation rules, a validator file is not required.

---

# 3. CQRS

All NEW application features must follow CQRS.

For this project, CQRS means:

* Commands modify application state.
* Queries read application state.
* Commands and queries are separate.
* MediatR is used for dispatching.
* Each command/query has its own request type.
* Each command/query has its own handler.

This is **application-level CQRS**.

Do NOT interpret CQRS as requiring:

* Separate databases
* Separate services
* Event sourcing
* Separate read models
* Command buses
* Query buses
* Distributed CQRS infrastructure

unless explicitly requested in the future.

The goal is simply:

```text
Command → change state

Query → read state
```

---

# 4. COMMAND STRUCTURE

Every new command should normally have:

```text
CreateSomething/
├── CreateSomethingCommand.cs
├── CreateSomethingCommandHandler.cs
└── CreateSomethingCommandValidator.cs
```

The command implements:

```csharp
IRequest<TResponse>
```

The handler implements:

```csharp
IRequestHandler<TRequest, TResponse>
```

The request and handler MUST be separate files.

Do not put multiple command/handler types into one file.

Example:

```csharp
public sealed record CreateContractDraftCommand(
    Guid TemplateId,
    Guid RequesterPartyId,
    string Notes
) : IRequest<ContractDraftDto>;
```

And separately:

```csharp
public sealed class CreateContractDraftCommandHandler
    : IRequestHandler<CreateContractDraftCommand, ContractDraftDto>
{
    // use case orchestration
}
```

Use the project's existing response/result conventions (`BaseResult<T>` for list search/lookup envelopes, `PagedResult<T>` / `LookupResult<T>` inside `result`, feature DTOs, thrown `DomainException` / `NotFoundException` / `ForbiddenException`).

Do not introduce another competing generic result wrapper. Prefer `BaseResult.Ok(payload)` for new search/lookup (and similar) endpoints; keep throwing typed exceptions for domain/HTTP failures.

---

# 5. QUERY STRUCTURE

Every new query should normally have:

```text
GetSomething/
├── GetSomethingQuery.cs
├── GetSomethingQueryHandler.cs
└── GetSomethingQueryValidator.cs
```

The query implements:

```csharp
IRequest<TResponse>
```

The handler implements:

```csharp
IRequestHandler<TRequest, TResponse>
```

Queries must not modify domain state.

Prefer **LINQ** on `IQueryable` / `IAppDbContext` so EF Core translates the query to SQL.

- Compose `Where`, `Select`, `OrderBy`, `Any`, `Count`, paging (`Skip`/`Take`), and DTO projections on `IQueryable`.
- Keep filters, joins, and paging in the database. Do not `ToList` (or load a full graph) and then filter in memory when the same predicate can run in SQL.
- Prefer projecting to a DTO (`Select`) over loading full entities and mapping afterward, when the handler only needs a subset of columns.
- Do not use raw SQL (`FromSqlRaw`, `ExecuteSqlRaw`, interpolated SQL) unless LINQ cannot express the query.
- Reuse existing `IAppDbContext` sets and repository methods. Do not bypass tenant query filters.

**Performance Rule — N+1 Queries:**
Every new or modified database query must be reviewed for N+1 query issues. Database access must not be performed repeatedly inside entity iteration when it can be replaced with a set-based query, projection, join, Include/ThenInclude, or another efficient query strategy.

Before adding or changing a query, trace the full path to SQL: `foreach`, `for`, `Select`, `SelectMany`, repository calls, and navigation access. Lazy-loading proxies are not enabled; extra queries per loaded row still count as N+1.

Keep query handlers straightforward and readable.

---

# 6. DTO CONVENTION

Feature-specific DTOs belong inside the feature:

```text
Features/
└── ContractDrafts/
    └── Dtos/
        ├── ContractDraftDto.cs
        └── ContractDraftDetailsDto.cs
```

Avoid creating a global:

```text
Application/Dtos/
```

for feature-specific DTOs.

Do not create DTOs unnecessarily.

If the command itself is a suitable application request model, do not create a duplicate request DTO containing exactly the same properties.

For example, avoid unnecessary duplication:

```text
CreateContractDraftRequestDto
CreateContractDraftCommand
```

if both represent exactly the same application input.

Use separate DTOs when they provide a real architectural or API boundary.

## Minimal API contracts

Frontend APIs must return **only the data the frontend actually needs**. Avoid sending redundant or derivable data. If a value can be reliably derived, calculated, or retrieved by the backend from existing data or context (authenticated user, route id, stored Party fields, aggregate state), the frontend must **not** be responsible for providing it.

In short:

- Return the minimum necessary data to the frontend.
- Never return entities or navigation graphs directly; project to a purpose-specific DTO.
- Never return internal or sensitive fields: password/OTP hashes, storage paths, other parties' tokens or wallet ids, internal flags the screen does not use.
- Do not ask the frontend for information that the backend can derive or obtain itself.
- Prefer backend-side derivation over trusting client-provided values.
- Keep API contracts minimal and purpose-specific.

Examples:

```text
Do not: POST body includes tenantId, partyId, or a wallet token the Party row already stores.
Do:     take tenant and acting party from ICurrentUser; load Party.BaleWalletId in the handler.

Do not: return every navigation property, duplicated labels, or flags the UI can already infer from status.
Do:     return the fields that screen actually binds or displays.
```

This applies to **new** endpoints and to fields added or changed on an existing operation. Do not slim unrelated existing DTOs just to match this rule.

---

# 7. FLUENTVALIDATION

Use FluentValidation for application/request validation.

Each command or query that requires validation should have its own validator file:

```text
CreateContractDraftCommandValidator.cs
```

Example:

```csharp
public sealed class CreateContractDraftCommandValidator
    : AbstractValidator<CreateContractDraftCommand>
{
    public CreateContractDraftCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty();

        RuleFor(x => x.Notes)
            .MaximumLength(1000);
    }
}
```

Use the existing:

```text
ValidationBehavior<,>
```

pipeline.

Do not introduce another validation mechanism.

---

# 8. VALIDATION vs DOMAIN RULES

This distinction is mandatory.

## Application validation

FluentValidation handles things such as:

* Required values
* String length
* Format
* Range
* Basic request constraints
* DTO/request shape

Example:

```text
TemplateId must not be empty.
Notes must not exceed 1000 characters.
```

## Domain rules

Business invariants belong in the Domain.

Examples:

```text
A contract cannot be signed before it is finalized.

A contract cannot transition from Negotiation directly to Active.

Only a valid contract party can sign.

A contract cannot become Active until required signatures exist.
```

These rules must NOT be moved into FluentValidation simply because doing so appears easier.

---

# 9. DOMAIN OWNS BUSINESS RULES

Business rules and invariants MUST live in:

```text
ContractPlatform.Domain/
```

Prefer domain entities, aggregate roots, domain services, status machines, domain exceptions, and domain events where appropriate.

For example:

Prefer:

```csharp
contract.AcceptCurrentVersion();
```

where the Domain determines whether the transition is valid.

Do NOT do this in a handler:

```csharp
if (contract.Status == ContractStatus.Negotiation)
{
    contract.Status = ContractStatus.Final;
}
```

The Application layer should ask the Domain to perform the business operation.

The Domain decides whether that operation is valid.

---

# 10. LAYER RESPONSIBILITIES

Maintain the following boundaries for NEW code.

## API

Responsible for:

* HTTP
* Routing
* Model binding
* HTTP response handling
* Calling MediatR
* Authentication attributes when required by existing infrastructure

Controllers should remain thin.

Do not put business rules in controllers.

Keep request and response bodies minimal and purpose-specific. Do not bind fields the handler can derive from the current user, route values, or stored data.

---

## Application

Responsible for:

* Use cases
* Commands
* Queries
* Handlers
* DTOs
* Application validation
* Use-case orchestration
* Application-level coordination

Handlers should orchestrate rather than implement complex business rules.

Load and derive values in the handler (or Domain) instead of trusting extra client-provided copies of the same fact. Project query DTOs to the fields the frontend actually uses.

---

## Domain

Responsible for:

* Business rules
* Business invariants
* Aggregate behavior
* State transitions
* Domain exceptions
* Domain events
* Domain services where genuinely necessary

The Domain must not depend on Infrastructure.

---

## Infrastructure

Responsible for:

* EF Core
* SQL Server
* Repository implementations
* External service implementations
* File storage
* Persistence
* Infrastructure-specific concerns

Do not move business rules into Infrastructure.

---

# 11. HANDLER RESPONSIBILITY

A command handler should generally be easy to follow:

```text
Receive request
    ↓
Load required data
    ↓
Perform application-level checks required by the use case
    ↓
Call domain behavior
    ↓
Persist changes
    ↓
Perform required infrastructure/application operations
    ↓
Return response
```

A handler should NOT become a second Domain layer.

If a condition determines whether an operation is valid according to business rules, check whether it belongs in the Domain.

Example:

```text
Application:
"Which contract does this user want to operate on?"

Domain:
"Is this contract allowed to be signed?"
```

---

# 12. AUTHENTICATION AND AUTHORIZATION

Authorization is **permission-based only** (migrated 2026-10-18). There are no roles. Follow these rules for every new operation; do not add role-like shortcuts (a "kind of user" flag, a type-name check, a bypass for admins).

## Model

* **Catalog:** `Domain/PermissionCatalog.cs` is the source of truth: stable `Module.Action` codes, Persian name, module, scope. `System` codes belong to platform (party-less) users; `Tenant` codes to tenant users and act inside their own tenant. Never rename a code; add one. `DbSeeder` syncs the `Permissions` table. A migration that seeds codes freezes literal values.
* **Grants:** `UserPermissions` (`GrantedByUserId`, `CreatedAt`). `User.ReplacePermissions` refuses a System code on a tenant user and the reverse.
* **Presets:** `Domain/PermissionBundles.cs` (`PlatformAdmin`, `TenantAdmin`, `PartyUser`) are starting points only. SSO sign-up grants `PartyUser`. The seeder keeps every platform user holding all System codes (bootstrap and recovery).

## Runtime

* **The JWT is identity only** (`sub`, `jti`, `iat`, email, name, `tenant_id`, `party_id`, `party_code`, `tenant_code`). It never carries permissions.
* `CurrentUserMiddleware` loads the user's snapshot through `IPermissionService.GetCachedAsync` (Redis, falling back to the database on a miss or a Redis failure, never failing open). An inactive user, party or tenant, or a token whose tenant or party no longer match, gets 401. The codes land on `ICurrentUser.Permissions` / `ICurrentUser.Has(code)`.
* **After committing** a change to a user's permissions or active state, or a tenant's active state, call `IPermissionService.InvalidateAsync`. The next request sees it.

## Enforcement (two layers, both required)

1. **Operation:** every MediatR request has an entry in `Application/Common/RequestPermissions.cs`: `Anonymous`, `System` (webhook and poller), `Authenticated`, `All(...)` or `Any(...)`. `PermissionBehavior`, the outermost behavior, enforces it for every sender. A missing or stale entry, or an unknown code, stops startup. **Add the entry with every new request.**
2. **Record:** the handler checks the record.
   * **Viewing:** membership of a side, or the matching `*.ViewAll`, through `user.EnsureCanView(...)`, `ContractRequestAccess.EnsureCanView` or `ContractAccess.EnsureCanView`. A non-party needs `Contracts.ViewContent` for contract text.
   * **Acting:** membership of the side concerned (`RequireMemberOf`, `EnsureMemberOfAny`, `RequireActingPartyOn`). `ViewAll` never lets anyone act.
   * **Contract-request content editor:** `ContractRequestAccess.EnsureEditor`. `ManageContent` applies when the requester manages the contract, `Review` otherwise.
   * **Templates:** `TemplateAccess`. An Organization template belongs to its owner party. A Global one is visible tenant-wide and managed by owner-party users holding `Templates.ManageGlobal`.
   * **Admin operations:** `user.EnsureTenantScope(tenantId, System…)` gives a System holder any tenant and everyone else only their own.
* Capability DTOs (`ContractRequestAccess.Capabilities`, `ContractAccess.CanEditBody`) mirror these checks for the UI and are never the check itself.
* ASP.NET has a fallback policy: an endpoint without `[Authorize]`/`[AllowAnonymous]` still requires a signed-in user. Mark public endpoints `[AllowAnonymous]` / `.AllowAnonymous()` explicitly. The Bale webhook refuses every call when `Bale:WebhookSecret` is not configured, except in Development.

## Delegation (`Features/Users/UserAdministration.cs`)

Creating users (`CreateUserCommand`, `CreatePartyCommand`) and changing permissions (`UpdateUserPermissionsCommand`) send the **complete** code list. It is required: an omitted list is a validation error, not "no permissions".

* Every code must be a Tenant catalog code. An unknown code fails the whole operation.
* The actor's permissions are read **from the database**, never the cache or the request. The actor may add or remove only codes it holds (`System.Users.Manage` may grant any Tenant code). Codes it may not manage stay unchanged on the target. One ungrantable add rejects everything.
* No changing your own permissions or status. Profile edits and (de)activation of a user who holds codes the actor lacks are refused.
* Permission updates carry `ExpectedVersion` (`Users.PermissionsVersion`, an EF concurrency token): a mismatch or a concurrent save returns 409.
* The user, party, grants and an `AuditLog` row (`UserCreated` / `UserUpdated` / `UserStatusChanged` / `UserPermissionsChanged`, in the target's tenant) are saved together.
* `GET permissions/catalog` lists only the codes the caller may grant, plus the presets reduced to those codes. `GET auth/me/permissions` returns the caller's codes, the dashboard menu built from them (`Features/Permissions/NavigationMenu.cs`: each item lists the codes it needs, any of) and `homeHref`. The login response carries no permissions. Both endpoints are for UI visibility only. Add a menu item there when a new screen is added.

## Platform admin

The seeded platform user ("superadmin", party-less, no tenant) holds every `System.*` code. Tenant query filters hide everything from it, so its cross-tenant reads follow the admin pattern: `IgnoreQueryFilters()` plus an explicit, optional `TenantId` (admin contract requests, `admin/contracts` with `System.Contracts.View`). Its writes name the tenant in the route and pass `EnsureTenantScope` (users with `System.Users.Manage`; `POST admin/tenants/{tenantId}/parties` with `System.Parties.Manage`). Audit rows go to the target's tenant, never the caller's empty one.

## Auth endpoints

* Login and SSO refuse an inactive user, party or tenant. `SsoLoginHandler` loads the Sepid tenant tracked, so a first sign-up's token carries `tenant_code`.
* `SsoComplete` sets the password only while `User.PasswordSetupPending` (set at SSO sign-up). Afterwards a password change needs reauthentication; no such endpoint exists yet.
* Idempotency keys (`/approve`, `/sign`) are scoped per user.

---

# 13. TENANT / DATA ISOLATION

New features MUST NOT weaken tenant/data isolation. Permissions (§12) decide what a user may do; tenant filters and party checks decide on which records.

When adding a query or command that accesses tenant-owned data:

* Inspect how the existing feature applies tenant filtering.
* Preserve the existing behavior.
* Follow the existing repository/query pattern.
* Do not remove or bypass existing tenant restrictions.

The tenant chain is Tenant 1–N Party 1–N User; only `Party` carries the tenant, and contract-side Party FKs carry it to business tables. Actor columns are User FKs only (see `.claude/rules/persistence.md`).

`PartyType` and `PartyTypeContractRule` are tenant-owned lookups with their own required `TenantId`. Platform admins (`System.PartyTypes.*`, `System.ContractRules.*`) manage them for a tenant chosen in the route; see `.claude/rules/persistence.md` ("Tenant filters") for the filter, the explicit-tenant paths, and default provisioning.

Do not redesign tenant authorization as part of a normal feature implementation.

---

# 14. SIMPLE CODE PRINCIPLE

The project favors:

```text
Simple > clever
Explicit > implicit
Readable > abstract
Existing pattern > new pattern
Minimal abstraction > premature abstraction
```

Do NOT introduce unnecessary:

* Interfaces
* Base classes
* Generic services
* Factories
* Wrappers
* Managers
* Providers
* Generic repositories
* New frameworks
* New NuGet packages

unless there is a real requirement.

Before introducing an abstraction, ask:

> Does this solve an actual problem in the current feature?

If not, keep the code simple.

## Small files, simple code

* Keep new files small and focused: one request, handler, validator, or DTO group per file. When a new file grows large, split it by responsibility (for example a private mapping or query helper next to the handler), not by adding layers.
* Write straightforward code: short methods, clear names, early returns, no clever LINQ chains or generic tricks when a plain version is readable.
* This applies to **new** code. Do not split or rewrite existing large files (such as `Contracts.cs`) just to make them smaller.

---

# 15. DO NOT DUPLICATE BUSINESS RULES

Before adding a business condition to a handler:

1. Search the Domain.
2. Check the aggregate.
3. Check the domain service.
4. Check the status machine.
5. Check existing domain methods.

If the rule already exists in Domain, use the existing domain behavior.

Do not duplicate the same rule in:

* Controller
* Handler
* Validator
* Repository
* Infrastructure service

The Domain should be the source of truth for business invariants.

---

# 16. EXISTING CODE MUST BE PRESERVED

When implementing a NEW feature:

* Reuse existing abstractions where appropriate.
* Reuse existing repositories where appropriate.
* Reuse existing infrastructure.
* Follow existing API conventions.
* Follow existing persistence conventions.

But:

**DO NOT refactor existing code simply to make it match these conventions.**

For example, if an existing feature currently looks like:

```text
Features/
└── OldFeature/
    └── SomeLargeFile.cs
```

leave it alone unless the requested task specifically requires modifying it.

Do not convert all existing features to the new structure.

These conventions are primarily for **new code**.

---

# 17. INSPECT EXISTING PATTERNS FIRST

Before implementing a new feature:

1. Identify the closest existing feature.
2. Inspect its controller.
3. Inspect its handler.
4. Inspect its domain behavior.
5. Inspect its repository.
6. Inspect its validation.
7. Inspect its persistence configuration.
8. Identify reusable existing abstractions.
9. Follow the established implementation style where it does not conflict with these new conventions.

The goal is consistency without unnecessary refactoring.

---

# 18. MINIMAL CHANGE PRINCIPLE

For every requested feature:

Only modify:

* Files required for the feature.
* Files required to integrate the feature.
* Files required to preserve correctness.
* README.md when documentation becomes inaccurate.

Do NOT use the feature request as an opportunity to:

* Refactor unrelated code.
* Rename unrelated files.
* Reorganize unrelated folders.
* Change authentication.
* Change authorization.
* Introduce a new architecture.
* Add tests.
* Upgrade packages without a requirement.

---

# 19. DATABASE CHANGES

When a new feature requires database changes:

Follow the existing EF Core approach.

Use:

* Existing DbContext
* Existing entity configuration style
* Existing migration mechanism
* Existing repository patterns
* LINQ on `IQueryable` for reads and filtered loads (see §5)

Do not introduce a new database architecture.

Do not change database ownership.

Do not refactor unrelated entities.

Only add the database changes required by the feature.

## Entity vs AggregateRoot

**Every** table-backed type, Infrastructure ones included, inherits `Entity`, `Entity<int>` or `AggregateRoot`. There are no exceptions:

* `Entity` (= `Entity<Guid>`) is the default.
* `Entity<int>` only for the int-identity lookups `PartyType`, `PartyTypeContractRule` (tenant-owned per §13) and `Permission`. Their ids are `ValueGeneratedOnAdd`; unsaved rows (Id 0) are equal only to themselves.
* Inherit `AggregateRoot` when they are a **consistency boundary**: they own a child graph and/or raise domain events. Decide from domain/business responsibility, not from “this is the main table”.
* Child entities and junction rows that happen to have their own table are **not** AggregateRoots. Junctions (`UserPermission`, `ContractTemplatePartyType`) have a surrogate Guid `Id` and a unique index on their pair; never a composite PK.
* Infrastructure types (`OutboxMessage`, `IdempotencyRecord`) inherit `Entity` and are created through their static factories.
* Only table-backed types inherit `Entity`. Domain events, DTOs, records such as `TemplateFieldDraft`, and value objects do not.
* The base owns `Id`, `CreatedAt`, `UpdatedAt` (and equality by `Id`). Subclasses never redeclare them; factories set `CreatedAt = DateTime.UtcNow` and, for Guid ids, `Id = Guid.NewGuid()`. Guid ids are `ValueGenerated.Never` by the `OnModelCreating` loop. Lifecycle timestamps with their own meaning (`PaidAt`, `SignedAt`, `PublishedAt`, `OccurredAt`, …) are separate properties.
* After changing a base type, run `dotnet ef migrations has-pending-model-changes`: an `Entity` ↔ `AggregateRoot` switch must report no change.

Before changing inheritance, inspect current base types, EF configurations, navigations, query filters, and `OnModelCreating`. `DomainEvents` is ignored for every `AggregateRoot` by convention. A wrong change will break persistence.

Current AggregateRoots: `Contract`, `ContractRequest`, `ContractPayment`, `ContractTemplate`.

---

# 20. DOMAIN EVENTS

Use the existing Domain Event mechanism when a new business operation genuinely requires a domain event.

Do not introduce RabbitMQ, MassTransit, event buses, or other messaging infrastructure as part of a normal feature unless explicitly requested.

Remember:

```text
Current architecture:
Domain Event
    ↓
OutboxMessages
```

There is currently no active Outbox processor/message broker architecture.

Do not assume that publishing a domain event means it is consumed asynchronously.

---

# 21. TESTS

Tests are currently OUT OF SCOPE.

Do NOT:

* Create test projects.
* Create unit tests.
* Create integration tests.
* Create E2E tests.
* Add test dependencies.

Focus on implementation and documentation only.

---

# 22. README MAINTENANCE

READMEs are **compact agent context**, not a copy of the repository and not a long tutorial.

Before changing code, read the related README(s), extract existing rules, and note contradictions with the current implementation.

After a change, update the matching README when any of these is true:

* A business rule was added or changed
* An architecture or design rule changed
* A feature workflow changed
* A constraint or convention was added
* The README no longer matches the code
* The README has obsolete or redundant text
* The same fact can be written shorter and more precise (lower agent token use)

Record:

* Business rules, architecture rules, constraints
* Naming/implementation conventions
* Performance rules (including N+1)
* Aggregate/domain rules
* Important workflows and known pitfalls
* Rules that must not be violated

Do **not** document obvious code, repeat file trees, or copy implementation details the agent can read from source.

Do NOT update README.md for insignificant internal changes that do not affect documented architecture or development workflow.

After every refactor, search the whole workspace for remaining references, then delete unused methods, types, DTOs, commands/queries/handlers, services, interfaces, mappings, extensions, helpers, constants, enums, configuration, DI registrations, API endpoints, frontend components, and usings. Do not keep dead or legacy code “just in case”.

---

# 23. AI AGENT DEVELOPMENT WORKFLOW

When implementing a new feature, an AI agent should follow this process.

### Step 1 — Understand the feature

Identify:

* Business capability
* Required commands
* Required queries
* Required domain behavior
* Required persistence
* Required API endpoint(s)

### Step 2 — Inspect existing code

Find the closest existing implementation.

Do not immediately create new abstractions.

### Step 3 — Identify the feature boundary

Create/use:

```text
Application/Features/<FeatureName>/
```

### Step 4 — Design the Application layer

Separate:

```text
Commands/
Queries/
Dtos/
```

Design the HTTP/DTO contract first: only fields the UI needs on the way out; only fields the backend cannot derive on the way in.

### Step 5 — Create commands/queries

Each operation gets:

```text
Request
Handler
Validator (when applicable)
```

in separate files.

### Step 6 — Check the Domain

Before implementing business conditions, inspect:

```text
Domain/Entities
Domain/DomainServices
Domain/Enums
Domain/DomainEvents
```

Use or extend Domain behavior when necessary.

### Step 7 — Implement Infrastructure only when necessary

Use existing:

```text
Repositories
DbContext
External services
Storage
```

patterns.

### Step 8 — Keep controllers thin

The controller should primarily:

```text
HTTP request
    ↓
MediatR
    ↓
Response
```

### Step 9 — Preserve existing behavior

Do not refactor unrelated code.

### Step 10 — Review N+1, aggregates, dead code, README

* New/changed queries: N+1 review (full path to SQL).
* New/changed table types: `Entity` / `AggregateRoot` as in §19.
* After the change: delete unused code if the workspace has no remaining references.
* If business rules, architecture, workflow, or conventions changed, update the matching README and drop obsolete/redundant text.

---

# 24. EXAMPLE OF THE PREFERRED ARCHITECTURE

For a new `ContractDrafts` feature:

```text
ContractPlatform.Application/
└── Features/
    └── ContractDrafts/
        ├── Dtos/
        │   ├── ContractDraftDto.cs
        │   └── ContractDraftDetailsDto.cs
        │
        ├── Commands/
        │   ├── CreateContractDraft/
        │   │   ├── CreateContractDraftCommand.cs
        │   │   ├── CreateContractDraftCommandHandler.cs
        │   │   └── CreateContractDraftCommandValidator.cs
        │   │
        │   └── UpdateContractDraft/
        │       ├── UpdateContractDraftCommand.cs
        │       ├── UpdateContractDraftCommandHandler.cs
        │       └── UpdateContractDraftCommandValidator.cs
        │
        └── Queries/
            ├── GetContractDraft/
            │   ├── GetContractDraftQuery.cs
            │   ├── GetContractDraftQueryHandler.cs
            │   └── GetContractDraftQueryValidator.cs
            │
            └── GetContractDrafts/
                ├── GetContractDraftsQuery.cs
                ├── GetContractDraftsQueryHandler.cs
                └── GetContractDraftsQueryValidator.cs
```

The flow should be:

```text
HTTP
 ↓
Controller
 ↓
MediatR
 ↓
Command / Query
 ↓
Handler
 ↓
Domain / Repository
 ↓
Infrastructure
 ↓
Database
```

For a command:

```text
Controller
    ↓
CreateContractDraftCommand
    ↓
CreateContractDraftCommandValidator
    ↓
CreateContractDraftCommandHandler
    ↓
Domain behavior
    ↓
Repository
    ↓
SaveChangesAsync()
```

For a query:

```text
Controller
    ↓
GetContractDraftQuery
    ↓
GetContractDraftQueryValidator
    ↓
GetContractDraftQueryHandler
    ↓
Repository / EF Core
    ↓
DTO
    ↓
Controller
```

---

# 25. FINAL RULES

For all NEW development, remember:

1. **Feature-first organization.**
2. A feature is a business capability, not an individual operation.
3. Every new feature belongs under `Application/Features`.
4. Commands and queries are separated.
5. CQRS is mandatory for new application features.
6. Use MediatR.
7. Request and handler are separate files.
8. Validators are separate files when validation is applicable.
9. Use FluentValidation for application/request validation.
10. Business rules belong in Domain.
11. Do not duplicate Domain rules in handlers or validators.
12. Controllers remain thin.
13. Handlers orchestrate use cases.
14. Infrastructure handles technical concerns.
15. Keep code simple and readable.
16. Avoid premature abstractions.
17. Reuse existing patterns before introducing new ones.
18. **Do not refactor existing code just to apply these conventions.**
19. **Every new request gets a `RequestPermissions` entry and record-level checks (§12); no roles.**
20. **Do not add tests.**
21. Preserve existing tenant/data isolation behavior.
22. Do not introduce RabbitMQ/MassTransit/event infrastructure unless explicitly requested.
23. Make the smallest reasonable change for each feature.
24. Update README.md when an architectural or developer-facing change makes it necessary. Keep it compact agent context.
25. Query EF Core with LINQ on `IQueryable` as far as possible; keep work in SQL; raw SQL only when LINQ cannot express the query.
26. **Minimal API contracts:** return only what the frontend needs; do not ask the client for values the backend can derive; prefer backend-side derivation over trusting client-provided fields.
27. **N+1:** every new or modified database query must be reviewed; no per-row database access inside entity iteration when a set-based query, projection, join, or Include/ThenInclude can replace it.
28. **Entity / AggregateRoot:** Guid table types inherit `Entity`; consistency boundaries inherit `AggregateRoot` by domain responsibility; children and `int` PK lookups do not.
29. After refactoring, delete unused code once the workspace has no remaining references.

The purpose of these conventions is not to make the codebase more complicated.

The purpose is to make NEW code:

```text
Predictable
Simple
Feature-oriented
CQRS-based
Domain-driven
Easy for developers to understand
Easy for AI agents to navigate
```
