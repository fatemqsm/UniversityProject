using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CompleteContractRequestReview;

public sealed class CompleteContractRequestReviewCommandHandler(
    IContractRequestRepository requests,
    ITemplateRepository templates,
    ITemplateVersionRepository versions,
    IPartyRepository parties,
    IContractRepository contracts,
    IContractNumberGenerator numbers,
    IFileStorage files,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<CompleteContractRequestReviewCommand, BaseResult<ApproveContractRequestResult>>
{
    public async Task<BaseResult<ApproveContractRequestResult>> Handle(
        CompleteContractRequestReviewCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");

        if (!user.BelongsTo(entity.TargetPartyId))
            throw new ForbiddenException("فقط طرف قرارداد می‌تواند این درخواست را بررسی کند.");

        var requester = await parties.GetByIdAsync(user.TenantId, entity.RequesterPartyId, cancellationToken)
            ?? throw new NotFoundException("متقاضی قرارداد یافت نشد.");
        var target = await parties.GetByIdAsync(user.TenantId, entity.TargetPartyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد یافت نشد.");

        Guid templateId;
        Guid? templateVersionId = entity.TemplateVersionId;
        var contractNumber = await numbers.NextAsync(user.TenantId, cancellationToken);
        var body = request.ContentHtml?.Trim();

        if (string.IsNullOrWhiteSpace(body) && entity.TemplateVersionId is Guid boundVersionId)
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
        else if (string.IsNullOrWhiteSpace(body))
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
        else
        {
            var stored = new Dictionary<string, string>(entity.FieldValueMap(), StringComparer.OrdinalIgnoreCase)
            {
                ["ContractType"] = entity.ContractType
            };
            ContractTemplateVersion? boundVersion = null;
            if (entity.TemplateVersionId is Guid versionId)
            {
                boundVersion = await versions.GetByIdAsync(user.TenantId, versionId, cancellationToken)
                    ?? throw new NotFoundException("نسخه قالب یافت نشد.");
                templateId = entity.TemplateId ?? boundVersion.TemplateId;
            }
            else
            {
                var template = await templates.GetByIdAsync(user.TenantId, request.TemplateId, cancellationToken)
                    ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
                templateId = template.Id;
            }

            body = TemplateFieldPopulator.FillPlaceholders(
                body, boundVersion, stored, requester, target, contractNumber, entity.ContractType, entity.StartDate, entity.EndDate);
        }

        if (entity.TemplateVersionId is not null)
            entity.EnsureContractDatesPresent();

        var outcome = Enum.Parse<ContractStatus>(request.ContractStatus, true);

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
            openNegotiation: false,
            // payment part
            requiresPayment: false,
            // requiresPayment: entity.RequiresPayment,
            requesterManagesContract: entity.RequesterManagesContract,
            // paymentResponsibility: entity.PaymentResponsibility,
            effectiveFrom: entity.StartDate,
            effectiveTo: entity.EndDate);
        contract.ApplyReviewOutcome(decidingPartyId, outcome);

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
            new { contract.ContractNumber, TemplateId = templateId, TemplateVersionId = templateVersionId, outcome, request.Comment },
            cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractCreated,
            AuditEntityType.Contract,
            contract.Id,
            contract.Id,
            1,
            data: new { contract.ContractNumber, TemplateVersionId = templateVersionId, Status = contract.Status.ToString() },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(new ApproveContractRequestResult(entity.Id, contract.Id, contract.ContractNumber));
    }
}
