using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.ActivateContractTemplate;

public sealed class ActivateContractTemplateCommandHandler(
    ITemplateRepository templates,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<ActivateContractTemplateCommand, BaseResult<ContractTemplateDetailDto>>
{
    public async Task<BaseResult<ContractTemplateDetailDto>> Handle(
        ActivateContractTemplateCommand request,
        CancellationToken cancellationToken)
    {
        var template = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanEdit(user, template);
        template.Activate();
        await db.SaveChangesAsync(cancellationToken);
        var version = template.CurrentDraft() ?? template.CurrentPublished();
        var canEdit = template.Status != TemplateStatus.Archived;
        return BaseResult.Ok(TemplateDtoMapper.ToDetail(
            template,
            null,
            canEdit,
            canEdit,
            canEdit,
            template.Scope == TemplateScope.Global && template.Status == TemplateStatus.Published,
            version is null ? null : TemplateDtoMapper.MapVersion(version)));
    }
}
