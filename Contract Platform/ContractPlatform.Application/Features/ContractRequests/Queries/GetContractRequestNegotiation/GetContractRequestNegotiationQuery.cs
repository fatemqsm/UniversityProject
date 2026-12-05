using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestNegotiation;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetContractRequestNegotiationQuery(Guid Id)
    : IRequest<BaseResult<ContractRequestNegotiationDto>>;

/// <param name="RequestId">شناسهٔ درخواست قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="ResultingContractId">شناسهٔ قرارداد ایجادشده از درخواست.</param>
/// <param name="Amendment">اطلاعات اصلاحیهٔ درخواست.</param>
/// <param name="Comments">فهرست نظرهای ثبت‌شده.</param>
/// <param name="Attachments">فهرست فایل‌های پیوست.</param>
/// <param name="Audit">سوابق عملیات.</param>
public sealed record ContractRequestNegotiationDto(
    Guid RequestId,
    string Status,
    Guid? ResultingContractId,
    RequestAmendmentDto? Amendment,
    IReadOnlyList<RequestCommentDto> Comments,
    IReadOnlyList<RequestAttachmentDto> Attachments,
    IReadOnlyList<ContractRequestAuditDto> Audit);

public sealed class GetContractRequestNegotiationQueryHandler(
    IContractRequestRepository requests,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<GetContractRequestNegotiationQuery, BaseResult<ContractRequestNegotiationDto>>
{
    public async Task<BaseResult<ContractRequestNegotiationDto>> Handle(GetContractRequestNegotiationQuery request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        ContractRequestAccess.EnsureCanView(user, entity);

        var audit = await db.AuditLogs.AsNoTracking()
            .Where(a => a.TenantId == user.TenantId && a.EntityType == AuditEntityType.ContractRequest && a.EntityId == entity.Id)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new ContractRequestAuditDto(
                a.Id, AuditText.Action(a.Action), a.EntityType.ToString(), a.UserId,
                AuditText.Status(a.PreviousStatus), AuditText.Status(a.NewStatus), a.CreatedAt))
            .ToListAsync(cancellationToken);

        var authors = await RequestCommentMapping.LoadAuthorPartiesAsync(
            db,
            entity.Comments.Select(c => c.AuthorUserId),
            cancellationToken);

        RequestAmendmentDto? amendment = null;
        if (entity.ResultingContractId is Guid contractId)
        {
            amendment = await (
                from c in db.Contracts.AsNoTracking()
                join v in db.ContractVersions.AsNoTracking() on c.CurrentVersionId equals v.Id
                where c.Id == contractId
                select new RequestAmendmentDto(
                    c.Id,
                    c.ContractNumber,
                    c.Status.ToString(),
                    v.VersionNumber,
                    v.Body,
                    v.CreatedByUser.PartyId ?? Guid.Empty,
                    v.CreatedAt)
            ).FirstOrDefaultAsync(cancellationToken);
        }

        return BaseResult.Ok(new ContractRequestNegotiationDto(
            entity.Id,
            entity.Status.ToString(),
            entity.ResultingContractId,
            amendment,
            entity.Comments.OrderBy(c => c.CreatedAt)
                .Select(c => RequestCommentMapping.ToDto(c, authors)).ToList(),
            entity.Attachments.OrderBy(a => a.CreatedAt)
                .Select(a => new RequestAttachmentDto(a.Id, a.FileName, a.ContentType, a.SizeBytes, a.UploadedByUserId, a.UploadedByUser.PartyId ?? Guid.Empty, a.CreatedAt)).ToList(),
            audit));
    }
}
