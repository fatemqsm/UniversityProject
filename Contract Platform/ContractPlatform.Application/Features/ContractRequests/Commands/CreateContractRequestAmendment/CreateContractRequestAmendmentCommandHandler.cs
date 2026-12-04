using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CreateContractRequestAmendment;

public sealed class CreateContractRequestAmendmentCommandHandler(
    IContractRequestRepository requests,
    ITemplateRepository templates,
    ITemplateVersionRepository versions,
    IPartyRepository parties,
    IContractRepository contracts,
    IContractNumberGenerator numbers,
    IFileStorage files,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<CreateContractRequestAmendmentCommand, BaseResult<RequestAmendmentDto>>
{
    public async Task<BaseResult<RequestAmendmentDto>> Handle(
        CreateContractRequestAmendmentCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        ContractRequestAccess.EnsureEditor(user, entity, entity.RequesterManagesContract
            ? "فقط متقاضی قرارداد می‌تواند اصلاحیه ایجاد کند."
            : "فقط طرف قرارداد می‌تواند اصلاحیه ایجاد کند.");

        entity.EnsureCanCreateAmendment();
        if (entity.Status == ContractRequestStatus.Submitted)
            entity.StartReview();

        if (entity.TemplateVersionId is Guid boundVersionId)
        {
            var bound = await versions.GetByIdAsync(user.TenantId, boundVersionId, cancellationToken)
                ?? throw new NotFoundException("نسخه قالب یافت نشد.");
            entity.EnsureBothPartiesHaveCompletedInput(bound);
            entity.EnsureRequiredFieldsForAudience(bound, WizardStepAudience.Recipient);
            entity.EnsureContractDatesPresent();
        }

        var decidingPartyId = user.RequireMemberOf(entity.ContentEditorPartyId);
        var requester = await parties.GetByIdAsync(user.TenantId, entity.RequesterPartyId, cancellationToken)
            ?? throw new NotFoundException("متقاضی قرارداد یافت نشد.");
        var target = await parties.GetByIdAsync(user.TenantId, entity.TargetPartyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد یافت نشد.");

        Contract contract;
        ContractVersion version;
        if (entity.ResultingContractId is Guid existingId)
        {
            contract = await contracts.GetByIdAsync(user.TenantId, existingId, cancellationToken)
                ?? throw new NotFoundException("قرارداد اصلاحیه یافت نشد.");
            var body = await ResolveBodyAsync(entity, request, requester, target, contract.ContractNumber, cancellationToken);
            version = contract.ProposeVersion(
                body,
                decidingPartyId,
                user.UserId,
                string.IsNullOrWhiteSpace(request.ChangeSummary) ? "اصلاحیه" : request.ChangeSummary.Trim());
            ContractPeriodMapper.CopyFromRequest(entity, contract);
            await SaveVersionFileAsync(contract, version, cancellationToken);
        }
        else
        {
            var contractNumber = await numbers.NextAsync(user.TenantId, cancellationToken);
            var (templateId, templateVersionId, body) = await ResolveNewContractAsync(
                entity, request, requester, target, contractNumber, cancellationToken);
            contract = Contract.GenerateFromTemplate(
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
                openNegotiation: true,
                // payment part
                requiresPayment: false,
                // requiresPayment: entity.RequiresPayment,
                requesterManagesContract: entity.RequesterManagesContract,
                // paymentResponsibility: entity.PaymentResponsibility,
                effectiveFrom: entity.StartDate,
                effectiveTo: entity.EndDate);
            version = contract.CurrentVersion();
            entity.AttachContract(contract.Id);
            await SaveVersionFileAsync(contract, version, cancellationToken);
            contracts.Add(contract);
        }

        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractRequestAmendmentCreated,
            AuditEntityType.ContractRequest,
            entity.Id,
            contract.Id,
            version.VersionNumber,
            data: new { contract.ContractNumber, contract.Status, version.ChangeSummary },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(new RequestAmendmentDto(
            contract.Id,
            contract.ContractNumber,
            contract.Status.ToString(),
            version.VersionNumber,
            version.Body,
            decidingPartyId,
            version.CreatedAt));
    }

    private async Task SaveVersionFileAsync(Contract contract, ContractVersion version, CancellationToken cancellationToken)
    {
        var path = $"{user.TenantId}/{contract.Id}/v{version.VersionNumber}.txt";
        try
        {
            path = await files.SaveTextAsync(path, version.Body, cancellationToken);
            contract.AttachDocument(Document.Create(
                contract.Id,
                version.Id,
                $"contract-v{version.VersionNumber}.txt",
                "text/plain",
                path,
                version.Body.Length));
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
    }

    private async Task<string> ResolveBodyAsync(
        ContractRequest entity,
        CreateContractRequestAmendmentCommand request,
        Party requester,
        Party target,
        string contractNumber,
        CancellationToken cancellationToken)
    {
        var (_, _, rendered) = await ResolveNewContractAsync(
            entity, request, requester, target, contractNumber, cancellationToken);
        return rendered;
    }

    private async Task<(Guid TemplateId, Guid? TemplateVersionId, string Body)> ResolveNewContractAsync(
        ContractRequest entity,
        CreateContractRequestAmendmentCommand request,
        Party requester,
        Party target,
        string contractNumber,
        CancellationToken cancellationToken)
    {
        var body = request.ContentHtml?.Trim();
        Guid templateId;
        Guid? templateVersionId = entity.TemplateVersionId;
        var stored = new Dictionary<string, string>(entity.FieldValueMap(), StringComparer.OrdinalIgnoreCase)
        {
            ["ContractType"] = entity.ContractType
        };

        if (string.IsNullOrWhiteSpace(body) && entity.TemplateVersionId is Guid boundVersionId)
        {
            var boundVersion = await versions.GetByIdAsync(user.TenantId, boundVersionId, cancellationToken)
                ?? throw new NotFoundException("نسخه قالب یافت نشد.");
            templateId = entity.TemplateId ?? boundVersion.TemplateId;
            var renderMap = TemplateFieldPopulator.RenderMap(boundVersion, stored, requester, target, contractNumber, entity.ContractType, entity.StartDate, entity.EndDate);
            body = boundVersion.Render(renderMap);
        }
        else if (string.IsNullOrWhiteSpace(body))
        {
            var template = await templates.GetByIdAsync(user.TenantId, request.TemplateId ?? Guid.Empty, cancellationToken)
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
        else if (entity.TemplateVersionId is Guid versionId)
        {
            var boundVersion = await versions.GetByIdAsync(user.TenantId, versionId, cancellationToken)
                ?? throw new NotFoundException("نسخه قالب یافت نشد.");
            templateId = entity.TemplateId ?? boundVersion.TemplateId;
        }
        else
        {
            var template = await templates.GetByIdAsync(user.TenantId, request.TemplateId ?? Guid.Empty, cancellationToken)
                ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
            templateId = template.Id;
        }

        ContractTemplateVersion? fillVersion = null;
        if (entity.TemplateVersionId is Guid fillVersionId)
        {
            fillVersion = await versions.GetByIdAsync(user.TenantId, fillVersionId, cancellationToken)
                ?? throw new NotFoundException("نسخه قالب یافت نشد.");
        }

        body = TemplateFieldPopulator.FillPlaceholders(
            body ?? string.Empty, fillVersion, stored, requester, target, contractNumber, entity.ContractType, entity.StartDate, entity.EndDate);

        return (templateId, templateVersionId, body);
    }
}
