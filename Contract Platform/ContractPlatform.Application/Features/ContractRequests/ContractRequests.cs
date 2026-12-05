using System.Text.Json;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="RequesterPartyId">شناسهٔ طرف درخواست‌کننده.</param>
/// <param name="RequesterName">نام طرف درخواست‌کننده.</param>
/// <param name="TargetPartyId">شناسهٔ طرف مقابل قرارداد.</param>
/// <param name="TargetName">نام طرف مقابل قرارداد.</param>
/// <param name="ContractType">نوع قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="RejectionReason">دلیل رد درخواست.</param>
/// <param name="ResultingContractId">شناسهٔ قرارداد ایجادشده از درخواست.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="TemplateVersionId">شناسهٔ نسخهٔ قالب قرارداد.</param>
/// <param name="RequiresPayment">نیاز قرارداد به پرداخت.</param>
/// <param name="RequesterManagesContract">مسئولیت مدیریت قرارداد توسط طرف درخواست‌کننده.</param>
/// <param name="PaymentResponsibility">طرف مسئول پرداخت مبلغ قرارداد.</param>
/// <param name="Capabilities">عملیات مجاز برای کاربر در وضعیت فعلی.</param>
public sealed record ContractRequestDto(
    Guid Id,
    Guid RequesterPartyId,
    string RequesterName,
    Guid TargetPartyId,
    string TargetName,
    string ContractType,
    string Status,
    string? RejectionReason,
    Guid? ResultingContractId,
    DateTime CreatedAt,
    Guid? TemplateId = null,
    Guid? TemplateVersionId = null,
    bool RequiresPayment = false,
    bool RequesterManagesContract = false,
    PaymentResponsibility PaymentResponsibility = PaymentResponsibility.Requester,
    ContractRequestCapabilitiesDto? Capabilities = null)
{
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
}

/// <param name="TargetPartyId">شناسهٔ طرف مقابل قرارداد.</param>
/// <param name="Note">یادداشت تکمیلی.</param>
/// <param name="RequesterManagesContract">مسئولیت مدیریت قرارداد توسط طرف درخواست‌کننده.</param>
public sealed record CreateContractRequestCommand(
    Guid TargetPartyId,
    string? Note,
    bool RequesterManagesContract = false
   ) : IRequest<BaseResult<ContractRequestDto>>;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetContractRequestByIdQuery(Guid Id) : IRequest<BaseResult<ContractRequestDto>>;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="Comment">متن نظر همراه عملیات.</param>
public sealed record ApproveContractRequestCommand(Guid Id, Guid TemplateId, string? Comment) : IRequest<BaseResult<ApproveContractRequestResult>>;

/// <param name="RequestId">شناسهٔ درخواست قرارداد.</param>
/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="ContractNumber">شمارهٔ قرارداد.</param>
public sealed record ApproveContractRequestResult(Guid RequestId, Guid ContractId, string ContractNumber);

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Reason">دلیل انجام عملیات.</param>
public sealed record RejectContractRequestCommand(Guid Id, string Reason) : IRequest<BaseResult<ContractRequestDto>>;

public sealed class CreateContractRequestValidator : AbstractValidator<CreateContractRequestCommand>
{
    public CreateContractRequestValidator()
    {
        RuleFor(x => x.TargetPartyId).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(400);
    }
}

public sealed class RejectContractRequestValidator : AbstractValidator<RejectContractRequestCommand>
{
    public RejectContractRequestValidator() => RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
}

public sealed class ApproveContractRequestValidator : AbstractValidator<ApproveContractRequestCommand>
{
    public ApproveContractRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.TemplateId).NotEmpty();
    }
}

