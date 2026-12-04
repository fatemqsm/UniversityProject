using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.GetAllPartyTypes;

public sealed record GetAllPartyTypesQuery : IRequest<BaseResult<IReadOnlyList<PartyTypeDto>>>;
