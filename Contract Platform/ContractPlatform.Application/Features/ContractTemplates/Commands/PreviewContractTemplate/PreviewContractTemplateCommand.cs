using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.DomainServices;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.PreviewContractTemplate;

// Read-only: renders the template with sample values.
/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record PreviewContractTemplateCommand(Guid Id) : IRequest<BaseResult<TemplatePreviewDto>>;

public sealed class PreviewContractTemplateCommandHandler(
    ITemplateRepository templates,
    ICurrentUser user) : IRequestHandler<PreviewContractTemplateCommand, BaseResult<TemplatePreviewDto>>
{
    public async Task<BaseResult<TemplatePreviewDto>> Handle(PreviewContractTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanView(user, template);
        var version = template.CurrentDraft() ?? template.CurrentPublished()
            ?? throw new NotFoundException("نسخه قالب یافت نشد.");

        var samples = version.Fields
            .OrderBy(f => f.DisplayOrder)
            .ToDictionary(
                f => f.Key,
                f => KnownTemplateFields.IsContractDateKey(f.Key)
                    ? KnownTemplateFields.SampleValue(f.Key)
                    : f.DefaultValue ?? f.Label,
                StringComparer.OrdinalIgnoreCase);
        var errors = ContractTemplatePublishValidator.Validate(version)
            .Select(m => new TemplateValidationIssueDto(m))
            .ToList();
        return BaseResult.Ok(new TemplatePreviewDto(
            version.Render(samples),
            new TemplateValidationResultDto(errors.Count == 0, errors)));
    }
}
