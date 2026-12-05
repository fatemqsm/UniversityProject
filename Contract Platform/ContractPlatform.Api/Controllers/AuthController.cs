using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Auth;
using ContractPlatform.Application.Features.Permissions.Dtos;
using ContractPlatform.Application.Features.Permissions.Queries.GetMyPermissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>ورود با نام کاربری و رمز عبور</summary>
    /// <param name="command">داده‌های ورودی برای ورود با نام کاربری و رمز عبور.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ورود یا ثبت‌نام با کد ورود یکپارچه</summary>
    /// <param name="command">داده‌های ورودی برای ورود یا ثبت‌نام با کد ورود یکپارچه.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [AllowAnonymous]
    [HttpPost("sso")]
    public async Task<ActionResult<SsoLoginResponse>> SsoLogin([FromBody] SsoLoginCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>تعیین رمز عبور اولیه حساب ثبت‌شده با ورود یکپارچه</summary>
    /// <param name="command">داده‌های ورودی برای تعیین رمز عبور اولیه حساب ثبت‌شده با ورود یکپارچه.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [Authorize]
    [HttpPost("sso/complete")]
    public async Task<ActionResult<LoginResponse>> SsoComplete([FromBody] SsoCompleteCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>مشاهده اطلاعات هویتی کاربر فعلی</summary>
    [Authorize]
    [HttpGet("me")]
    public ActionResult<BaseResult<CurrentIdentityDto>> Me()
    {
        return Ok(BaseResult.Ok(new CurrentIdentityDto(
            User.FindFirst("sub")?.Value,
            User.FindFirst("tenant_id")?.Value,
            User.FindFirst("tenant_code")?.Value,
            User.FindFirst("party_id")?.Value,
            User.FindFirst("party_code")?.Value,
            User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value,
            User.FindFirst("name")?.Value)));
    }

    /// <summary>دریافت مجوزهای کاربر فعلی</summary>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [Authorize]
    [HttpGet("me/permissions")]
    public async Task<ActionResult<MyAccessDto>> MyPermissions(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetMyPermissionsQuery(), cancellationToken));
}

/// <param name="UserId">شناسهٔ کاربر فعلی.</param>
/// <param name="TenantId">شناسهٔ سازمان کاربر فعلی.</param>
/// <param name="TenantCode">کد سازمان کاربر فعلی.</param>
/// <param name="PartyId">شناسهٔ طرف قرارداد مرتبط با کاربر فعلی.</param>
/// <param name="PartyCode">کد طرف قرارداد مرتبط با کاربر فعلی.</param>
/// <param name="Email">نشانی ایمیل کاربر فعلی.</param>
/// <param name="Name">نام نمایشی کاربر فعلی.</param>
public sealed record CurrentIdentityDto(
    string? UserId,
    string? TenantId,
    string? TenantCode,
    string? PartyId,
    string? PartyCode,
    string? Email,
    string? Name);