public sealed class GetContractRequestByIdHandler(
    IAppDbContext db,
    ICurrentUser user,
    IContractRequestRepository requests,
    ITemplateVersionRepository versions)
    : IRequestHandler<GetContractRequestByIdQuery, BaseResult<ContractRequestDto>>
{
    public async Task<BaseResult<ContractRequestDto>> Handle(GetContractRequestByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await (
            from r in db.ContractRequests.AsNoTracking()
            join requester in db.Parties.AsNoTracking() on r.RequesterPartyId equals requester.Id
            join target in db.Parties.AsNoTracking() on r.TargetPartyId equals target.Id
            where r.Id == request.Id
            select new ContractRequestDto(
                r.Id, r.RequesterPartyId, requester.Name, r.TargetPartyId, target.Name,
                r.PartyTypeContractRule.ContractType, r.Status.ToString(), r.RejectionReason,
                r.ResultingContractId, r.CreatedAt, r.TemplateId, r.TemplateVersionId, r.RequiresPayment, r.RequesterManagesContract, r.PaymentResponsibility)
        ).FirstOrDefaultAsync(cancellationToken);

        if (item is null)
            throw new NotFoundException("درخواست قرارداد یافت نشد.");

        var aggregate = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        ContractRequestAccess.EnsureCanView(user, aggregate);

        // Opening a submitted request starts its review, but only for the reviewing party.
        if (aggregate.Status == ContractRequestStatus.Submitted
            && user.BelongsTo(aggregate.TargetPartyId)
            && user.Has(PermissionCatalog.ContractRequestsReview))
        {
            aggregate.StartReview();
            await db.SaveChangesAsync(cancellationToken);
            item = item with { Status = ContractRequestStatus.UnderReview.ToString() };
        }

        string? amendmentStatus = null;
        if (aggregate.ResultingContractId is Guid contractId)
        {
            amendmentStatus = await db.Contracts.AsNoTracking()
                .Where(c => c.Id == contractId)
                .Select(c => c.Status.ToString())
                .FirstOrDefaultAsync(cancellationToken);
        }

        ContractTemplateVersion? version = null;
        if (aggregate.TemplateVersionId is Guid versionId)
            version = await versions.GetByIdAsync(user.TenantId, versionId, cancellationToken);

        return BaseResult.Ok(item with { Capabilities = ContractRequestAccess.Capabilities(user, aggregate, amendmentStatus, version) });
    }
}

