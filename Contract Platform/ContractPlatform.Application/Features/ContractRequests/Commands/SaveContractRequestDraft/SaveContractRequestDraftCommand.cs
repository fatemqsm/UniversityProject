using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.SaveContractRequestDraft;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Values">مقادیر ثبت‌شده برای فیلدها.</param>
/// <param name="StartDate">تاریخ آغاز قرارداد.</param>
/// <param name="EndDate">تاریخ پایان قرارداد.</param>
public sealed record SaveContractRequestDraftCommand(
    Guid Id,
    IReadOnlyList<RequestFieldValueInput> Values,
    string? StartDate = null,
    string? EndDate = null) : IRequest<BaseResult<ContractRequestWizardDto>>;

public sealed class SaveContractRequestDraftCommandValidator : AbstractValidator<SaveContractRequestDraftCommand>
{
    public SaveContractRequestDraftCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.StartDate)
            .Must(value => ContractDateRules.TryParse(value, out _))
            .When(x => x.StartDate is not null)
            .WithMessage("تاریخ شروع نامعتبر است.");
        RuleFor(x => x.EndDate)
            .Must(value => ContractDateRules.TryParse(value, out _))
            .When(x => x.EndDate is not null)
            .WithMessage("تاریخ پایان نامعتبر است.");
    }
}

public sealed class SaveContractRequestDraftCommandHandler(
    IContractRequestRepository requests,
    ITemplateVersionRepository versions,
    IPartyRepository parties,
    ITemplateRepository templates,
    IContractRepository contracts,
    IAppDbContext db,
    IAuditLogger audit,
    ICurrentUser user) : IRequestHandler<SaveContractRequestDraftCommand, BaseResult<ContractRequestWizardDto>>
{
    public async Task<BaseResult<ContractRequestWizardDto>> Handle(SaveContractRequestDraftCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        // Which side may edit what (and with which permission) is decided below by ContractRequestAccess.
        user.EnsureMemberOfAny(entity.RequesterPartyId, entity.TargetPartyId);
        if (entity.TemplateVersionId is null)
            throw new ForbiddenException("این درخواست به قالب متصل نیست.");

        var version = await versions.GetByIdAsync(user.TenantId, entity.TemplateVersionId.Value, cancellationToken)
            ?? throw new NotFoundException("نسخه قالب یافت نشد.");
        var canEditDates = ContractRequestAccess.CanEditContractDates(user, entity);
        var canEditRecipient = ContractRequestAccess.CanEditAudience(user, entity, version, WizardStepAudience.Recipient);
        var canEditRequester = ContractRequestAccess.CanEditAudience(user, entity, version, WizardStepAudience.Requester);
        if (!canEditDates && !canEditRecipient && !canEditRequester)
            throw new ForbiddenException("این درخواست در وضعیت قابل ویرایش نیست.");

        var previous = entity.Status;
        if ((canEditRecipient || canEditRequester) && request.Values is { Count: > 0 })
        {
            var audience = canEditRecipient ? WizardStepAudience.Recipient : WizardStepAudience.Requester;
            var values = request.Values.ToDictionary(v => v.Key, v => v.Value, StringComparer.OrdinalIgnoreCase);
            entity.ApplyUserInputValues(version, values, enforceRequired: false, audience);
        }

        if (canEditDates && (request.StartDate is not null || request.EndDate is not null))
        {
            var start = request.StartDate is null ? entity.StartDate : ContractDateRules.Parse(request.StartDate);
            var end = request.EndDate is null ? entity.EndDate : ContractDateRules.Parse(request.EndDate);
            entity.SetContractDates(start, end);
            if (entity.StartDate is not null && entity.EndDate is not null && entity.ResultingContractId is Guid contractId)
            {
                var contract = await contracts.GetByIdAsync(user.TenantId, contractId, cancellationToken);
                if (contract is not null)
                    ContractPeriodMapper.CopyFromRequest(entity, contract);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        if (entity.Status != previous)
        {
            await audit.WriteAsync(
                AuditAction.ContractRequestStatusChanged,
                AuditEntityType.ContractRequest,
                entity.Id,
                previousStatus: previous,
                newStatus: entity.Status,
                cancellationToken: cancellationToken);
        }

        return BaseResult.Ok(await RequestWizardFactory.Create(entity, db, templates, versions, parties, user, cancellationToken));
    }
}
