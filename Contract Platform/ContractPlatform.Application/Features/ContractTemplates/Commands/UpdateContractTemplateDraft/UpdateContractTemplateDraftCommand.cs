using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Application.Features.PartyTypes;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.UpdateContractTemplateDraft;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="PartyTypeIds">شناسه‌های انواع طرف قرارداد برای فیلتر نتایج.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="Steps">فهرست مراحل فرم.</param>
/// <param name="Fields">فهرست تعریف فیلدها.</param>
public sealed record UpdateContractTemplateDraftCommand(
    Guid Id,
    string Name,
    string? Description,
    IReadOnlyList<int> PartyTypeIds,
    string ContentHtml,
    IReadOnlyList<TemplateStepInput> Steps,
    IReadOnlyList<TemplateFieldInput> Fields) : IRequest<BaseResult<ContractTemplateDetailDto>>;

public sealed class UpdateContractTemplateDraftCommandValidator : AbstractValidator<UpdateContractTemplateDraftCommand>
{
    public UpdateContractTemplateDraftCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.PartyTypeIds).NotEmpty();
        RuleForEach(x => x.PartyTypeIds).GreaterThan(0);
        RuleForEach(x => x.Steps).ChildRules(s =>
        {
            s.RuleFor(v => v.Title).NotEmpty().MaximumLength(200);
            s.RuleFor(v => v.Audience).IsInEnum();
        });
        RuleForEach(x => x.Fields).ChildRules(f =>
        {
            f.RuleFor(v => v.Key).NotEmpty().WithMessage("کلید فیلد الزامی است.").MaximumLength(100);
            f.RuleFor(v => v.Label).NotEmpty().WithMessage("برچسب فیلد الزامی است.").MaximumLength(200);
            f.RuleFor(v => v.FieldType).IsInEnum();
            f.RuleFor(v => v.Source).IsInEnum();
        });
    }
}

public sealed class UpdateContractTemplateDraftCommandHandler(
    ITemplateRepository templates,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<UpdateContractTemplateDraftCommand, BaseResult<ContractTemplateDetailDto>>
{
    public async Task<BaseResult<ContractTemplateDetailDto>> Handle(UpdateContractTemplateDraftCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanEdit(user, template);

        var partyTypes = await PartyTypeResolver.GetActiveManyAsync(db, request.PartyTypeIds, cancellationToken);

        var draft = template.CurrentDraft();
        if (draft is not null)
            await templates.ClearDraftChildrenAsync(user.TenantId, draft.Id, cancellationToken);

        db.ClearChangeTracker();
        template = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");

        template.SaveDraftDefinition(
            request.Name,
            request.Description,
            partyTypes.Select(t => t.Id).ToList(),
            request.ContentHtml,
            TemplateAccess.MapSteps(request.Steps),
            TemplateAccess.MapFields(request.Fields),
            user.UserId);

        await db.SaveChangesAsync(cancellationToken);
        var version = template.CurrentDraft()!;
        return BaseResult.Ok(TemplateDtoMapper.ToDetail(
            template, null, true, true, true, false, TemplateDtoMapper.MapVersion(version), partyTypes));
    }
}
