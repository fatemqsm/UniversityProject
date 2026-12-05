using System.Text.Json;
using ContractPlatform.Api.Middleware;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Application.Features.ContractRequests.Commands.AddContractRequestAttachment;
using ContractPlatform.Application.Features.ContractRequests.Commands.AddContractRequestComment;
using ContractPlatform.Application.Features.ContractRequests.Commands.ApproveContractRequestAmendment;
using ContractPlatform.Application.Features.ContractRequests.Commands.CancelContractRequest;
using ContractPlatform.Application.Features.ContractRequests.Commands.CompleteContractRequestReview;
using ContractPlatform.Application.Features.ContractRequests.Commands.CreateContractRequestAmendment;
using ContractPlatform.Application.Features.ContractRequests.Commands.DeleteContractRequestAttachment;
using ContractPlatform.Application.Features.ContractRequests.Commands.SaveContractRequestDraft;
using ContractPlatform.Application.Features.ContractRequests.Commands.SelectContractRequestTemplate;
using ContractPlatform.Application.Features.ContractRequests.Commands.SubmitContractRequest;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAttachment;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAudit;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestNegotiation;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestWizard;
using ContractPlatform.Application.Features.ContractRequests.Queries.SearchContractRequests;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using ContractPlatform.Application.Features.Contracts;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/contract-requests")]
public sealed class ContractRequestsController(
    IMediator mediator,
    IIdempotencyStore idempotency,
    ICurrentUser user) : ControllerBase
{
    /// <summary>جست‌وجوی درخواست‌های قرارداد</summary>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی درخواست‌های قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<ContractRequestDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromBody] SearchContractRequestsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده جزئیات درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای مشاهده جزئیات درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestByIdQuery(id), cancellationToken));

    /// <summary>دریافت اطلاعات فرم چندمرحله‌ای درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت اطلاعات فرم چندمرحله‌ای درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/wizard")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestWizardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Wizard(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestWizardQuery(id), cancellationToken));

    /// <summary>دریافت اطلاعات مذاکره درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت اطلاعات مذاکره درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/negotiation")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestNegotiationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Negotiation(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestNegotiationQuery(id), cancellationToken));

    /// <summary>دریافت سوابق اقدامات درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت سوابق اقدامات درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/audit")]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<AuditLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Audit(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestAuditQuery(id), cancellationToken));

    /// <summary>ایجاد درخواست قرارداد</summary>
    /// <param name="command">داده‌های ورودی برای ایجاد درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost]
    [ProducesResponseType(typeof(BaseResult<ContractRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateContractRequestCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>انتخاب قالب برای درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای انتخاب قالب برای درخواست قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای انتخاب قالب برای درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/template")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestWizardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectTemplate(
        Guid id,
        [FromBody] SelectTemplateBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SelectContractRequestTemplateCommand(id, body.TemplateId, body.RequiresPayment, body.PaymentResponsibility), cancellationToken));

    /// <summary>ذخیره پیش‌نویس درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای ذخیره پیش‌نویس درخواست قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ذخیره پیش‌نویس درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestWizardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveDraft(Guid id, [FromBody] SaveDraftBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SaveContractRequestDraftCommand(id, body.Values ?? [], body.StartDate, body.EndDate), cancellationToken));

    /// <summary>ارسال درخواست قرارداد برای بررسی</summary>
    /// <param name="body">داده‌های ورودی برای ارسال درخواست قرارداد برای بررسی.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای ارسال درخواست قرارداد برای بررسی.</param>
    [HttpPost("{id:guid}/submit")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestWizardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Submit(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SubmitRequestBody? body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SubmitContractRequestCommand(id, body?.Comment), cancellationToken));

    /// <summary>ثبت نظر روی درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای ثبت نظر روی درخواست قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ثبت نظر روی درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/comments")]
    [ProducesResponseType(typeof(BaseResult<RequestCommentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Comment(Guid id, [FromBody] CommentBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new AddContractRequestCommentCommand(id, body.Body), cancellationToken));

    /// <summary>بارگذاری پیوست درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای بارگذاری پیوست درخواست قرارداد.</param>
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
        return Ok(await mediator.Send(new AddContractRequestAttachmentCommand(
            id, file.FileName, file.ContentType ?? string.Empty, stream, file.Length), cancellationToken));
    }

    /// <summary>دانلود پیوست درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دانلود پیوست درخواست قرارداد.</param>
    /// <param name="attachmentId">شناسهٔ فایل پیوست.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/attachments/{attachmentId:guid}")]
    public async Task<IActionResult> DownloadAttachment(Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetContractRequestAttachmentQuery(id, attachmentId), cancellationToken);
        return File(
            file.Content,
            string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
            file.FileName);
    }

    /// <summary>حذف پیوست درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای حذف پیوست درخواست قرارداد.</param>
    /// <param name="attachmentId">شناسهٔ فایل پیوست.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpDelete("{id:guid}/attachments/{attachmentId:guid}")]
    public async Task<IActionResult> DeleteAttachment(Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteContractRequestAttachmentCommand(id, attachmentId), cancellationToken);
        return NoContent();
    }

    /// <summary>ایجاد اصلاحیه برای درخواست قرارداد</summary>
    /// <param name="body">داده‌های ورودی برای ایجاد اصلاحیه برای درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای ایجاد اصلاحیه برای درخواست قرارداد.</param>
    [HttpPost("{id:guid}/amendments")]
    [ProducesResponseType(typeof(BaseResult<RequestAmendmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateAmendment(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CreateAmendmentBody? body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CreateContractRequestAmendmentCommand(id, body?.TemplateId, body?.ContentHtml, body?.ChangeSummary), cancellationToken));

    /// <summary>تأیید اصلاحیه درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای تأیید اصلاحیه درخواست قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای تأیید اصلاحیه درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/amendments/approve")]
    [ProducesResponseType(typeof(BaseResult<ApproveContractRequestResult>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ApproveAmendment(
        Guid id,
        [FromBody] ApproveAmendmentBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new ApproveContractRequestAmendmentCommand(id, body.AmountRial, body.BaleBotToken, body.BaleWalletId),
            cancellationToken));

    /// <summary>تأیید درخواست و ایجاد قرارداد</summary>
    /// <param name="idempotencyKey">کلید تشخیص درخواست تکراری.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای تأیید درخواست و ایجاد قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای تأیید درخواست و ایجاد قرارداد.</param>
    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(typeof(BaseResult<ApproveContractRequestResult>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody] ApproveBody body,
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

        var result = await mediator.Send(new ApproveContractRequestCommand(id, body.TemplateId, body.Comment), cancellationToken);
        if (key is not null)
            await idempotency.SaveAsync(user.TenantId, key, JsonSerializer.Serialize(result, ApiJson.Options), cancellationToken);
        return Ok(result);
    }

    /// <summary>تکمیل بررسی درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای تکمیل بررسی درخواست قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای تکمیل بررسی درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/complete-review")]
    [ProducesResponseType(typeof(BaseResult<ApproveContractRequestResult>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteReview(Guid id, [FromBody] CompleteReviewBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CompleteContractRequestReviewCommand(
            id, body.TemplateId, body.ContractStatus, body.ContentHtml, body.Comment), cancellationToken));

    /// <summary>رد درخواست قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای رد درخواست قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای رد درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new RejectContractRequestCommand(id, body.Reason), cancellationToken));

    /// <summary>لغو درخواست قرارداد</summary>
    /// <param name="body">داده‌های ورودی برای لغو درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    /// <param name="id">شناسهٔ رکورد هدف برای لغو درخواست قرارداد.</param>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(typeof(BaseResult<ContractRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CancelBody? body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CancelContractRequestCommand(id, body?.Reason), cancellationToken));
}

/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="RequiresPayment">نیاز قرارداد به پرداخت.</param>
/// <param name="PaymentResponsibility">طرف مسئول پرداخت مبلغ قرارداد.</param>
public sealed record SelectTemplateBody(Guid TemplateId, bool? RequiresPayment, PaymentResponsibility? PaymentResponsibility = null);
/// <param name="Comment">متن نظر همراه عملیات.</param>
public sealed record SubmitRequestBody(string? Comment);
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="Comment">متن نظر همراه عملیات.</param>
public sealed record ApproveBody(Guid TemplateId, string? Comment);
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="ContractStatus">وضعیت قرارداد.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="Comment">متن نظر همراه عملیات.</param>
public sealed record CompleteReviewBody(Guid TemplateId, string ContractStatus, string? ContentHtml, string? Comment);
/// <param name="Reason">دلیل انجام عملیات.</param>
public sealed record RejectBody(string Reason);
/// <param name="Reason">دلیل انجام عملیات.</param>
public sealed record CancelBody(string? Reason);
/// <param name="Body">متن محتوا.</param>
public sealed record CommentBody(string Body);
/// <param name="Values">مقادیر ثبت‌شده برای فیلدها.</param>
/// <param name="StartDate">تاریخ آغاز قرارداد.</param>
/// <param name="EndDate">تاریخ پایان قرارداد.</param>
public sealed record SaveDraftBody(
    IReadOnlyList<RequestFieldValueInput>? Values,
    string? StartDate = null,
    string? EndDate = null);
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="ChangeSummary">خلاصهٔ تغییرات نسخه.</param>
public sealed record CreateAmendmentBody(Guid? TemplateId, string? ContentHtml, string? ChangeSummary);
/// <param name="AmountRial">مبلغ پرداخت به ریال.</param>
/// <param name="BaleBotToken">توکن ربات بله برای صدور فاکتور.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record ApproveAmendmentBody(int? AmountRial, string? BaleBotToken, string? BaleWalletId);
