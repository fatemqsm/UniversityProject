using ContractPlatform.Application.Features.Permissions.Queries.GetPermissionCatalog;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/permissions")]
public sealed class PermissionsController(IMediator mediator) : ControllerBase
{
    /// <summary>دریافت فهرست مجوزهای سامانه</summary>
    [HttpGet("catalog")]
    public async Task<IActionResult> Catalog(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetPermissionCatalogQuery(), cancellationToken));
}
