using ContractPlatform.Application.Features.Dashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/dashboard")]
public sealed class DashboardController(IMediator mediator) : ControllerBase
{
    /// <summary>دریافت اطلاعات داشبورد کاربر فعلی</summary>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet]
    [ProducesResponseType(typeof(BaseResult<DashboardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetDashboardQuery(), cancellationToken));
}
