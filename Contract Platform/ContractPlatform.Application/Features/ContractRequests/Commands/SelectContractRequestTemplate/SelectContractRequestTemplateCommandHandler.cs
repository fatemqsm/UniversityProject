using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.SelectContractRequestTemplate;

public sealed class SelectContractRequestTemplateCommandHandler(
    IContractRequestRepository requests,
    IContractRepository contracts,
    ITemplateRepository templates,
    ITemplateVersionRepository versions,
    IPartyRepository parties,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<SelectContractRequestTemplateCommand, BaseResult<ContractRequestWizardDto>>
{
    public async Task<BaseResult<ContractRequestWizardDto>> Handle(
        SelectContractRequestTemplateCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        ContractRequestAccess.EnsureEditor(user, entity, entity.RequesterManagesContract
            ? "فقط متقاضی قرارداد می‌تواند قالب را انتخاب کند."
            : "فقط طرف قرارداد می‌تواند قالب را انتخاب کند.");

        var requester = await parties.GetByIdAsync(user.TenantId, entity.RequesterPartyId, cancellationToken)
            ?? throw new NotFoundException("متقاضی قرارداد یافت نشد.");
        var target = await parties.GetByIdAsync(user.TenantId, entity.TargetPartyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد یافت نشد.");
        var template = await templates.GetDefinitionAsync(user.TenantId, request.TemplateId, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        var published = template.CurrentPublished()
            ?? throw new NotFoundException("نسخه منتشرشده قالب یافت نشد.");

        // payment part
        // var requiresPayment = request.RequiresPayment!.Value;
        var requiresPayment = false;
        if (entity.TemplateId is Guid boundTemplateId)
        {
            if (boundTemplateId != template.Id)
                throw new ForbiddenException("قالب این درخواست قبلاً انتخاب شده است.");
            // payment part
            entity.SetRequiresPayment(requiresPayment, request.PaymentResponsibility);
            if (entity.ResultingContractId is Guid contractId)
            {
                var contract = await contracts.GetByIdAsync(user.TenantId, contractId, cancellationToken)
                    ?? throw new NotFoundException("قرارداد یافت نشد.");
                contract.SetRequiresPayment(requiresPayment, request.PaymentResponsibility);
            }
        }
        else
        {
            entity.SelectPublishedTemplate(
                template, published, requester.PartyTypeId, target.Id, requiresPayment, request.PaymentResponsibility);

            foreach (var field in published.Fields.Where(f => f.IsActive))
                entity.SeedFieldValue(field, TemplateFieldPopulator.Resolve(field, requester, target, null));
        }

        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractRequestTemplateSelected,
            AuditEntityType.ContractRequest,
            entity.Id,
            data: new { entity.TemplateId, entity.TemplateVersionId, entity.RequiresPayment, entity.PaymentResponsibility },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(await RequestWizardFactory.Create(entity, db, templates, versions, parties, user, cancellationToken));
    }
}
