using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypeContractRules.Dtos;
using ContractPlatform.Application.Features.PartyTypes;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Commands.CreatePartyTypeContractRule;

public sealed class CreatePartyTypeContractRuleCommandHandler(
    IAppDbContext db) : IRequestHandler<CreatePartyTypeContractRuleCommand, BaseResult<PartyTypeContractRuleDto>>
{
    public async Task<BaseResult<PartyTypeContractRuleDto>> Handle(
        CreatePartyTypeContractRuleCommand request,
        CancellationToken cancellationToken)
    {
        var from = await GetActiveTrackedAsync(request.TenantId, request.FromPartyTypeId, cancellationToken);
        var to = await GetActiveTrackedAsync(request.TenantId, request.ToPartyTypeId, cancellationToken);
        if (from.Id == to.Id)
            throw new DomainException("partytypecontractrule.same", "نوع مبدأ و مقصد نمی‌توانند یکسان باشند.");

        var exists = await db.PartyTypeContractRules.IgnoreQueryFilters().AsNoTracking()
            .AnyAsync(
                r => r.TenantId == request.TenantId && r.FromPartyTypeId == from.Id && r.ToPartyTypeId == to.Id,
                cancellationToken);
        if (exists)
            throw new DomainException("partytypecontractrule.exists", "این قانون قبلاً ثبت شده است.");

        var rule = PartyTypeContractRule.Create(from, to, request.ContractType);
        db.Add(rule);
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(new PartyTypeContractRuleDto(rule.Id, PartyTypeDto.From(from), PartyTypeDto.From(to), rule.ContractType));
    }

    // Tracked, because the new rule references the instances as navigations.
    private async Task<PartyType> GetActiveTrackedAsync(Guid tenantId, int id, CancellationToken cancellationToken)
    {
        var type = await PartyTypeResolver.OfTenant(db, tenantId)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");
        type.EnsureActive();
        return type;
    }
}
