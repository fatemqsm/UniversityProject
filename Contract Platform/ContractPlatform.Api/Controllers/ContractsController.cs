using System.Text.Json;
using ContractPlatform.Api.Middleware;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Application.Features.Contracts.Commands.AddContractAttachment;
using ContractPlatform.Application.Features.Contracts.Commands.AddContractComment;
using ContractPlatform.Application.Features.Contracts.Queries.GetContractAttachment;
using ContractPlatform.Application.Features.Contracts.Queries.GetContractCollaboration;
using ContractPlatform.Application.Features.Contracts.Queries.SearchContracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/contracts")]
public sealed class ContractsController(
    IMediator mediator,
    IIdempotencyStore idempotency,
    ICurrentUser user) : ControllerBase
{
    /// <summary>جست‌وجوی قراردادها</summary>
    [HttpPost("search")]
    public async Task<IActionResult> Search(
        [FromBody] SearchContractsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده جزئیات قرارداد</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractByIdQuery(id), cancellationToken));

    /// <summary>دریافت فهرست نسخه‌های قرارداد</summary>
    [HttpGet("{id:guid}/versions")]
    public async Task<IActionResult> Versions(Guid id, CancellationToken cancellationToken)
    {
        var detail = await mediator.Send(new GetContractByIdQuery(id), cancellationToken);
        return Ok(BaseResult.Ok(detail.Result?.Versions ?? []));
    }

    /// <summary>ایجاد نسخه جدید قرارداد</summary>
    [HttpPost("{id:guid}/versions")]
    public async Task<IActionResult> CreateVersion(Guid id, [FromBody] CreateVersionBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CreateContractVersionCommand(id, body.Body, body.ChangeSummary), cancellationToken));

    /// <summary>پذیرش نسخه قرارداد</summary>
    [HttpPost("{id:guid}/accept-version")]
    public async Task<IActionResult> AcceptVersion(
        Guid id,
        [FromBody] AcceptVersionBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new AcceptContractVersionCommand(id, body.AmountRial, body.BaleBotToken, body.BaleWalletId),
            cancellationToken));

    /// <summary>درخواست رمز یک‌بارمصرف برای امضای قرارداد</summary>
    [HttpPost("{id:guid}/signature/otp/request")]
    public async Task<IActionResult> RequestOtp(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new RequestSignatureOtpCommand(id), cancellationToken));

    /// <summary>ثبت امضای قرارداد</summary>
    [HttpPost("{id:guid}/sign")]
    public async Task<IActionResult> Sign(
        Guid id,
        [FromBody] SignBody body,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        // Keyed per user: a key never replays another user's response.
        var key = string.IsNullOrWhiteSpace(idempotencyKey) ? null : $"{user.UserId}:{idempotencyKey}";
        if (key is not null)
        {
            var cached = await idempotency.GetAsync(user.TenantId, key, cancellationToken);
            if (cached is not null)
                return Content(cached, "application/json");
        }

        var result = await mediator.Send(new SignContractCommand(id, body.OtpCode), cancellationToken);
        if (key is not null)
            await idempotency.SaveAsync(user.TenantId, key, JsonSerializer.Serialize(result, ApiJson.Options), cancellationToken);
        return Ok(result);
    }

    /// <summary>دریافت سوابق اقدامات قرارداد</summary>
    [HttpGet("{id:guid}/audit")]
    public async Task<IActionResult> Audit(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractAuditQuery(id), cancellationToken));

    /// <summary>دریافت اطلاعات همکاری روی قرارداد</summary>
    [HttpGet("{id:guid}/collaboration")]
    public async Task<IActionResult> Collaboration(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractCollaborationQuery(id), cancellationToken));

    /// <summary>ثبت نظر روی قرارداد</summary>
    [HttpPost("{id:guid}/comments")]
    public async Task<IActionResult> Comment(Guid id, [FromBody] ContractCommentBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new AddContractCommentCommand(id, body.Body), cancellationToken));

    /// <summary>بارگذاری پیوست قرارداد</summary>
    [HttpPost("{id:guid}/attachments")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Attach(Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null)
            throw new ForbiddenException("پرونده خالی است.");
        await using var stream = file.OpenReadStream();
        return Ok(await mediator.Send(new AddContractAttachmentCommand(
            id, file.FileName, file.ContentType ?? string.Empty, stream, file.Length), cancellationToken));
    }

    /// <summary>دانلود پیوست قرارداد</summary>
    [HttpGet("{id:guid}/attachments/{attachmentId:guid}")]
    public async Task<IActionResult> DownloadAttachment(Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetContractAttachmentQuery(id, attachmentId), cancellationToken);
        return File(
            file.Content,
            string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
            file.FileName);
    }
}

public sealed record CreateVersionBody(string Body, string? ChangeSummary);
public sealed record AcceptVersionBody(int? AmountRial, string? BaleBotToken, string? BaleWalletId);
public sealed record SignBody(string OtpCode);
public sealed record ContractCommentBody(string Body);
