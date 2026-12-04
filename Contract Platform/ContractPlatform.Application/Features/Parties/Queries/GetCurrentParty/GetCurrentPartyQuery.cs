using ContractPlatform.Application.Features.Parties.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Parties.Queries.GetCurrentParty;

public sealed record GetCurrentPartyQuery : IRequest<BaseResult<CurrentPartyDto>>;
