using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.GetKnownTemplateFields;

public sealed record GetKnownTemplateFieldsQuery : IRequest<BaseResult<IReadOnlyList<KnownTemplateFieldDto>>>;
