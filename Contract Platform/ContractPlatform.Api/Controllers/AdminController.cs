using ContractPlatform.Application.Features.ContractRequests.Queries.GetAdminContractRequestById;
using ContractPlatform.Application.Features.ContractRequests.Queries.SearchAdminContractRequests;
using ContractPlatform.Application.Features.Contracts.Queries.GetAdminContractById;
using ContractPlatform.Application.Features.Contracts.Queries.SearchAdminContracts;
using ContractPlatform.Application.Features.Parties;
using ContractPlatform.Application.Features.Parties.Queries.LookupTenantParties;
using ContractPlatform.Application.Features.Parties.Queries.SearchTenantParties;
using ContractPlatform.Application.Features.Parties.Commands.UpdateParty;
using ContractPlatform.Application.Features.PartyTypeContractRules.Commands.CreatePartyTypeContractRule;
using ContractPlatform.Application.Features.PartyTypeContractRules.Commands.DeletePartyTypeContractRule;
using ContractPlatform.Application.Features.PartyTypeContractRules.Queries.SearchPartyTypeContractRules;
using ContractPlatform.Application.Features.PartyTypes.Commands.ActivatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Commands.CreatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Commands.DeactivatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Commands.UpdatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Queries.LookupPartyTypeCatalog;
using ContractPlatform.Application.Features.PartyTypes.Queries.SearchPartyTypeCatalog;
using ContractPlatform.Application.Features.Tenants.Commands.ActivateTenant;
using ContractPlatform.Application.Features.Tenants.Commands.CreateTenant;
using ContractPlatform.Application.Features.Tenants.Commands.DeactivateTenant;
using ContractPlatform.Application.Features.Tenants.Commands.UpdateTenant;
using ContractPlatform.Application.Features.Tenants.Queries.LookupTenants;
using ContractPlatform.Application.Features.Tenants.Queries.SearchTenants;
using ContractPlatform.Application.Features.Users.Commands.ActivateUser;
using ContractPlatform.Application.Features.Users.Commands.CreateUser;
using ContractPlatform.Application.Features.Users.Commands.DeactivateUser;
using ContractPlatform.Application.Features.Users.Commands.UpdateUser;
using ContractPlatform.Application.Features.Users.Commands.UpdateUserPermissions;
using ContractPlatform.Application.Features.Users.Queries.GetUser;
using ContractPlatform.Application.Features.Users.Queries.SearchTenantUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Application.Features.Contracts.Dtos;
using ContractPlatform.Application.Features.PartyTypeContractRules.Dtos;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Application.Features.Tenants.Dtos;
using ContractPlatform.Application.Features.Users.Dtos;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/admin")]
public sealed class AdminController(IMediator mediator) : ControllerBase
{
    /// <summary>جست‌وجوی سازمان‌ها</summary>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی سازمان‌ها.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<TenantDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchTenants(
        [FromBody] SearchTenantsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>دریافت گزینه‌های انتخاب سازمان</summary>
    /// <param name="query">فیلترها و تنظیمات دریافت گزینه‌های انتخاب سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/lookup")]
    [ProducesResponseType(typeof(BaseResult<LookupResult<TenantDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> LookupTenants(
        [FromBody] LookupTenantsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>ایجاد سازمان</summary>
    /// <param name="command">داده‌های ورودی برای ایجاد سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants")]
    [ProducesResponseType(typeof(BaseResult<TenantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ویرایش سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="body">داده‌های ورودی برای ویرایش سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("tenants/{tenantId:guid}")]
    [ProducesResponseType(typeof(BaseResult<TenantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateTenant(
        Guid tenantId,
        [FromBody] UpdateTenantBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new UpdateTenantCommand(tenantId, body.Name), cancellationToken));

    /// <summary>فعال‌سازی سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/activate")]
    [ProducesResponseType(typeof(BaseResult<TenantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ActivateTenant(Guid tenantId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ActivateTenantCommand(tenantId), cancellationToken));

    /// <summary>غیرفعال‌سازی سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/deactivate")]
    [ProducesResponseType(typeof(BaseResult<TenantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeactivateTenant(Guid tenantId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new DeactivateTenantCommand(tenantId), cancellationToken));

    /// <summary>جست‌وجوی انواع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی انواع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/party-types/search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<PartyTypeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchPartyTypes(
        Guid tenantId,
        [FromBody] SearchPartyTypeCatalogQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query with { TenantId = tenantId }, cancellationToken));

    /// <summary>دریافت گزینه‌های انتخاب نوع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="query">فیلترها و تنظیمات دریافت گزینه‌های انتخاب نوع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/party-types/lookup")]
    [ProducesResponseType(typeof(BaseResult<LookupResult<PartyTypeLookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> LookupPartyTypes(
        Guid tenantId,
        [FromBody] LookupPartyTypeCatalogQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query with { TenantId = tenantId }, cancellationToken));

    /// <summary>ایجاد نوع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="command">داده‌های ورودی برای ایجاد نوع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/party-types")]
    [ProducesResponseType(typeof(BaseResult<PartyTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreatePartyType(
        Guid tenantId,
        [FromBody] CreatePartyTypeCommand command,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(command with { TenantId = tenantId }, cancellationToken));

    /// <summary>ویرایش نوع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای ویرایش نوع طرف قرارداد در سازمان.</param>
    /// <param name="body">داده‌های ورودی برای ویرایش نوع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("tenants/{tenantId:guid}/party-types/{id:int}")]
    [ProducesResponseType(typeof(BaseResult<PartyTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePartyType(
        Guid tenantId,
        int id,
        [FromBody] UpdatePartyTypeBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new UpdatePartyTypeCommand(tenantId, id, body.Name, body.Description, body.DisplayOrder),
            cancellationToken));

    /// <summary>فعال‌سازی نوع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای فعال‌سازی نوع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/party-types/{id:int}/activate")]
    [ProducesResponseType(typeof(BaseResult<PartyTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ActivatePartyType(Guid tenantId, int id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ActivatePartyTypeCommand(tenantId, id), cancellationToken));

    /// <summary>غیرفعال‌سازی نوع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای غیرفعال‌سازی نوع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/party-types/{id:int}/deactivate")]
    [ProducesResponseType(typeof(BaseResult<PartyTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeactivatePartyType(Guid tenantId, int id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new DeactivatePartyTypeCommand(tenantId, id), cancellationToken));

    /// <summary>جست‌وجوی قواعد قرارداد بین انواع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی قواعد قرارداد بین انواع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/party-type-contract-rules/search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<PartyTypeContractRuleDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchPartyTypeContractRules(
        Guid tenantId,
        [FromBody] SearchPartyTypeContractRulesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query with { TenantId = tenantId }, cancellationToken));

    /// <summary>ایجاد قاعده قرارداد بین انواع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="command">داده‌های ورودی برای ایجاد قاعده قرارداد بین انواع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/party-type-contract-rules")]
    [ProducesResponseType(typeof(BaseResult<PartyTypeContractRuleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreatePartyTypeContractRule(
        Guid tenantId,
        [FromBody] CreatePartyTypeContractRuleCommand command,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(command with { TenantId = tenantId }, cancellationToken));

    /// <summary>حذف قاعده قرارداد بین انواع طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای حذف قاعده قرارداد بین انواع طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpDelete("tenants/{tenantId:guid}/party-type-contract-rules/{id:int}")]
    public async Task<IActionResult> DeletePartyTypeContractRule(Guid tenantId, int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeletePartyTypeContractRuleCommand(tenantId, id), cancellationToken);
        return NoContent();
    }

    /// <summary>جست‌وجوی مدیریتی درخواست‌های قرارداد</summary>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی مدیریتی درخواست‌های قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("contract-requests/search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<AdminContractRequestDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchContractRequests(
        [FromBody] SearchAdminContractRequestsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده مدیریتی جزئیات درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای مشاهده مدیریتی جزئیات درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("contract-requests/{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<AdminContractRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetContractRequest(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAdminContractRequestByIdQuery(id), cancellationToken));

    /// <summary>جست‌وجوی مدیریتی قراردادها</summary>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی مدیریتی قراردادها.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("contracts/search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<AdminContractDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchContracts(
        [FromBody] SearchAdminContractsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده مدیریتی جزئیات قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای مشاهده مدیریتی جزئیات قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("contracts/{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<AdminContractDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetContract(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAdminContractByIdQuery(id), cancellationToken));

    // Parties of one tenant, for the user-creation picker.
    /// <summary>دریافت گزینه‌های انتخاب طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="query">فیلترها و تنظیمات دریافت گزینه‌های انتخاب طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/parties/lookup")]
    [ProducesResponseType(typeof(BaseResult<LookupResult<TenantPartyLookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> LookupTenantParties(
        Guid tenantId,
        [FromBody] LookupTenantPartiesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query with { TenantId = tenantId }, cancellationToken));

    /// <summary>جست‌وجوی طرف‌های قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی طرف‌های قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/parties/search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<PartyDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchTenantParties(
        Guid tenantId,
        [FromBody] SearchTenantPartiesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query with { TenantId = tenantId }, cancellationToken));

    // A party (with its first user) in the chosen tenant.
    /// <summary>ایجاد طرف قرارداد در سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="command">داده‌های ورودی برای ایجاد طرف قرارداد در سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/parties")]
    public async Task<IActionResult> CreateParty(
        Guid tenantId,
        [FromBody] CreatePartyCommand command,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(command with { TenantId = tenantId }, cancellationToken));

    /// <summary>جست‌وجوی کاربران سازمان</summary>
    /// <param name="tenantId">شناسهٔ سازمان.</param>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی کاربران سازمان.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("tenants/{tenantId:guid}/users/search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<AdminUserDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchTenantUsers(
        Guid tenantId,
        [FromBody] SearchTenantUsersQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query with { TenantId = tenantId }, cancellationToken));

    /// <summary>مشاهده جزئیات کاربر</summary>
    /// <param name="userId">شناسهٔ کاربر.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("users/{userId:guid}")]
    [ProducesResponseType(typeof(BaseResult<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUser(Guid userId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetUserQuery(userId), cancellationToken));

    /// <summary>ایجاد کاربر</summary>
    /// <param name="command">داده‌های ورودی برای ایجاد کاربر.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("users")]
    [ProducesResponseType(typeof(BaseResult<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ویرایش کاربر</summary>
    /// <param name="userId">شناسهٔ کاربر.</param>
    /// <param name="body">داده‌های ورودی برای ویرایش کاربر.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("users/{userId:guid}")]
    [ProducesResponseType(typeof(BaseResult<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateUser(
        Guid userId,
        [FromBody] UpdateUserBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new UpdateUserCommand(userId, body.DisplayName, body.Username, body.Email),
            cancellationToken));

    /// <summary>ویرایش طرف قرارداد</summary>
    /// <param name="partyId">شناسهٔ طرف قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ویرایش طرف قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("parties/{partyId:guid}")]
    [ProducesResponseType(typeof(BaseResult<PartyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateParty(
        Guid partyId,
        [FromBody] UpdatePartyBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new UpdatePartyCommand(partyId, body.Name, body.Phone, body.PartyTypeId),
            cancellationToken));

    /// <summary>فعال‌سازی کاربر</summary>
    /// <param name="userId">شناسهٔ کاربر.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("users/{userId:guid}/activate")]
    [ProducesResponseType(typeof(BaseResult<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ActivateUser(Guid userId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ActivateUserCommand(userId), cancellationToken));

    /// <summary>غیرفعال‌سازی کاربر</summary>
    /// <param name="userId">شناسهٔ کاربر.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("users/{userId:guid}/deactivate")]
    [ProducesResponseType(typeof(BaseResult<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeactivateUser(Guid userId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new DeactivateUserCommand(userId), cancellationToken));

    /// <summary>به‌روزرسانی مجوزهای کاربر</summary>
    /// <param name="userId">شناسهٔ کاربر.</param>
    /// <param name="body">داده‌های ورودی برای به‌روزرسانی مجوزهای کاربر.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("users/{userId:guid}/permissions")]
    [ProducesResponseType(typeof(BaseResult<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePermissions(
        Guid userId,
        [FromBody] UpdateUserPermissionsBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new UpdateUserPermissionsCommand(userId, body.Permissions, body.ExpectedVersion),
            cancellationToken));
}

// Permissions: the complete desired set. ExpectedVersion: the PermissionsVersion the editor loaded.
/// <param name="Permissions">فهرست کدهای مجوز کاربر.</param>
/// <param name="ExpectedVersion">نسخهٔ مورد انتظار برای کنترل ویرایش هم‌زمان.</param>
public sealed record UpdateUserPermissionsBody(IReadOnlyList<string> Permissions, int ExpectedVersion);

/// <param name="DisplayName">نام نمایشی کاربر.</param>
/// <param name="Username">نام کاربری ورود.</param>
/// <param name="Email">نشانی ایمیل.</param>
public sealed record UpdateUserBody(string DisplayName, string Username, string Email);

/// <param name="Name">نام رکورد.</param>
/// <param name="Phone">شمارهٔ تماس.</param>
/// <param name="PartyTypeId">شناسهٔ نوع طرف قرارداد.</param>
public sealed record UpdatePartyBody(string Name, string Phone, int PartyTypeId);

/// <param name="Name">نام رکورد.</param>
public sealed record UpdateTenantBody(string Name);

/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
public sealed record UpdatePartyTypeBody(string Name, string? Description, int DisplayOrder);
