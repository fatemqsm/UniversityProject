using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractTemplates;

internal static class ApplicableTemplateFilter
{
    public static IQueryable<ContractTemplate> Apply(
        IQueryable<ContractTemplate> query,
        Guid tenantId,
        int requesterPartyTypeId,
        Guid targetPartyId,
        Guid? requesterOwnerPartyId = null)
    {
        query = query.Where(t =>
            t.OwnerParty.TenantId == tenantId
            && t.Status == TemplateStatus.Published
            && t.IsActive
            && t.CurrentPublishedVersionId != null);

        // Requester-managed: editor picks from Target's catalog and their own published templates.
        // Do not require ApplicablePartyTypes to match the requester type — insurance editors
        // own templates tagged for healthcare requesters, not for themselves.
        if (requesterOwnerPartyId is Guid editorId && editorId != Guid.Empty)
        {
            return query.Where(t =>
                t.Scope == TemplateScope.Global
                || (t.Scope == TemplateScope.Organization
                    && (t.OwnerPartyId == targetPartyId || t.OwnerPartyId == editorId)));
        }

        return query.Where(t =>
            (t.ApplicablePartyTypes.Any(x => x.PartyTypeId == requesterPartyTypeId)
                || (!t.ApplicablePartyTypes.Any() && t.PartyTypeId == requesterPartyTypeId))
            && (t.Scope == TemplateScope.Global ||
                (t.Scope == TemplateScope.Organization && t.OwnerPartyId == targetPartyId)));
    }

    public static IQueryable<ContractTemplate> WithListIncludes(IQueryable<ContractTemplate> query)
        => query
            .Include(t => t.PartyType)
            .Include(t => t.ApplicablePartyTypes)
                .ThenInclude(x => x.PartyType)
            .Include(t => t.OwnerParty);
}