public sealed class CreateContractRequestHandler(
    IPartyRepository parties,
    IContractRequestRepository requests,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<CreateContractRequestCommand, BaseResult<ContractRequestDto>>
{
    public async Task<BaseResult<ContractRequestDto>> Handle(CreateContractRequestCommand request, CancellationToken cancellationToken)
    {
        var requesterId = user.RequireActingParty();
        var requester = await parties.GetByIdAsync(user.TenantId, requesterId, cancellationToken)
            ?? throw new NotFoundException("متقاضی قرارداد یافت نشد.");
        var target = await parties.GetByIdAsync(user.TenantId, request.TargetPartyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد یافت نشد.");

        // Tracked: the new request references it as a navigation.
        var contractRule = await db.PartyTypeContractRules
            .FirstOrDefaultAsync(r => r.FromPartyType == requester.PartyType && r.ToPartyType == target.PartyType, cancellationToken)
            ?? throw new ForbiddenException("این نوع طرف قرارداد مجاز به عقد قرارداد با طرف انتخاب‌شده نیست.");

        if (request.RequesterManagesContract && !user.Has(PermissionCatalog.ContractRequestsManageContent))
            throw new ForbiddenException("تکمیل قرارداد توسط متقاضی نیازمند دسترسی مربوط است.");

        var entity = ContractRequest.Submit(
            requester.Id,
            target.Id,
            contractRule,
            user.UserId,
            request.Note,
            requesterManagesContract: request.RequesterManagesContract);

        requests.Add(entity);
        if (!string.IsNullOrWhiteSpace(request.Note))
        {
            user.RequireActingParty();
            var comment = entity.AddComment(user.UserId, request.Note);
        }


        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(AuditAction.ContractRequestCreated, AuditEntityType.ContractRequest, entity.Id,
            data: new { entity.ContractType, entity.RequesterPartyId, entity.TargetPartyId },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(new ContractRequestDto(
            entity.Id, requester.Id, requester.Name, target.Id, target.Name,
            entity.ContractType, entity.Status.ToString(), entity.RejectionReason,
            entity.ResultingContractId, entity.CreatedAt, entity.TemplateId, entity.TemplateVersionId, entity.RequiresPayment, entity.RequesterManagesContract, entity.PaymentResponsibility));
    }
}

public sealed class ApproveContractRequestHandler(
    IContractRequestRepository requests,
    ITemplateRepository templates,
    ITemplateVersionRepository versions,
    IPartyRepository parties,
    IContractRepository contracts,
    IContractNumberGenerator numbers,
    IFileStorage files,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<ApproveContractRequestCommand, BaseResult<ApproveContractRequestResult>>
{
    public async Task<BaseResult<ApproveContractRequestResult>> Handle(ApproveContractRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");

        if (!user.BelongsTo(entity.TargetPartyId))
            throw new ForbiddenException("فقط طرف قرارداد می‌تواند این درخواست را تأیید کند.");

        var requester = await parties.GetByIdAsync(user.TenantId, entity.RequesterPartyId, cancellationToken)
            ?? throw new NotFoundException("متقاضی قرارداد یافت نشد.");
        var target = await parties.GetByIdAsync(user.TenantId, entity.TargetPartyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد یافت نشد.");

        Guid templateId;
        Guid? templateVersionId = entity.TemplateVersionId;
        string body;
        var contractNumber = await numbers.NextAsync(user.TenantId, cancellationToken);

        if (entity.TemplateVersionId is Guid boundVersionId)
        {
            var boundVersion = await versions.GetByIdAsync(user.TenantId, boundVersionId, cancellationToken)
                ?? throw new NotFoundException("نسخه قالب یافت نشد.");
            templateId = entity.TemplateId ?? boundVersion.TemplateId;
            var stored = new Dictionary<string, string>(entity.FieldValueMap(), StringComparer.OrdinalIgnoreCase)
            {
                ["ContractType"] = entity.ContractType
            };
            var renderMap = TemplateFieldPopulator.RenderMap(boundVersion, stored, requester, target, contractNumber, entity.ContractType, entity.StartDate, entity.EndDate);
            body = boundVersion.Render(renderMap);
        }
        else
        {
            var template = await templates.GetByIdAsync(user.TenantId, request.TemplateId, cancellationToken)
                ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
            templateId = template.Id;
            body = template.Render(new Dictionary<string, string>
            {
                ["RequesterName"] = requester.Name,
                ["TargetName"] = target.Name,
                ["ContractType"] = entity.ContractType,
                ["ContractNumber"] = contractNumber
            });
        }

        if (entity.TemplateVersionId is not null)
            entity.EnsureContractDatesPresent();

        var decidingPartyId = user.RequireMemberOf(entity.TargetPartyId);
        var previousStatus = entity.Status;
        entity.Approve();

        var contract = Contract.GenerateFromTemplate(
            contractNumber,
            entity.ContractType,
            entity.RequesterPartyId,
            entity.TargetPartyId,
            templateId,
            entity.Id,
            body,
            decidingPartyId,
            user.UserId,
            templateVersionId,
            // payment part
            requiresPayment: false,
            // requiresPayment: entity.RequiresPayment,
            requesterManagesContract: entity.RequesterManagesContract,
            // paymentResponsibility: entity.PaymentResponsibility,
            effectiveFrom: entity.StartDate,
            effectiveTo: entity.EndDate);

        entity.AttachContract(contract.Id);
        var path = $"{user.TenantId}/{contract.Id}/v1.txt";
        try
        {
            path = await files.SaveTextAsync(path, body, cancellationToken);
            contract.AttachDocument(Document.Create(
                contract.Id, contract.CurrentVersionId, "contract-v1.txt", "text/plain", path, body.Length));
            contracts.Add(contract);
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            try
            {
                await files.DeleteAsync(path, CancellationToken.None);
            }
            catch
            {
                // Best-effort cleanup of a newly written file.
            }
            throw;
        }
        await audit.WriteAsync(
            AuditAction.ContractRequestApproved,
            AuditEntityType.ContractRequest,
            entity.Id,
            contract.Id,
            1,
            previousStatus,
            ContractRequestStatus.Approved,
            new { contract.ContractNumber, TemplateId = templateId, TemplateVersionId = templateVersionId, request.Comment },
            cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractCreated,
            AuditEntityType.Contract,
            contract.Id,
            contract.Id,
            1,
            data: new { contract.ContractNumber, TemplateVersionId = templateVersionId },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(new ApproveContractRequestResult(entity.Id, contract.Id, contract.ContractNumber));
    }
}

public sealed class RejectContractRequestHandler(
    IContractRequestRepository requests,
    IContractRepository contracts,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<RejectContractRequestCommand, BaseResult<ContractRequestDto>>
{
    public async Task<BaseResult<ContractRequestDto>> Handle(RejectContractRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");

        var decidingPartyId = user.RequireMemberOf(entity.TargetPartyId);
        var previous = entity.Status;
        entity.Reject(request.Reason);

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
        await audit.WriteAsync(AuditAction.ContractRequestRejected, AuditEntityType.ContractRequest, entity.Id,
            previousStatus: previous,
            newStatus: ContractRequestStatus.Rejected,
            data: new { request.Reason, DecidedByPartyId = decidingPartyId },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(await Map(db, user.TenantId, entity.Id, cancellationToken));
    }

    private static async Task<ContractRequestDto> Map(IAppDbContext db, Guid tenantId, Guid id, CancellationToken ct)
        => await (
            from r in db.ContractRequests.AsNoTracking()
            join requester in db.Parties.AsNoTracking() on r.RequesterPartyId equals requester.Id
            join target in db.Parties.AsNoTracking() on r.TargetPartyId equals target.Id
            where r.Id == id
            select new ContractRequestDto(
                r.Id, r.RequesterPartyId, requester.Name, r.TargetPartyId, target.Name,
                r.PartyTypeContractRule.ContractType, r.Status.ToString(), r.RejectionReason,
                r.ResultingContractId, r.CreatedAt, r.TemplateId, r.TemplateVersionId, r.RequiresPayment, r.RequesterManagesContract, r.PaymentResponsibility)
        ).SingleAsync(ct);
}
