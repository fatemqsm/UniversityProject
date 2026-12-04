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
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ورود یا ثبت‌نام با کد ورود یکپارچه</summary>
    [AllowAnonymous]
    [HttpPost("sso")]
    public async Task<ActionResult<SsoLoginResponse>> SsoLogin([FromBody] SsoLoginCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>تعیین رمز عبور اولیه حساب ثبت‌شده با ورود یکپارچه</summary>
    [Authorize]
    [HttpPost("sso/complete")]
    public async Task<ActionResult<LoginResponse>> SsoComplete([FromBody] SsoCompleteCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>مشاهده اطلاعات هویتی کاربر فعلی</summary>
    [Authorize]
    [HttpGet("me")]
    public ActionResult<object> Me()
    {
        return Ok(BaseResult.Ok(new
        {
            userId = User.FindFirst("sub")?.Value,
            tenantId = User.FindFirst("tenant_id")?.Value,
            tenantCode = User.FindFirst("tenant_code")?.Value,
            partyId = User.FindFirst("party_id")?.Value,
            partyCode = User.FindFirst("party_code")?.Value,
            email = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value,
            name = User.FindFirst("name")?.Value
        }));
    }

    /// <summary>دریافت مجوزهای کاربر فعلی</summary>
    [Authorize]
    [HttpGet("me/permissions")]
    public async Task<ActionResult<MyAccessDto>> MyPermissions(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetMyPermissionsQuery(), cancellationToken));
}
