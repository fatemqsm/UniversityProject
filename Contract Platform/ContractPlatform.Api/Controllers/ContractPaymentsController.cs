using ContractPlatform.Application.Features.Payments.Commands.CreateContractPayment;
using ContractPlatform.Application.Features.Payments.Commands.InquireContractPayment;
using ContractPlatform.Application.Features.Payments.Commands.RegisterPayerBaleWallet;
using ContractPlatform.Application.Features.Payments.Queries.GetContractPayment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/contracts/{contractId:guid}/payment")]
public sealed class ContractPaymentsController(IMediator mediator) : ControllerBase
{
    /// <summary>مشاهده اطلاعات پرداخت قرارداد</summary>
    [HttpGet]
    public async Task<IActionResult> Get(Guid contractId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractPaymentQuery(contractId), cancellationToken));

    /// <summary>ایجاد پرداخت برای قرارداد</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        Guid contractId,
        [FromBody] CreateContractPaymentBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new CreateContractPaymentCommand(contractId, body.AmountRial, body.BaleBotToken, body.BaleWalletId),
            cancellationToken));

    /// <summary>ثبت کیف پول بله پرداخت‌کننده قرارداد</summary>
    [HttpPost("wallet")]
    public async Task<IActionResult> RegisterPayerWallet(
        Guid contractId,
        [FromBody] RegisterPayerBaleWalletBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new RegisterPayerBaleWalletCommand(contractId, body.BaleWalletId),
            cancellationToken));

    /// <summary>استعلام وضعیت پرداخت قرارداد</summary>
    [HttpPost("inquire")]
    public async Task<IActionResult> Inquire(Guid contractId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new InquireContractPaymentCommand(contractId), cancellationToken));
}

public sealed record CreateContractPaymentBody(int AmountRial, string? BaleBotToken, string? BaleWalletId);

public sealed record RegisterPayerBaleWalletBody(string BaleWalletId);
