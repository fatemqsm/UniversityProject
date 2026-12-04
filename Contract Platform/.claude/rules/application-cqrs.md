---
paths:
  - "**/ContractPlatform.Application/**/*.cs"
  - "**/ContractPlatform.Api/Controllers/**/*.cs"
---

# Application features: CQRS (new code)

Canonical: `DEVELOPMENT-CONVENTIONS.md` §1–8.

- A feature is a **business capability** (`Contracts`, `ContractTemplates`, `Payments`), not one operation (`CreateContract`). Use existing business terminology.
- New work: `ContractPlatform.Application/Features/<Capability>/{Dtos,Commands/<Op>,Queries/<Op>}/`. Each operation folder holds `<Op>Command.cs` / `<Op>CommandHandler.cs` / `<Op>CommandValidator.cs` (or `Query` equivalents). Omit the validator when there are no rules.
- Command = changes state. Query = reads state and must not modify domain state. Separate types and files.
- Request implements `IRequest<TResponse>`, handler implements `IRequestHandler<TRequest, TResponse>` (existing MediatR). Request and handler **must** be in separate files. Do not add new types to an existing large feature file.
- Application-level CQRS only: no separate databases, read models, buses, or event sourcing.

## DTOs and API contracts

- Feature DTOs live in that feature's `Dtos/`. No global `Application/Dtos/`. Do not duplicate a command as a request DTO with the same properties.
- Return **only** the fields the screen binds or displays. Omit redundant or derivable data. Never return entities or navigation graphs; project to a DTO (`Select` in SQL).
- Never return internal or sensitive fields: password/OTP hashes, `StoragePath`/`RootPath`, other parties' Bale tokens or wallet ids, unused internal flags.
- Do not ask the client for values the backend can derive or load (tenant/party from `ICurrentUser`, route id, stored Party fields such as `BaleWalletId`, aggregate state). Prefer backend derivation over trusting client copies.
- Applies to new endpoints and to fields added/changed on existing ones. Do not slim unrelated existing DTOs.

## Response shapes (`Application/Common/CommonTypes.cs`)

- **Table list search:** `POST .../search` with a request DTO (`page`, `pageSize`, `sortBy`, `sortDir`, `search`, filters) → `BaseResult<PagedResult<T>>`. Sort through a whitelisted `OrderBy` on `IQueryable` before `Skip`/`Take`.
- **Dropdown / autocomplete:** `POST .../lookup` → `BaseResult<LookupResult<T>>` (`items`, `hasMore`). Do not reuse table search for Select UX.
- Build success envelopes with `BaseResult.Ok(payload)` (`code` 0). Other new endpoints follow the neighboring controller (feature DTO or `BaseResult<T>`).
- Failures: throw `DomainException` / `NotFoundException` / `ForbiddenException` and let `ExceptionHandlingMiddleware` produce `ApiError`.
- Do **not** introduce a `Result<T>` or any other competing result wrapper.

## Validation

FluentValidation only, through the existing `ValidationBehavior<,>` pipeline. Validators check request shape (required, length, format, range). Business invariants belong in Domain. No second validation mechanism.

## Controllers

`[ApiController]`, `[Route("api/v1/...")]`, the neighboring controller's `[Authorize]`, bind → `mediator.Send` → HTTP result. Every new request needs an entry in `Application/Common/RequestPermissions.cs`, or startup fails (`DEVELOPMENT-CONVENTIONS.md` §12). No business rules. Do not bind fields the handler can derive.
