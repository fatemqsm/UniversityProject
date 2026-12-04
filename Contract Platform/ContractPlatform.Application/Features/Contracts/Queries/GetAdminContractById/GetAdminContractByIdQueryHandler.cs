using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetAdminContractById;

// One contract of any tenant for a platform admin (System.Contracts.View): current text and signatures.
public sealed class GetAdminContractByIdQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAdminContractByIdQuery, BaseResult<AdminContractDetailDto>>
{
    public async Task<BaseResult<AdminContractDetailDto>> Handle(GetAdminContractByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await (
            from c in db.Contracts.IgnoreQueryFilters().AsNoTracking()
            join requester in db.Parties.IgnoreQueryFilters().AsNoTracking() on c.RequesterPartyId equals requester.Id
            join target in db.Parties.IgnoreQueryFilters().AsNoTracking() on c.TargetPartyId equals target.Id
            join tenant in db.Tenants.AsNoTracking() on requester.TenantId equals tenant.Id
            join version in db.ContractVersions.IgnoreQueryFilters().AsNoTracking() on c.CurrentVersionId equals version.Id
            where c.Id == request.Id
            select new
            {
                Contract = new AdminContractDto(
                    c.Id,
                    tenant.Id,
                    tenant.Name,
                    tenant.Code,
                    c.ContractNumber,
                    c.ContractType,
                    c.Status.ToString(),
                    requester.Name,
                    target.Name,
                    c.EffectiveFrom,
                    c.EffectiveTo,
                    c.CreatedAt),
                version.VersionNumber,
                version.Body
            }).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");

        var signatures = await db.Signatures.IgnoreQueryFilters().AsNoTracking()
            .Where(s => s.ContractId == request.Id)
            .OrderBy(s => s.SignedAt)
            .Select(s => new AdminContractSignatureDto(s.Party.Name, s.Status.ToString(), s.SignedAt))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new AdminContractDetailDto(item.Contract, item.VersionNumber, item.Body, signatures));
    }
}
