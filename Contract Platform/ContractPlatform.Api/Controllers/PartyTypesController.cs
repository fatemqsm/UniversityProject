using ContractPlatform.Application.Features.PartyTypes.Queries.GetAllPartyTypes;
using ContractPlatform.Application.Features.PartyTypes.Queries.GetPartyTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/party-types")]
public sealed class PartyTypesController(IMediator mediator) : ControllerBase
{
    /// <summary>دریافت انواع فعال طرف قرارداد</summary>
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetPartyTypesQuery(), cancellationToken));

    /// <summary>دریافت همه انواع طرف قرارداد</summary>
    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAllPartyTypesQuery(), cancellationToken));
}
