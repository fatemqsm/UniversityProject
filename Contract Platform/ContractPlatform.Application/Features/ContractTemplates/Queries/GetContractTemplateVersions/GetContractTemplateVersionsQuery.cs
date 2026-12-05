using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateVersions;

/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
public sealed record GetContractTemplateVersionsQuery(Guid TemplateId) : IRequest<BaseResult<IReadOnlyList<TemplateVersionListItemDto>>>;

public sealed class GetContractTemplateVersionsQueryHandler(
    ITemplateRepository templates,
    ICurrentUser user) : IRequestHandler<GetContractTemplateVersionsQuery, BaseResult<IReadOnlyList<TemplateVersionListItemDto>>>
{
    public async Task<BaseResult<IReadOnlyList<TemplateVersionListItemDto>>> Handle(GetContractTemplateVersionsQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetDefinitionAsync(user.TenantId, request.TemplateId, cancellationToken)
            ?? throw new NotFoundException("قالب قرارداد یافت نشد.");
        TemplateAccess.EnsureCanView(user, template);
        return BaseResult.Ok<IReadOnlyList<TemplateVersionListItemDto>>(template.Versions
            .OrderByDescending(v => v.VersionNumber)
            .Select(v => new TemplateVersionListItemDto(v.Id, v.VersionNumber, v.Status.ToString(), v.CreatedAt, v.PublishedAt))
            .ToList());
    }
}
