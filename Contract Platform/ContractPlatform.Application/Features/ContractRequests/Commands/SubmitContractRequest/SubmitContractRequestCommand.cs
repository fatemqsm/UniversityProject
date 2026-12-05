using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.SubmitContractRequest;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Comment">متن نظر همراه عملیات.</param>
public sealed record SubmitContractRequestCommand(Guid Id, string? Comment) : IRequest<BaseResult<ContractRequestWizardDto>>;

public sealed class SubmitContractRequestCommandHandler(
    IContractRequestRepository requests,
    ITemplateVersionRepository versions,
    ITemplateRepository templates,
    IPartyRepository parties,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<SubmitContractRequestCommand, BaseResult<ContractRequestWizardDto>>
{
    public async Task<BaseResult<ContractRequestWizardDto>> Handle(SubmitContractRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        if (!user.BelongsTo(entity.RequesterPartyId))
            throw new ForbiddenException("فقط متقاضی قرارداد می‌تواند درخواست را ارسال کند.");
        if (entity.TemplateVersionId is null)
            throw new ForbiddenException("این درخواست به قالب متصل نیست.");

        var version = await versions.GetByIdAsync(user.TenantId, entity.TemplateVersionId.Value, cancellationToken)
            ?? throw new NotFoundException("نسخه قالب یافت نشد.");

        var previous = entity.Status;
        if (!string.IsNullOrWhiteSpace(request.Comment))
        {
            user.RequireActingParty();
            entity.AddComment(user.UserId, request.Comment);
        }

        //if (entity.Status == ContractRequestStatus.MoreInfoRequested)
        //    entity.ResubmitAfterMoreInfo(version);
        entity.SubmitDraft(version);

        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractRequestSubmitted,
            AuditEntityType.ContractRequest,
            entity.Id,
            previousStatus: previous,
            newStatus: entity.Status,
            data: new { entity.TemplateVersionId },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(await RequestWizardFactory.Create(entity, db, templates, versions, parties, user, cancellationToken));
    }
}
