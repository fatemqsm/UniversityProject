using ContractPlatform.Application.Features.Permissions.Queries.GetPermissionCatalog;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Permissions.Dtos;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/permissions")]
public sealed class PermissionsController(IMediator mediator) : ControllerBase
{
    /// <summary>دریافت فهرست مجوزهای سامانه</summary>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("catalog")]
    [ProducesResponseType(typeof(BaseResult<PermissionCatalogDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Catalog(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetPermissionCatalogQuery(), cancellationToken));
}
