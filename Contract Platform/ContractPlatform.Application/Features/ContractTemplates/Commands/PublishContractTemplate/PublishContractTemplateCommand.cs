using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.PublishContractTemplate;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record PublishContractTemplateCommand(Guid Id) : IRequest<BaseResult<ContractTemplateDetailDto>>;

public sealed class PublishContractTemplateCommandHandler(
    ITemplateRepository templates,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<PublishContractTemplateCommand, BaseResult<ContractTemplateDetailDto>>
{
    public async Task<BaseResult<ContractTemplateDetailDto>> Handle(PublishContractTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanEdit(user, template);
        template.Publish(user.UserId);
        await db.SaveChangesAsync(cancellationToken);
        var version = template.CurrentPublished()!;
        return BaseResult.Ok(TemplateDtoMapper.ToDetail(
            template, null, true, false, true, template.Scope == TemplateScope.Global, TemplateDtoMapper.MapVersion(version)));
    }
}
