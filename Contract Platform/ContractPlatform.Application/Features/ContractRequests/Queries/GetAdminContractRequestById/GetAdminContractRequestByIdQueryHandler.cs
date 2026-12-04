using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetAdminContractRequestById;

public sealed class GetAdminContractRequestByIdQueryHandler(
    IAppDbContext db) : IRequestHandler<GetAdminContractRequestByIdQuery, BaseResult<AdminContractRequestDto>>
{
    public async Task<BaseResult<AdminContractRequestDto>> Handle(
        GetAdminContractRequestByIdQuery request,
        CancellationToken cancellationToken)
    {
        var item = await (
            from r in db.ContractRequests.IgnoreQueryFilters().AsNoTracking()
            join requester in db.Parties.IgnoreQueryFilters().AsNoTracking() on r.RequesterPartyId equals requester.Id
            join target in db.Parties.IgnoreQueryFilters().AsNoTracking() on r.TargetPartyId equals target.Id
            join tenant in db.Tenants.AsNoTracking() on requester.TenantId equals tenant.Id
            where r.Id == request.Id
            select new AdminContractRequestDto(
                r.Id,
                tenant.Id,
                tenant.Name,
                tenant.Code,
                r.RequesterPartyId,
                requester.Name,
                r.TargetPartyId,
                target.Name,
                r.PartyTypeContractRule.ContractType,
                r.Status.ToString(),
                r.RejectionReason,
                r.ResultingContractId,
                r.CreatedAt)
        ).FirstOrDefaultAsync(cancellationToken);

        return BaseResult.Ok(item ?? throw new NotFoundException("درخواست قرارداد یافت نشد."));
    }
}
