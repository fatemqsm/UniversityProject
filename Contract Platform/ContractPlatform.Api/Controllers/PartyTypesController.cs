using ContractPlatform.Application.Features.PartyTypes.Queries.GetAllPartyTypes;
using ContractPlatform.Application.Features.PartyTypes.Queries.GetPartyTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/party-types")]
public sealed class PartyTypesController(IMediator mediator) : ControllerBase
{
    /// <summary>دریافت انواع فعال طرف قرارداد</summary>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<PartyTypeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetPartyTypesQuery(), cancellationToken));

    /// <summary>دریافت همه انواع طرف قرارداد</summary>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("all")]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<PartyTypeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAllPartyTypesQuery(), cancellationToken));
}
