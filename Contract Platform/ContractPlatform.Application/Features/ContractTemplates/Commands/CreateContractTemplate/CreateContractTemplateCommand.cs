using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Application.Features.PartyTypes;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.CreateContractTemplate;

/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="PartyTypeIds">شناسه‌های انواع طرف قرارداد برای فیلتر نتایج.</param>
/// <param name="Scope">دامنهٔ دسترسی یا کاربرد.</param>
public sealed record CreateContractTemplateCommand(
    string Name,
    string? Description,
    IReadOnlyList<int> PartyTypeIds,
    TemplateScope? Scope) : IRequest<BaseResult<ContractTemplateDetailDto>>;

public sealed class CreateContractTemplateCommandValidator : AbstractValidator<CreateContractTemplateCommand>
{
    public CreateContractTemplateCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.PartyTypeIds).NotEmpty();
        RuleForEach(x => x.PartyTypeIds).GreaterThan(0);
    }
}

public sealed class CreateContractTemplateCommandHandler(IAppDbContext db, ITemplateRepository templates, ICurrentUser user)
    : IRequestHandler<CreateContractTemplateCommand, BaseResult<ContractTemplateDetailDto>>
{
    public async Task<BaseResult<ContractTemplateDetailDto>> Handle(CreateContractTemplateCommand request, CancellationToken cancellationToken)
    {
        // The template always belongs to the creator's party; a Global one also needs Templates.ManageGlobal.
        var scope = request.Scope ?? TemplateScope.Organization;
        if (scope == TemplateScope.Global && !user.Has(PermissionCatalog.TemplatesManageGlobal))
            throw new ForbiddenException("ایجاد قالب سراسری نیازمند دسترسی مدیریت قالب‌های سراسری است.");
        var ownerId = user.RequireActingParty();

        var partyTypes = await PartyTypeResolver.GetActiveManyAsync(db, request.PartyTypeIds, cancellationToken);
        var template = ContractTemplate.CreateDraft(
            request.Name, request.Description, partyTypes.Select(t => t.Id).ToList(), scope, ownerId, user.UserId);
        await templates.AddAndSaveAsync(template, cancellationToken);

        var version = template.CurrentDraft()!;
        return BaseResult.Ok(TemplateDtoMapper.ToDetail(
            template, null, true, true, true, false, TemplateDtoMapper.MapVersion(version), partyTypes));
    }
}
