using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.GetAllPartyTypes;

public sealed class GetAllPartyTypesQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAllPartyTypesQuery, BaseResult<IReadOnlyList<PartyTypeDto>>>
{
    public async Task<BaseResult<IReadOnlyList<PartyTypeDto>>> Handle(
        GetAllPartyTypesQuery request,
        CancellationToken cancellationToken)
        => BaseResult.Ok<IReadOnlyList<PartyTypeDto>>(await PartyTypeResolver.ListActiveAsync(db, cancellationToken));
}
