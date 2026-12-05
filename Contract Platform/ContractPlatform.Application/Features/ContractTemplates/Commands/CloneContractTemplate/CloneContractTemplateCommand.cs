using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.CloneContractTemplate;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record CloneContractTemplateCommand(Guid Id) : IRequest<BaseResult<ContractTemplateDetailDto>>;

public sealed class CloneContractTemplateCommandHandler(
    ITemplateRepository templates,
    ICurrentUser user) : IRequestHandler<CloneContractTemplateCommand, BaseResult<ContractTemplateDetailDto>>
{
    public async Task<BaseResult<ContractTemplateDetailDto>> Handle(CloneContractTemplateCommand request, CancellationToken cancellationToken)
    {
        var source = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanView(user, source);
        if (source.Scope != TemplateScope.Global || source.Status != TemplateStatus.Published)
            throw new ForbiddenException("فقط قالب سراسری منتشرشده قابل نسخه‌برداری است.");

        // The copy is an Organization template of the caller's party.
        var ownerId = user.RequireActingParty();

        var clone = source.CloneToOrganization(ownerId, user.UserId);
        await templates.AddAndSaveAsync(clone, cancellationToken);
        var version = clone.CurrentDraft()!;
        var sourceTypes = source.ApplicablePartyTypes.Select(x => x.PartyType).Where(t => t is not null).ToList();
        if (sourceTypes.Count == 0 && source.PartyType is not null)
            sourceTypes.Add(source.PartyType);
        return BaseResult.Ok(TemplateDtoMapper.ToDetail(
            clone, null, true, true, true, false, TemplateDtoMapper.MapVersion(version), sourceTypes));
    }
}
