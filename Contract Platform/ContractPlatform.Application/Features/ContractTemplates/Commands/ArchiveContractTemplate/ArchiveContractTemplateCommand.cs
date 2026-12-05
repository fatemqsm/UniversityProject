using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.ArchiveContractTemplate;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record ArchiveContractTemplateCommand(Guid Id) : IRequest<BaseResult<ContractTemplateDetailDto>>;

public sealed class ArchiveContractTemplateCommandHandler(
    ITemplateRepository templates,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<ArchiveContractTemplateCommand, BaseResult<ContractTemplateDetailDto>>
{
    public async Task<BaseResult<ContractTemplateDetailDto>> Handle(ArchiveContractTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetDefinitionAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanEdit(user, template);
        template.Archive();
        await db.SaveChangesAsync(cancellationToken);
        var version = template.CurrentPublished() ?? template.CurrentDraft();
        return BaseResult.Ok(TemplateDtoMapper.ToDetail(
            template, null, false, false, false, false, version is null ? null : TemplateDtoMapper.MapVersion(version)));
    }
}
