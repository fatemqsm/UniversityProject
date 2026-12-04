using ContractPlatform.Application.Features.ContractTemplates.Commands.ActivateContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.ArchiveContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.CloneContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.CreateContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.PreviewContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.PublishContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.UpdateContractTemplateDraft;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetApplicableTemplates;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateById;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateVersionById;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateVersions;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetKnownTemplateFields;
using ContractPlatform.Application.Features.ContractTemplates.Queries.SearchContractTemplates;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/templates")]
public sealed class TemplatesController(IMediator mediator) : ControllerBase
{
    /// <summary>جست‌وجوی قالب‌های قرارداد</summary>
    [HttpPost("search")]
    public async Task<IActionResult> Search(
        [FromBody] SearchContractTemplatesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>دریافت قالب‌های قابل استفاده برای طرف انتخاب‌شده</summary>
    [HttpGet("applicable")]
    public async Task<IActionResult> Applicable(
        [FromQuery] Guid targetPartyId,
        [FromQuery] Guid? requestId,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetApplicableTemplatesQuery(targetPartyId, requestId), cancellationToken));

    /// <summary>دریافت فهرست فیلدهای شناخته‌شده قالب قرارداد</summary>
    [HttpGet("field-catalog")]
    public async Task<IActionResult> FieldCatalog(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetKnownTemplateFieldsQuery(), cancellationToken));

    /// <summary>مشاهده جزئیات قالب قرارداد</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractTemplateByIdQuery(id), cancellationToken));

    /// <summary>دریافت فهرست نسخه‌های قالب قرارداد</summary>
    [HttpGet("{id:guid}/versions")]
    public async Task<IActionResult> Versions(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractTemplateVersionsQuery(id), cancellationToken));

    /// <summary>مشاهده جزئیات نسخه قالب قرارداد</summary>
    [HttpGet("~/api/v1/template-versions/{id:guid}")]
    public async Task<IActionResult> VersionById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractTemplateVersionByIdQuery(id), cancellationToken));

    /// <summary>ایجاد قالب قرارداد</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContractTemplateCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ویرایش پیش‌نویس قالب قرارداد</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTemplateDraftBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new UpdateContractTemplateDraftCommand(
            id, body.Name, body.Description, body.PartyTypeIds, body.ContentHtml, body.Steps, body.Fields), cancellationToken));

    /// <summary>ایجاد نسخه کپی از قالب قرارداد</summary>
    [HttpPost("{id:guid}/clone")]
    public async Task<IActionResult> Clone(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CloneContractTemplateCommand(id), cancellationToken));

    /// <summary>انتشار پیش‌نویس قالب قرارداد</summary>
    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new PublishContractTemplateCommand(id), cancellationToken));

    /// <summary>بایگانی قالب قرارداد</summary>
    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ArchiveContractTemplateCommand(id), cancellationToken));

    /// <summary>فعال‌سازی قالب قرارداد</summary>
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ActivateContractTemplateCommand(id), cancellationToken));

    /// <summary>دریافت پیش‌نمایش قالب قرارداد</summary>
    [HttpPost("{id:guid}/preview")]
    public async Task<IActionResult> Preview(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new PreviewContractTemplateCommand(id), cancellationToken));
}

public sealed record UpdateTemplateDraftBody(
    string Name,
    string? Description,
    IReadOnlyList<int> PartyTypeIds,
    string ContentHtml,
    IReadOnlyList<TemplateStepInput> Steps,
    IReadOnlyList<TemplateFieldInput> Fields);
