using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateById;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetContractTemplateByIdQuery(Guid Id) : IRequest<BaseResult<ContractTemplateDetailDto>>;

public sealed class GetContractTemplateByIdQueryHandler(
    ITemplateRepository templates,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<GetContractTemplateByIdQuery, BaseResult<ContractTemplateDetailDto>>
{
    public async Task<BaseResult<ContractTemplateDetailDto>> Handle(GetContractTemplateByIdQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanView(user, template);

        // UI flags only; each command checks again.
        var canEdit = TemplateAccess.CanEdit(user, template) && user.Has(PermissionCatalog.TemplatesUpdate);
        var canClone = user.Has(PermissionCatalog.TemplatesCreate)
            && template.Scope == TemplateScope.Global && template.Status == TemplateStatus.Published;

        var version = canEdit
            ? template.CurrentDraft() ?? template.CurrentPublished()
            : template.CurrentPublished() ?? template.CurrentDraft();

        var ownerName = await db.Parties.AsNoTracking()
            .Where(p => p.Id == template.OwnerPartyId)
            .Select(p => p.Name)
            .FirstOrDefaultAsync(cancellationToken);

        return BaseResult.Ok(TemplateDtoMapper.ToDetail(
            template,
            ownerName,
            canEdit && template.Status != TemplateStatus.Archived,
            canEdit && template.Status != TemplateStatus.Archived,
            canEdit && template.Status != TemplateStatus.Archived,
            canClone,
            version is null ? null : TemplateDtoMapper.MapVersion(version)));
    }
}
