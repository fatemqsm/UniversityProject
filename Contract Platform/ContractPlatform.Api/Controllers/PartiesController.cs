using ContractPlatform.Application.Features.Parties;
using ContractPlatform.Application.Features.Parties.Commands.RegisterPartyBaleWallet;
using ContractPlatform.Application.Features.Parties.Queries.GetCurrentParty;
using ContractPlatform.Application.Features.Parties.Queries.LookupParties;
using ContractPlatform.Application.Features.Parties.Queries.SearchParties;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/parties")]
public sealed class PartiesController(IMediator mediator) : ControllerBase
{
    /// <summary>جست‌وجوی طرف‌های قرارداد</summary>
    [HttpPost("search")]
    public async Task<IActionResult> Search(
        [FromBody] SearchPartiesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>دریافت گزینه‌های انتخاب طرف قرارداد</summary>
    [HttpPost("lookup")]
    public async Task<IActionResult> Lookup(
        [FromBody] LookupPartiesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده اطلاعات طرف قرارداد کاربر فعلی</summary>
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetCurrentPartyQuery(), cancellationToken));

    /// <summary>ثبت کیف پول بله طرف قرارداد کاربر فعلی</summary>
    [HttpPut("me/bale-wallet")]
    public async Task<IActionResult> RegisterBaleWallet(
        [FromBody] RegisterPartyBaleWalletCommand command,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ایجاد طرف قرارداد</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePartyCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));
}
