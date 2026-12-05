using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Dashboard;

/// <param name="MyOpenRequests">درخواست‌های باز کاربر.</param>
/// <param name="PoolRequests">درخواست‌های موجود در صف مشترک.</param>
/// <param name="NegotiationContracts">قراردادهای در حال مذاکره.</param>
/// <param name="PendingSignatureContracts">قراردادهای در انتظار امضا.</param>
/// <param name="ActiveContracts">قراردادهای فعال.</param>
/// <param name="ExpiringSoonContracts">قراردادهای نزدیک به انقضا.</param>
public sealed record DashboardDto(
    int MyOpenRequests,
    int PoolRequests,
    int NegotiationContracts,
    int PendingSignatureContracts,
    int ActiveContracts,
    int ExpiringSoonContracts);

public sealed record GetDashboardQuery : IRequest<BaseResult<DashboardDto>>;

public sealed class GetDashboardHandler(IAppDbContext db, ICurrentUser user) : IRequestHandler<GetDashboardQuery, BaseResult<DashboardDto>>
{
    public async Task<BaseResult<DashboardDto>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var partyIds = user.PartyIds;

        var requests = db.ContractRequests.AsNoTracking();
        var contracts = db.Contracts.AsNoTracking();

        // Counts cover what the user may view: its parties' records, or the tenant's with ViewAll.
        if (!user.Has(PermissionCatalog.ContractRequestsViewAll))
            requests = requests.Where(r => partyIds.Contains(r.RequesterPartyId) || partyIds.Contains(r.TargetPartyId));
        if (!user.Has(PermissionCatalog.ContractsViewAll))
            contracts = contracts.Where(c => partyIds.Contains(c.RequesterPartyId) || partyIds.Contains(c.TargetPartyId));

        var myOpen = await requests.CountAsync(
            r => partyIds.Contains(r.RequesterPartyId) &&
                 (r.Status == ContractRequestStatus.Submitted ||
                  r.Status == ContractRequestStatus.UnderReview ||
                  r.Status == ContractRequestStatus.AwaitingRequesterInfo),
            cancellationToken);

        var pool = await requests.CountAsync(
            r => partyIds.Contains(r.TargetPartyId) &&
                 (r.Status == ContractRequestStatus.Submitted ||
                  r.Status == ContractRequestStatus.UnderReview ||
                  r.Status == ContractRequestStatus.AwaitingRequesterInfo),
            cancellationToken);

        var negotiation = await contracts.CountAsync(c => c.Status == ContractStatus.Negotiation, cancellationToken);
        var pendingSign = await contracts.CountAsync(
            c =>
                // payment part
                // c.Status == ContractStatus.PendingInvoice
                // || c.Status == ContractStatus.PendingPayment
                // ||
                c.Status == ContractStatus.PendingSignature
                 || c.Status == ContractStatus.PartiallySigned,
            cancellationToken);
        var active = await contracts.CountAsync(c => c.Status == ContractStatus.Active, cancellationToken);

        var periodDates = await contracts
            .Where(c => c.EffectiveFrom != null && c.EffectiveTo != null)
            .Select(c => new { c.EffectiveFrom, c.EffectiveTo })
            .ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;
        var expiringSoon = periodDates.Count(c =>
            ContractExpirationRules.Resolve(c.EffectiveFrom, c.EffectiveTo, now) == ContractExpirationStatus.ExpiringSoon);

        return BaseResult.Ok(new DashboardDto(myOpen, pool, negotiation, pendingSign, active, expiringSoon));
    }
}
