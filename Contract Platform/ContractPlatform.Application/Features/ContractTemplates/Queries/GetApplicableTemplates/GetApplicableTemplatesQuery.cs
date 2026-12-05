using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.GetApplicableTemplates;

/// <param name="TargetPartyId">شناسهٔ طرف مقابل قرارداد.</param>
/// <param name="RequestId">شناسهٔ درخواست قرارداد.</param>
public sealed record GetApplicableTemplatesQuery(Guid TargetPartyId, Guid? RequestId = null)
    : IRequest<BaseResult<IReadOnlyList<ContractTemplateListItemDto>>>;

public sealed class GetApplicableTemplatesQueryValidator : AbstractValidator<GetApplicableTemplatesQuery>
{
    public GetApplicableTemplatesQueryValidator()
    {
        RuleFor(x => x).Must(x => x.RequestId is not null || x.TargetPartyId != Guid.Empty)
            .WithMessage("طرف قرارداد یا شناسه درخواست الزامی است.");
    }
}

public sealed class GetApplicableTemplatesQueryHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<GetApplicableTemplatesQuery, BaseResult<IReadOnlyList<ContractTemplateListItemDto>>>
{
    public async Task<BaseResult<IReadOnlyList<ContractTemplateListItemDto>>> Handle(
        GetApplicableTemplatesQuery request,
        CancellationToken cancellationToken)
    {
        int requesterPartyTypeId;
        Guid targetPartyId;
        Guid? requesterOwnerPartyId = null;

        if (request.RequestId is Guid requestId)
        {
            var contractRequest = await db.ContractRequests.AsNoTracking()
                .Where(r => r.Id == requestId)
                .Select(r => new { r.RequesterPartyId, r.TargetPartyId, r.RequesterManagesContract })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
            var editorPartyId = contractRequest.RequesterManagesContract
                ? contractRequest.RequesterPartyId
                : contractRequest.TargetPartyId;
            if (!user.BelongsTo(editorPartyId))
                throw new ForbiddenException(contractRequest.RequesterManagesContract
                    ? "فقط متقاضی قرارداد می‌تواند قالب‌های قابل انتخاب را ببیند."
                    : "فقط طرف قرارداد می‌تواند قالب‌های قابل انتخاب را ببیند.");

            requesterPartyTypeId = await db.Parties.AsNoTracking()
                .Where(p => p.Id == contractRequest.RequesterPartyId && p.TenantId == user.TenantId)
                .Select(p => p.PartyTypeId)
                .FirstOrDefaultAsync(cancellationToken);
            if (requesterPartyTypeId <= 0)
                throw new NotFoundException("سازمان متقاضی قرارداد یافت نشد.");

            targetPartyId = contractRequest.TargetPartyId;
            if (contractRequest.RequesterManagesContract)
                requesterOwnerPartyId = contractRequest.RequesterPartyId;
        }
        else
        {
            var requesterId = user.RequireActingParty();
            var requester = await db.Parties.AsNoTracking()
                .Where(p => p.Id == requesterId && p.TenantId == user.TenantId)
                .Select(p => new { p.Id, p.PartyTypeId })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("سازمان متقاضی قرارداد یافت نشد.");
            var targetCode = await db.Parties.AsNoTracking()
                .Where(p => p.Id == request.TargetPartyId && p.TenantId == user.TenantId)
                .Select(p => p.PartyType.Code)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("شرکت بیمه انتخاب‌شده یافت نشد.");
            if (targetCode != PartyTypeCodes.InsuranceCompany)
                throw new ForbiddenException("طرف قرارداد باید شرکت بیمه باشد.");

            requesterPartyTypeId = requester.PartyTypeId;
            targetPartyId = request.TargetPartyId;
        }

        var items = await ApplicableTemplateFilter.Apply(
                ApplicableTemplateFilter.WithListIncludes(db.ContractTemplates.AsNoTracking()),
                user.TenantId,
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

        return BaseResult.Ok<IReadOnlyList<ContractTemplateListItemDto>>(items.Select(t => TemplateDtoMapper.ToListItem(
            t,
            t.CurrentPublishedVersionId is Guid id && versions.TryGetValue(id, out var html) ? html : null)).ToList());
    }
}
