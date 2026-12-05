using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAudit;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetContractRequestAuditQuery(Guid Id) : IRequest<BaseResult<IReadOnlyList<AuditLogDto>>>;

public sealed class GetContractRequestAuditQueryHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<GetContractRequestAuditQuery, BaseResult<IReadOnlyList<AuditLogDto>>>
{
    public async Task<BaseResult<IReadOnlyList<AuditLogDto>>> Handle(GetContractRequestAuditQuery request, CancellationToken cancellationToken)
    {
        var requestEntity = await db.ContractRequests.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        user.EnsureCanView(
            Domain.PermissionCatalog.ContractRequestsViewAll, requestEntity.RequesterPartyId, requestEntity.TargetPartyId);

        return BaseResult.Ok<IReadOnlyList<AuditLogDto>>(await db.AuditLogs.AsNoTracking()
            .Where(a => a.TenantId == user.TenantId && a.EntityType == AuditEntityType.ContractRequest && a.EntityId == request.Id)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AuditLogDto(
                a.Id, AuditText.Action(a.Action), a.EntityType.ToString(), a.UserId, a.ContractId, a.VersionNumber,
                AuditText.Status(a.PreviousStatus), AuditText.Status(a.NewStatus), a.CreatedAt))
            .ToListAsync(cancellationToken));
    }
}
