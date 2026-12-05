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
using ContractPlatform.Application.Features.ContractRequests.Dtos;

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
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی قراردادها.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<ContractListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromBody] SearchContractsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده جزئیات قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای مشاهده جزئیات قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<ContractDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractByIdQuery(id), cancellationToken));

    /// <summary>دریافت فهرست نسخه‌های قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت فهرست نسخه‌های قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/versions")]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<ContractVersionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Versions(Guid id, CancellationToken cancellationToken)
    {
        var detail = await mediator.Send(new GetContractByIdQuery(id), cancellationToken);
        return Ok(BaseResult.Ok(detail.Result?.Versions ?? []));
    }

    /// <summary>ایجاد نسخه جدید قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای ایجاد نسخه جدید قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ایجاد نسخه جدید قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/versions")]
    [ProducesResponseType(typeof(BaseResult<ContractVersionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateVersion(Guid id, [FromBody] CreateVersionBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CreateContractVersionCommand(id, body.Body, body.ChangeSummary), cancellationToken));

    /// <summary>پذیرش نسخه قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای پذیرش نسخه قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای پذیرش نسخه قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/accept-version")]
    [ProducesResponseType(typeof(BaseResult<ContractDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AcceptVersion(
        Guid id,
        [FromBody] AcceptVersionBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new AcceptContractVersionCommand(id, body.AmountRial, body.BaleBotToken, body.BaleWalletId),
            cancellationToken));

    /// <summary>درخواست رمز یک‌بارمصرف برای امضای قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای درخواست رمز یک‌بارمصرف برای امضای قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/signature/otp/request")]
    [ProducesResponseType(typeof(BaseResult<RequestOtpResult>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RequestOtp(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new RequestSignatureOtpCommand(id), cancellationToken));

    /// <summary>ثبت امضای قرارداد</summary>
    /// <param name="idempotencyKey">کلید تشخیص درخواست تکراری.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای ثبت امضای قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ثبت امضای قرارداد.</param>
    [HttpPost("{id:guid}/sign")]
    [ProducesResponseType(typeof(BaseResult<ContractDetailDto>), StatusCodes.Status200OK)]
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
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت سوابق اقدامات قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/audit")]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<AuditLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Audit(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractAuditQuery(id), cancellationToken));

    /// <summary>دریافت اطلاعات همکاری روی قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت اطلاعات همکاری روی قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/collaboration")]
    [ProducesResponseType(typeof(BaseResult<ContractCollaborationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Collaboration(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractCollaborationQuery(id), cancellationToken));

    /// <summary>ثبت نظر روی قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای ثبت نظر روی قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ثبت نظر روی قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/comments")]
    [ProducesResponseType(typeof(BaseResult<RequestCommentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Comment(Guid id, [FromBody] ContractCommentBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new AddContractCommentCommand(id, body.Body), cancellationToken));

    /// <summary>بارگذاری پیوست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای بارگذاری پیوست قرارداد.</param>
    /// <param name="file">فایل پیوست برای بارگذاری.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/attachments")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [ProducesResponseType(typeof(BaseResult<RequestAttachmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Attach(Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null)
            throw new ForbiddenException("پرونده خالی است.");
        await using var stream = file.OpenReadStream();
        return Ok(await mediator.Send(new AddContractAttachmentCommand(
            id, file.FileName, file.ContentType ?? string.Empty, stream, file.Length), cancellationToken));
    }

    /// <summary>دانلود پیوست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دانلود پیوست قرارداد.</param>
    /// <param name="attachmentId">شناسهٔ فایل پیوست.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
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

/// <param name="Body">متن محتوا.</param>
/// <param name="ChangeSummary">خلاصهٔ تغییرات نسخه.</param>
public sealed record CreateVersionBody(string Body, string? ChangeSummary);
/// <param name="AmountRial">مبلغ پرداخت به ریال.</param>
/// <param name="BaleBotToken">توکن ربات بله برای صدور فاکتور.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record AcceptVersionBody(int? AmountRial, string? BaleBotToken, string? BaleWalletId);
/// <param name="OtpCode">کد یک‌بارمصرف تأیید امضا.</param>
public sealed record SignBody(string OtpCode);
/// <param name="Body">متن محتوا.</param>
public sealed record ContractCommentBody(string Body);
