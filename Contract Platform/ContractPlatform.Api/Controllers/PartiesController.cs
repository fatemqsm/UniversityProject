using ContractPlatform.Application.Features.Parties;
using ContractPlatform.Application.Features.Parties.Commands.RegisterPartyBaleWallet;
using ContractPlatform.Application.Features.Parties.Queries.GetCurrentParty;
using ContractPlatform.Application.Features.Parties.Queries.LookupParties;
using ContractPlatform.Application.Features.Parties.Queries.SearchParties;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Parties.Dtos;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/parties")]
public sealed class PartiesController(IMediator mediator) : ControllerBase
{
    /// <summary>جست‌وجوی طرف‌های قرارداد</summary>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی طرف‌های قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<PartyListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromBody] SearchPartiesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>دریافت گزینه‌های انتخاب طرف قرارداد</summary>
    /// <param name="query">فیلترها و تنظیمات دریافت گزینه‌های انتخاب طرف قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("lookup")]
    [ProducesResponseType(typeof(BaseResult<LookupResult<LookupPartiesQueryResult>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Lookup(
        [FromBody] LookupPartiesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده اطلاعات طرف قرارداد کاربر فعلی</summary>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("me")]
    [ProducesResponseType(typeof(BaseResult<CurrentPartyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetCurrentPartyQuery(), cancellationToken));

    /// <summary>ثبت کیف پول بله طرف قرارداد کاربر فعلی</summary>
    /// <param name="command">داده‌های ورودی برای ثبت کیف پول بله طرف قرارداد کاربر فعلی.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("me/bale-wallet")]
    [ProducesResponseType(typeof(BaseResult<CurrentPartyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterBaleWallet(
        [FromBody] RegisterPartyBaleWalletCommand command,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ایجاد طرف قرارداد</summary>
    /// <param name="command">داده‌های ورودی برای ایجاد طرف قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePartyCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));
}
