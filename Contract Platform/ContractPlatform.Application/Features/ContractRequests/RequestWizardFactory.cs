using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Application.Features.ContractTemplates;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests;

internal static class RequestWizardFactory
{
    public static async Task<ContractRequestWizardDto> Create(
        ContractRequest entity,
        IAppDbContext db,
        ITemplateRepository templates,
        ITemplateVersionRepository versions,
        IPartyRepository parties,
        ICurrentUser user,
        CancellationToken cancellationToken)
    {
        var requester = await parties.GetByIdAsync(user.TenantId, entity.RequesterPartyId, cancellationToken)
            ?? throw new NotFoundException("متقاضی قرارداد یافت نشد.");
        var target = await parties.GetByIdAsync(user.TenantId, entity.TargetPartyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد یافت نشد.");

        var amendmentStatus = await LoadAmendmentStatus(db, entity.ResultingContractId, cancellationToken);

        ContractTemplate? template = null;
        ContractTemplateVersion? version = null;
        if (entity.TemplateId is Guid templateId && entity.TemplateVersionId is Guid versionId)
        {
            template = await templates.GetByIdAsync(user.TenantId, templateId, cancellationToken)
                ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
            version = await versions.GetByIdAsync(user.TenantId, versionId, cancellationToken)
                ?? throw new NotFoundException("نسخه قالب یافت نشد.");
        }

        var capabilities = ContractRequestAccess.Capabilities(user, entity, amendmentStatus, version);

        IReadOnlyList<ContractTemplateListItemDto> applicable = [];
        if (capabilities.CanSelectTemplate)
            applicable = await LoadApplicable(
                db,
                user.TenantId,
                requester.PartyTypeId,
                target.Id,
                cancellationToken,
                entity.RequesterManagesContract ? entity.RequesterPartyId : null);

        return RequestWizardMapper.Map(
            entity,
            requester,
            target,
            capabilities,
            applicable,
            template,
            version,
            ContractRequestAccess.CanEditAudience(user, entity, version, WizardStepAudience.Requester),
            ContractRequestAccess.CanEditAudience(user, entity, version, WizardStepAudience.Recipient));
    }

    private static async Task<string?> LoadAmendmentStatus(
        IAppDbContext db,
        Guid? contractId,
        CancellationToken cancellationToken)
    {
        if (contractId is not Guid id)
            return null;
        return await db.Contracts.AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => c.Status.ToString())
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static async Task<IReadOnlyList<ContractTemplateListItemDto>> LoadApplicable(
        IAppDbContext db,
        Guid tenantId,
        int requesterPartyTypeId,
        Guid targetPartyId,
        CancellationToken cancellationToken,
        Guid? requesterOwnerPartyId = null)
    {
        var items = await ApplicableTemplateFilter.Apply(
                ApplicableTemplateFilter.WithListIncludes(db.ContractTemplates.AsNoTracking()),
                tenantId,
                requesterPartyTypeId,
                targetPartyId,
                requesterOwnerPartyId)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

        var publishedIds = items.Where(t => t.CurrentPublishedVersionId is not null)
            .Select(t => t.CurrentPublishedVersionId!.Value).ToList();
        var versions = await db.ContractTemplateVersions.AsNoTracking()
            .Where(v => publishedIds.Contains(v.Id))
            .ToDictionaryAsync(v => v.Id, v => v.ContentHtml, cancellationToken);

        return items.Select(t => TemplateDtoMapper.ToListItem(
            t,
            t.CurrentPublishedVersionId is Guid id && versions.TryGetValue(id, out var html) ? html : null)).ToList();
    }
}
