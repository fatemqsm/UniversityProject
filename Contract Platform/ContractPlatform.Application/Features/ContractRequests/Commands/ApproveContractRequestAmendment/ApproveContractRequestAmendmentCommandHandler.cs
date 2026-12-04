using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
// payment part
// using ContractPlatform.Application.Features.Payments;
// using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.ApproveContractRequestAmendment;

public sealed class ApproveContractRequestAmendmentCommandHandler(
    IContractRequestRepository requests,
    IContractRepository contracts,
    IContractPaymentRepository payments,
    IPartyRepository parties,
    ITemplateVersionRepository versions,
    IContractNumberGenerator numbers,
    IFileStorage files,
    IAppDbContext db,
    IBaleBotClient bale,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<ApproveContractRequestAmendmentCommand, BaseResult<ApproveContractRequestResult>>
{
    public async Task<BaseResult<ApproveContractRequestResult>> Handle(
        ApproveContractRequestAmendmentCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        if (!user.BelongsTo(entity.TargetPartyId))
            throw new ForbiddenException("فقط طرف قرارداد می‌تواند اصلاحیه را تأیید کند.");

        ContractTemplateVersion? boundVersion = null;
        if (entity.TemplateVersionId is Guid versionId)
        {
            boundVersion = await versions.GetByIdAsync(user.TenantId, versionId, cancellationToken)
                ?? throw new NotFoundException("نسخه قالب یافت نشد.");
            entity.EnsureBothPartiesHaveCompletedInput(boundVersion);
            entity.EnsureContractDatesPresent();
        }

        var decidingPartyId = user.RequireMemberOf(entity.TargetPartyId);
        if (entity.Status == ContractRequestStatus.Submitted)
            entity.StartReview();
        // payment part
        // ContractPaymentIssue.EnsureAmountWhenPayee(
        //     user, entity.RequiresPayment, entity.PaymentPayeePartyId, request.AmountRial);

        Contract contract;
        if (entity.ResultingContractId is Guid contractId)
        {
            contract = await contracts.GetByIdAsync(user.TenantId, contractId, cancellationToken)
                ?? throw new NotFoundException("قرارداد اصلاحیه یافت نشد.");
            ContractPeriodMapper.CopyFromRequest(entity, contract);
            // payment part
            // contract.SetRequiresPayment(entity.RequiresPayment, entity.PaymentResponsibility);
            contract.SetRequiresPayment(false);
        }
        else
        {
            if (boundVersion is null || entity.TemplateId is null)
                throw new ForbiddenException("ابتدا باید قالب درخواست انتخاب شود.");

            var requester = await parties.GetByIdAsync(user.TenantId, entity.RequesterPartyId, cancellationToken)
                ?? throw new NotFoundException("متقاضی قرارداد یافت نشد.");
            var target = await parties.GetByIdAsync(user.TenantId, entity.TargetPartyId, cancellationToken)
                ?? throw new NotFoundException("طرف قرارداد یافت نشد.");
            var contractNumber = await numbers.NextAsync(user.TenantId, cancellationToken);
            var stored = new Dictionary<string, string>(entity.FieldValueMap(), StringComparer.OrdinalIgnoreCase)
            {
                ["ContractType"] = entity.ContractType
            };
            var renderMap = TemplateFieldPopulator.RenderMap(
                boundVersion, stored, requester, target, contractNumber, entity.ContractType, entity.StartDate, entity.EndDate);
            var body = TemplateFieldPopulator.FillPlaceholders(
                boundVersion.Render(renderMap), boundVersion, stored, requester, target, contractNumber, entity.ContractType, entity.StartDate, entity.EndDate);
            contract = Contract.GenerateFromTemplate(
                contractNumber,
                entity.ContractType,
                entity.RequesterPartyId,
                entity.TargetPartyId,
                entity.TemplateId.Value,
                entity.Id,
                body,
                decidingPartyId,
                user.UserId,
                boundVersion.Id,
                openNegotiation: true,
                // payment part
                requiresPayment: false,
                // requiresPayment: entity.RequiresPayment,
                requesterManagesContract: entity.RequesterManagesContract,
                // paymentResponsibility: entity.PaymentResponsibility,
                effectiveFrom: entity.StartDate,
                effectiveTo: entity.EndDate);
            entity.AttachContract(contract.Id);
            var path = $"{user.TenantId}/{contract.Id}/v1.txt";
            path = await files.SaveTextAsync(path, body, cancellationToken);
            contract.AttachDocument(Document.Create(
                contract.Id, contract.CurrentVersionId, "contract-v1.txt", "text/plain", path, body.Length));
            contracts.Add(contract);
        }

        var previousRequest = entity.Status;
        var previousContract = contract.Status;
        // payment part
        // if (contract.RequiresPayment)
        // {
        //     var existing = await payments.GetOpenByContractIdAsync(user.TenantId, contract.Id, cancellationToken);
        //     if (existing is not null)
        //         throw new DomainException("payment.already.open", "برای این قرارداد یک پرداخت باز وجود دارد.");
        // }

        entity.Approve();
        if (contract.Status == ContractStatus.DraftGenerated)
            contract.ApplyReviewOutcome(decidingPartyId, ContractStatus.Negotiation);
        contract.AcceptCurrentVersion(decidingPartyId);

        // payment part
        ContractPayment? payment = null;
        _ = payments;
        _ = bale;
        // if (contract.RequiresPayment)
        // {
        //     payment = await ContractPaymentIssue.CreateInvoiceIfCurrentUserIsPayeeAsync(
        //         contract,
        //         user,
        //         request.AmountRial,
        //         request.BaleBotToken,
        //         request.BaleWalletId,
        //         parties,
        //         payments,
        //         bale,
        //         user.TenantId,
        //         cancellationToken);
        // }

        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractRequestApproved,
            AuditEntityType.ContractRequest,
            entity.Id,
            contract.Id,
            contract.CurrentVersion().VersionNumber,
            previousRequest,
            entity.Status,
            new { contract.ContractNumber, AmendmentApproved = true, RequiresPayment = contract.RequiresPayment, AmountRial = payment?.AmountRial },
            cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractFinalized,
            AuditEntityType.Contract,
            contract.Id,
            contract.Id,
            contract.CurrentVersion().VersionNumber,
            previousContract,
            contract.Status,
            cancellationToken: cancellationToken);
        if (payment is not null)
        {
            await audit.WriteAsync(
                AuditAction.ContractPaymentIssued,
                AuditEntityType.ContractPayment,
                payment.Id,
                contract.Id,
                data: new { payment.AmountRial, payment.PayeeWalletId },
                cancellationToken: cancellationToken);
        }

        return BaseResult.Ok(new ApproveContractRequestResult(entity.Id, contract.Id, contract.ContractNumber));
    }
}
