using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.GetPartyTypes;

public sealed record GetPartyTypesQuery : IRequest<BaseResult<IReadOnlyList<PartyTypeDto>>>;
