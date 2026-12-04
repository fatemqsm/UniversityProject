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
    [HttpPost("search")]
    public async Task<IActionResult> Search(
        [FromBody] SearchContractRequestsQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>مشاهده جزئیات درخواست قرارداد</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestByIdQuery(id), cancellationToken));

    /// <summary>دریافت اطلاعات فرم چندمرحله‌ای درخواست قرارداد</summary>
    [HttpGet("{id:guid}/wizard")]
    public async Task<IActionResult> Wizard(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestWizardQuery(id), cancellationToken));

    /// <summary>دریافت اطلاعات مذاکره درخواست قرارداد</summary>
    [HttpGet("{id:guid}/negotiation")]
    public async Task<IActionResult> Negotiation(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestNegotiationQuery(id), cancellationToken));

    /// <summary>دریافت سوابق اقدامات درخواست قرارداد</summary>
    [HttpGet("{id:guid}/audit")]
    public async Task<IActionResult> Audit(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractRequestAuditQuery(id), cancellationToken));

    /// <summary>ایجاد درخواست قرارداد</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContractRequestCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>انتخاب قالب برای درخواست قرارداد</summary>
    [HttpPost("{id:guid}/template")]
    public async Task<IActionResult> SelectTemplate(
        Guid id,
        [FromBody] SelectTemplateBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SelectContractRequestTemplateCommand(id, body.TemplateId, body.RequiresPayment, body.PaymentResponsibility), cancellationToken));

    /// <summary>ذخیره پیش‌نویس درخواست قرارداد</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> SaveDraft(Guid id, [FromBody] SaveDraftBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SaveContractRequestDraftCommand(id, body.Values ?? [], body.StartDate, body.EndDate), cancellationToken));

    /// <summary>ارسال درخواست قرارداد برای بررسی</summary>
    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SubmitRequestBody? body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SubmitContractRequestCommand(id, body?.Comment), cancellationToken));

    /// <summary>ثبت نظر روی درخواست قرارداد</summary>
    [HttpPost("{id:guid}/comments")]
    public async Task<IActionResult> Comment(Guid id, [FromBody] CommentBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new AddContractRequestCommentCommand(id, body.Body), cancellationToken));

    /// <summary>بارگذاری پیوست درخواست قرارداد</summary>
    [HttpPost("{id:guid}/attachments")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Attach(Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null)
            throw new ForbiddenException("پرونده خالی است.");
        await using var stream = file.OpenReadStream();
        return Ok(await mediator.Send(new AddContractRequestAttachmentCommand(
            id, file.FileName, file.ContentType ?? string.Empty, stream, file.Length), cancellationToken));
    }

    /// <summary>دانلود پیوست درخواست قرارداد</summary>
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
    [HttpDelete("{id:guid}/attachments/{attachmentId:guid}")]
    public async Task<IActionResult> DeleteAttachment(Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteContractRequestAttachmentCommand(id, attachmentId), cancellationToken);
        return NoContent();
    }

    /// <summary>ایجاد اصلاحیه برای درخواست قرارداد</summary>
    [HttpPost("{id:guid}/amendments")]
    public async Task<IActionResult> CreateAmendment(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CreateAmendmentBody? body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CreateContractRequestAmendmentCommand(id, body?.TemplateId, body?.ContentHtml, body?.ChangeSummary), cancellationToken));

    /// <summary>تأیید اصلاحیه درخواست قرارداد</summary>
    [HttpPost("{id:guid}/amendments/approve")]
    public async Task<IActionResult> ApproveAmendment(
        Guid id,
        [FromBody] ApproveAmendmentBody body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(
            new ApproveContractRequestAmendmentCommand(id, body.AmountRial, body.BaleBotToken, body.BaleWalletId),
            cancellationToken));

    /// <summary>تأیید درخواست و ایجاد قرارداد</summary>
    [HttpPost("{id:guid}/approve")]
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
    [HttpPost("{id:guid}/complete-review")]
    public async Task<IActionResult> CompleteReview(Guid id, [FromBody] CompleteReviewBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CompleteContractRequestReviewCommand(
            id, body.TemplateId, body.ContractStatus, body.ContentHtml, body.Comment), cancellationToken));

    /// <summary>رد درخواست قرارداد</summary>
    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new RejectContractRequestCommand(id, body.Reason), cancellationToken));

    /// <summary>لغو درخواست قرارداد</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CancelBody? body,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CancelContractRequestCommand(id, body?.Reason), cancellationToken));
}

public sealed record SelectTemplateBody(Guid TemplateId, bool? RequiresPayment, PaymentResponsibility? PaymentResponsibility = null);
public sealed record SubmitRequestBody(string? Comment);
public sealed record ApproveBody(Guid TemplateId, string? Comment);
public sealed record CompleteReviewBody(Guid TemplateId, string ContractStatus, string? ContentHtml, string? Comment);
public sealed record RejectBody(string Reason);
public sealed record CancelBody(string? Reason);
public sealed record CommentBody(string Body);
public sealed record SaveDraftBody(
    IReadOnlyList<RequestFieldValueInput>? Values,
    string? StartDate = null,
    string? EndDate = null);
public sealed record CreateAmendmentBody(Guid? TemplateId, string? ContentHtml, string? ChangeSummary);
public sealed record ApproveAmendmentBody(int? AmountRial, string? BaleBotToken, string? BaleWalletId);
