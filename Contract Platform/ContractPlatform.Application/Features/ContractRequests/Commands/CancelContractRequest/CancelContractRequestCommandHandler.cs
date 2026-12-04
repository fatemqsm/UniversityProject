using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CancelContractRequest;

public sealed class CancelContractRequestCommandHandler(
    IContractRequestRepository requests,
    IContractRepository contracts,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<CancelContractRequestCommand, BaseResult<ContractRequestDto>>
{
    public async Task<BaseResult<ContractRequestDto>> Handle(CancelContractRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");

        if (!user.BelongsTo(entity.RequesterPartyId))
            throw new ForbiddenException("فقط متقاضی قرارداد می‌تواند این درخواست را لغو کند.");

        var decidingPartyId = user.RequireMemberOf(entity.RequesterPartyId);
        var previous = entity.Status;
        entity.Cancel(request.Reason);

        if (entity.ResultingContractId is Guid contractId)
        {
            var contract = await contracts.GetByIdAsync(user.TenantId, contractId, cancellationToken);
            if (contract is not null &&
                contract.Status is ContractStatus.DraftGenerated or ContractStatus.Negotiation)
            {
                contract.Cancel(decidingPartyId);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractRequestCancelled,
            AuditEntityType.ContractRequest,
            entity.Id,
            previousStatus: previous,
            newStatus: ContractRequestStatus.Cancelled,
            data: new { request.Reason, DecidedByPartyId = decidingPartyId },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(await (
            from r in db.ContractRequests.AsNoTracking()
            join requester in db.Parties.AsNoTracking() on r.RequesterPartyId equals requester.Id
            join target in db.Parties.AsNoTracking() on r.TargetPartyId equals target.Id
            where r.Id == entity.Id
            select new ContractRequestDto(
                r.Id, r.RequesterPartyId, requester.Name, r.TargetPartyId, target.Name,
                r.PartyTypeContractRule.ContractType, r.Status.ToString(), r.RejectionReason,
                r.ResultingContractId, r.CreatedAt, r.TemplateId, r.TemplateVersionId, r.RequiresPayment, r.RequesterManagesContract, r.PaymentResponsibility)
        ).SingleAsync(cancellationToken));
    }
}
