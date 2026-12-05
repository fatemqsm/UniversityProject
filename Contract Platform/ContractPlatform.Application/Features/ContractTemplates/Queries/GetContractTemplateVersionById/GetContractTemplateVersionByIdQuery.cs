using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateVersionById;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetContractTemplateVersionByIdQuery(Guid Id) : IRequest<BaseResult<TemplateVersionDto>>;

public sealed class GetContractTemplateVersionByIdQueryHandler(
    ITemplateVersionRepository versions,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<GetContractTemplateVersionByIdQuery, BaseResult<TemplateVersionDto>>
{
    public async Task<BaseResult<TemplateVersionDto>> Handle(GetContractTemplateVersionByIdQuery request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("نسخه قالب یافت نشد.");
        var template = await db.ContractTemplates.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == version.TemplateId, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanView(user, template);
        return BaseResult.Ok(TemplateDtoMapper.MapVersion(version));
    }
}
