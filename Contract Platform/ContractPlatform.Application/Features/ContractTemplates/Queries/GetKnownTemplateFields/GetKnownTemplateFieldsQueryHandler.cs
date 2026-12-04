using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Enums;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.GetKnownTemplateFields;

public sealed class GetKnownTemplateFieldsQueryHandler
    : IRequestHandler<GetKnownTemplateFieldsQuery, BaseResult<IReadOnlyList<KnownTemplateFieldDto>>>
{
    public Task<BaseResult<IReadOnlyList<KnownTemplateFieldDto>>> Handle(
        GetKnownTemplateFieldsQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<KnownTemplateFieldDto> items = KnownTemplateFields.All
            .Where(field => field.Source == TemplateFieldSource.System)
            .Select(field => new KnownTemplateFieldDto(
                field.Key,
                field.Source.ToString(),
                field.FieldType.ToString(),
                field.Label,
                field.Category))
            .ToList();
        return Task.FromResult(BaseResult.Ok(items));
    }
}
