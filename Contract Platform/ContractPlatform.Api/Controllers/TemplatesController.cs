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
using ContractPlatform.Application.Common;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/templates")]
public sealed class TemplatesController(IMediator mediator) : ControllerBase
{
    /// <summary>جست‌وجوی قالب‌های قرارداد</summary>
    /// <param name="query">فیلترها و تنظیمات جست‌وجوی قالب‌های قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("search")]
    [ProducesResponseType(typeof(BaseResult<PagedResult<ContractTemplateListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromBody] SearchContractTemplatesQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    /// <summary>دریافت قالب‌های قابل استفاده برای طرف انتخاب‌شده</summary>
    /// <param name="targetPartyId">شناسهٔ طرف مقابل قرارداد.</param>
    /// <param name="requestId">شناسهٔ درخواست قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("applicable")]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<ContractTemplateListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Applicable(
        [FromQuery] Guid targetPartyId,
        [FromQuery] Guid? requestId,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetApplicableTemplatesQuery(targetPartyId, requestId), cancellationToken));

    /// <summary>دریافت فهرست فیلدهای شناخته‌شده قالب قرارداد</summary>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("field-catalog")]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<KnownTemplateFieldDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> FieldCatalog(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetKnownTemplateFieldsQuery(), cancellationToken));

    /// <summary>مشاهده جزئیات قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای مشاهده جزئیات قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<ContractTemplateDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractTemplateByIdQuery(id), cancellationToken));

    /// <summary>دریافت فهرست نسخه‌های قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت فهرست نسخه‌های قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("{id:guid}/versions")]
    [ProducesResponseType(typeof(BaseResult<IReadOnlyList<TemplateVersionListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Versions(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractTemplateVersionsQuery(id), cancellationToken));

    /// <summary>مشاهده جزئیات نسخه قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای مشاهده جزئیات نسخه قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpGet("~/api/v1/template-versions/{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<TemplateVersionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> VersionById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetContractTemplateVersionByIdQuery(id), cancellationToken));

    /// <summary>ایجاد قالب قرارداد</summary>
    /// <param name="command">داده‌های ورودی برای ایجاد قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost]
    [ProducesResponseType(typeof(BaseResult<ContractTemplateDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateContractTemplateCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    /// <summary>ویرایش پیش‌نویس قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای ویرایش پیش‌نویس قالب قرارداد.</param>
    /// <param name="body">داده‌های ورودی برای ویرایش پیش‌نویس قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(BaseResult<ContractTemplateDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTemplateDraftBody body, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new UpdateContractTemplateDraftCommand(
            id, body.Name, body.Description, body.PartyTypeIds, body.ContentHtml, body.Steps, body.Fields), cancellationToken));

    /// <summary>ایجاد نسخه کپی از قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای ایجاد نسخه کپی از قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/clone")]
    [ProducesResponseType(typeof(BaseResult<ContractTemplateDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Clone(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new CloneContractTemplateCommand(id), cancellationToken));

    /// <summary>انتشار پیش‌نویس قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای انتشار پیش‌نویس قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/publish")]
    [ProducesResponseType(typeof(BaseResult<ContractTemplateDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new PublishContractTemplateCommand(id), cancellationToken));

    /// <summary>بایگانی قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای بایگانی قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/archive")]
    [ProducesResponseType(typeof(BaseResult<ContractTemplateDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ArchiveContractTemplateCommand(id), cancellationToken));

    /// <summary>فعال‌سازی قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای فعال‌سازی قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(typeof(BaseResult<ContractTemplateDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ActivateContractTemplateCommand(id), cancellationToken));

    /// <summary>دریافت پیش‌نمایش قالب قرارداد</summary>
    /// <param name="id">شناسهٔ رکورد هدف برای دریافت پیش‌نمایش قالب قرارداد.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost("{id:guid}/preview")]
    [ProducesResponseType(typeof(BaseResult<TemplatePreviewDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Preview(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new PreviewContractTemplateCommand(id), cancellationToken));
}

/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="PartyTypeIds">شناسه‌های انواع طرف قرارداد برای فیلتر نتایج.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="Steps">فهرست مراحل فرم.</param>
/// <param name="Fields">فهرست تعریف فیلدها.</param>
public sealed record UpdateTemplateDraftBody(
    string Name,
    string? Description,
    IReadOnlyList<int> PartyTypeIds,
    string ContentHtml,
    IReadOnlyList<TemplateStepInput> Steps,
    IReadOnlyList<TemplateFieldInput> Fields);
