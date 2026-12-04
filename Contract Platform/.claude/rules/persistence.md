---
paths:
  - "**/ContractPlatform.Application/**/*.cs"
  - "**/ContractPlatform.Infrastructure/**/*.cs"
  - "**/ContractPlatform.Domain/Entities/**/*.cs"
  - "**/ContractPlatform.Domain/Common/**/*.cs"
---

# Persistence and data access

Canonical: `DEVELOPMENT-CONVENTIONS.md` §5, §13, §19, §20.

## Querying

- Prefer composable LINQ on `IQueryable` / `IAppDbContext`: `Where`, `Select`, `OrderBy`, `Any`, `Count`, `Skip`/`Take`, and DTO `Select` projections run in SQL.
- Do not `ToList` (or load a full graph) and then filter in memory when the predicate can run in the database. Project to a DTO when the handler needs only some columns.
- No raw SQL (`FromSqlRaw`, `ExecuteSqlRaw`, interpolated SQL) unless LINQ cannot express the query.
- Reuse existing `IAppDbContext` sets, repositories, `IAuditLogger`, and `IFileStorage`. No generic repositories.

## Tenant filters

Global query filters isolate tenants via `Party.TenantId` (`ContractPlatformDbContext`). The chain is Tenant 1–N Party 1–N User; `User` has no `TenantId` and is filtered on `x.Party.TenantId`, so a party-less platform user is reachable only with `IgnoreQueryFilters()`. Business tables are filtered through their contract-side Party (`x.RequesterParty.TenantId`, `x.Template.OwnerParty.TenantId`, …). Do not bypass or weaken them to simplify a query. `IgnoreQueryFilters()` appears only on deliberate system paths: platform-admin handlers (`System.*` permissions), user-admin handlers (with `EnsureTenantScope`), login/SSO user lookup, the permission snapshot (`PermissionService`), seeding, and background work with no current user (`BaleUpdatePoller`). Do not add it to tenant-facing queries; follow the neighboring feature's pattern.

Tenant-owned lookups: `PartyType` and `PartyTypeContractRule` have their own required `TenantId` and are filtered on `TenantId == CurrentTenantId`.
- Tenant users rely on the filter. Paths without the tenant in `ICurrentUser` pass it explicitly: platform-admin routes `admin/tenants/{tenantId}/party-types|party-type-contract-rules`, user create/update (the user's tenant), and SSO sign-up (the Sepid tenant). They query through `PartyTypeResolver.OfTenant(db, tenantId)` or `IgnoreQueryFilters().Where(x => x.TenantId == tenantId)`.
- Codes are unique per tenant (`TenantId, Code`) and never change; types are deactivated, not deleted. Business logic keys on `PartyTypeCodes`, not ids.
- A rule's composite FKs `(TenantId, From/ToPartyTypeId) → PartyTypes(TenantId, Id)` stop it from referencing another tenant's type. `Party.PartyTypeId`, `ContractTemplate`, and `ContractTemplatePartyType` have no composite FK, so for them the filtered resolver is the only guard.

Actor columns: who did something is stored as a User FK only (`ContractVersion.CreatedByUserId`, `ContractRequestAttachment.UploadedByUserId`, `ContractRequestComment.AuthorUserId`, `Contract/ContractPayment/ContractTemplate.CreatedByUserId`). Do not add a PartyId copy; project the actor's party through the user (`v.CreatedByUser.PartyId`). Contract sides (`Requester/TargetPartyId`, `Payer/PayeePartyId`, `OwnerPartyId`, `Signature.PartyId`) stay Party FKs.

Permissions: `Permissions` rows mirror `Domain/PermissionCatalog.cs`. `DbSeeder` inserts missing codes and updates names, never deletes. Codes are stored as written and compared case-insensitively. `UserPermissions.GrantedByUserId` → `Users` (`NoAction`; null for seeded, migrated and self-sign-up rows). `User.ReplacePermissions` changes only the differing rows and bumps `Users.PermissionsVersion`, as `Activate`/`Deactivate` do. `PermissionsVersion` is the model's only concurrency token (permission edits send it back as `ExpectedVersion`). A party-less user is a platform user, with no DB constraint: `User` refuses System codes on tenant users and the reverse. A migration that seeds data freezes literal values instead of reading the catalog.
- A rule owns the contract type (one per From/To pair). `ContractRequest.PartyTypeContractRuleId` is a required FK to it; `ContractRequest.ContractType` is unmapped and reads the loaded rule, so LINQ must use `r.PartyTypeContractRule.ContractType`. A rule used by any request cannot be deleted. `Contract.ContractType` stays a copied string.
- Defaults come from `Application/Features/Tenants/TenantDefaults.cs`. A tenant receives them once: on `CreateTenant`, or from `DbSeeder` when the tenant has no party types. Later changes are never overwritten.

## N+1 (mandatory review for every new or modified query)

Database access must not be performed repeatedly inside entity iteration when a set-based query, projection, join, or `Include`/`ThenInclude` can replace it. Trace the full path to SQL: `foreach` / `for` / `Select` / `SelectMany`, repository calls inside loops, and navigation access. Lazy-loading proxies are not enabled, so per-row repository or `DbSet` calls are the usual N+1 source.

## Entity vs AggregateRoot (before creating or changing a table-backed type)

- Every table-backed type (Infrastructure included) inherits `Entity` (Guid), `Entity<int>` or `AggregateRoot`; no exceptions.
- `Entity<int>` only for the int-identity lookups: `Permission` (global), `PartyType`, `PartyTypeContractRule` (tenant-owned).
- Consistency boundary (owns a child graph and/or raises domain events) → inherit `AggregateRoot`. Decide by domain responsibility, not "main table". Current ARs: `Contract`, `ContractRequest`, `ContractPayment`, `ContractTemplate`.
- Child and junction tables are not AggregateRoots. Junctions (`UserPermission`, `ContractTemplatePartyType`) use a surrogate Guid `Id` plus a unique index on the pair, never a composite PK.
- Never redeclare `Id`/`CreatedAt`/`UpdatedAt` on a subclass; factories set `CreatedAt` (and Guid `Id`). Events, DTOs and value objects do not inherit `Entity`.
- Before changing inheritance, inspect `Configurations.cs`, navigations, query filters, and `OnModelCreating`, then confirm `dotnet ef migrations has-pending-model-changes` reports none. A wrong change breaks persistence.

## Domain events

`AggregateRoot.Raise(...)` → `ContractPlatformDbContext.SaveChangesAsync` serializes events into `OutboxMessages` and clears them. `OnModelCreating` ignores `DomainEvents` for every `AggregateRoot`. No processor or consumer exists; do not add one or a broker unless explicitly requested.

## Schema changes

Use the `/ef-migration` workflow. Never apply migrations to a database without explicit user authorization.
