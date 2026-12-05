using ContractPlatform.Application.Features.Payments.Commands.CreateContractPayment;
using ContractPlatform.Application.Features.Payments.Commands.InquireContractPayment;
using ContractPlatform.Application.Features.Payments.Commands.RegisterPayerBaleWallet;
using ContractPlatform.Application.Features.Payments.Queries.GetContractPayment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Payments.Dtos;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/contracts/{contractId:guid}/payment")]
public sealed class ContractPaymentsController(IMediator mediator) : ControllerBase
{
    /// <summary>مشاهده اطلاعات پرداخت قرارداد</summary>
    /// <param name="contractId">شناسهٔ قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet]
    [ProducesResponseType(typeof(BaseResult<ContractPaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid contractId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractPaymentQuery(contractId), cancellationToken));

    /// <summary>ایجاد پرداخت برای قرارداد</summary>
    /// <param name="contractId">شناسهٔ قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ایجاد پرداخت برای قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost]
    [ProducesResponseType(typeof(BaseResult<ContractPaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(
        Guid contractId,
        [FromBody] CreateContractPaymentBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new CreateContractPaymentCommand(contractId, body.AmountRial, body.BaleBotToken, body.BaleWalletId),
            cancellationToken));

    /// <summary>ثبت کیف پول بله پرداخت‌کننده قرارداد</summary>
    /// <param name="contractId">شناسهٔ قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ثبت کیف پول بله پرداخت‌کننده قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("wallet")]
    [ProducesResponseType(typeof(BaseResult<ContractPaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterPayerWallet(
        Guid contractId,
        [FromBody] RegisterPayerBaleWalletBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new RegisterPayerBaleWalletCommand(contractId, body.BaleWalletId),
            cancellationToken));

    /// <summary>استعلام وضعیت پرداخت قرارداد</summary>
    /// <param name="contractId">شناسهٔ قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("inquire")]
    [ProducesResponseType(typeof(BaseResult<ContractPaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Inquire(Guid contractId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new InquireContractPaymentCommand(contractId), cancellationToken));
}

/// <param name="AmountRial">مبلغ پرداخت به ریال.</param>
/// <param name="BaleBotToken">توکن ربات بله برای صدور فاکتور.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record CreateContractPaymentBody(int AmountRial, string? BaleBotToken, string? BaleWalletId);

/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record RegisterPayerBaleWalletBody(string BaleWalletId);
