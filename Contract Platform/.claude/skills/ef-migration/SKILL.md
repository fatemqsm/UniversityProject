---
name: ef-migration
description: Safe workflow for EF Core schema changes in the Contract Platform backend - adding or changing entities, columns, indexes, relationships, EF configurations, or seed data, and creating and reviewing a `dotnet ef` migration in ContractPlatform.Infrastructure. Use when a change touches ContractPlatform.Domain entities that are persisted, Persistence/Configurations.cs, OnModelCreating, or the Migrations folder, or when the user asks to add, review, or fix a migration.
---

# EF Core migration

Canonical sources: `DEVELOPMENT-CONVENTIONS.md` §19 (database changes, Entity vs AggregateRoot) and, in the full workspace checkout, `../README.md` §10 (database, tenant isolation, how to add database changes). Rules in `.claude/rules/persistence.md` apply.

## Safety rules

- **Never apply a migration to any database** (`dotnet ef database update`, `dotnet run`, starting the API, `migrationBuilder.Sql` run by hand, SSMS) unless the user explicitly authorizes that exact action. API startup always runs `Database.MigrateAsync()`, so starting the API counts as applying migrations.
- Never connect to or modify a production or shared server database. The `publish` pipeline (`.gitlab-ci.publish.yml`) targets the production database `ContractPlatformProduction`; `appsettings*.json` also point at real servers. These files contain secrets: do not copy, print, or reuse their connection strings.
- Before generating anything destructive or irreversible (drop/rename column or table, type narrowing, nullability tightening, data backfill or delete), explain the intended schema change and its data impact and wait for the user's confirmation.
- Never assume a generated migration is correct. Always read it.
- Do not hand-edit the database as the source of truth, edit an already-applied migration, or delete migration files without approval.

## 1. Inspect before changing

1. The entity in `ContractPlatform.Domain/Entities/` and its base type (`Entity` / `AggregateRoot` in `Domain/Common/`). Apply the Entity vs AggregateRoot rules.
2. Its configuration in `ContractPlatform.Infrastructure/Persistence/Configurations.cs`: keys, `ValueGenerated.Never` for Guid ids, column types and lengths, indexes and unique filters, relationships and delete behavior.
3. `Persistence/ContractPlatformDbContext.cs`: `OnModelCreating`, global tenant query filters (a new tenant-owned entity needs the same `Party.TenantId` filter path as its parent; `User` reaches its tenant through `Party`), and the `DomainEvents` ignore.
4. `Persistence/DbSeeder.cs` if seed or lookup data is involved (`Permissions` are global; per-tenant `PartyTypes` and contract rules come from `Application/Features/Tenants/TenantDefaults.cs`).
5. Existing migrations in `Persistence/Migrations/` and `ContractPlatformDbContextModelSnapshot.cs`. Check the folder itself; the README migration table may be incomplete.

## 2. Make the model change

Change the entity, configuration, and `OnModelCreating` only as far as the feature requires. Do not refactor unrelated entities or change database ownership.

## 3. Generate the migration

From the backend repository root, after asking the user (the command runs the design-time factory):

```bash
dotnet ef migrations add <PascalCaseName> --project ContractPlatform.Infrastructure --startup-project ContractPlatform.Api
```

Notes:
- `DesignTimeDbContextFactory` uses a **different** localhost connection string than runtime appsettings. `migrations add` does not need a live database; commands such as `database update` and `migrations remove` may connect to that design-time server.
- Check the installed tool first (`dotnet ef --version`). The project uses EF Core 10; an older global `dotnet-ef` may warn or fail. Report a mismatch rather than upgrading tools without permission.
- If the build fails, fix the model first; do not edit the snapshot by hand.

## 4. Review the generated files

Read `<timestamp>_<Name>.cs`, its `.Designer.cs`, and the snapshot diff:
- Only the intended tables/columns changed; no unexpected drops, renames shown as drop+add, or FK/index churn.
- New non-nullable columns on existing tables have a safe default or backfill.
- `Down()` reverses `Up()`.
- Tenant-owned data keeps its filter path; no `TenantId` added to business entities.

Optionally produce SQL for review without touching a database:

```bash
dotnet ef migrations script <PreviousMigration> <NewMigration> --project ContractPlatform.Infrastructure --startup-project ContractPlatform.Api
```

## 5. Verify and document

- `dotnet build ContractPlatform.Api/ContractPlatform.Api.csproj`.
- Do not add tests.
- Update `../README.md` §6 (domain model) and §10 (migrations table) when the schema meaningfully changed.
- Tell the user the migration is generated but **not applied**, and what applying it would change.
