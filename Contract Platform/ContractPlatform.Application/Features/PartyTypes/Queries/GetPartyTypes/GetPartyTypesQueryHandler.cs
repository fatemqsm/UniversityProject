using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.GetPartyTypes;

public sealed class GetPartyTypesQueryHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<GetPartyTypesQuery, BaseResult<IReadOnlyList<PartyTypeDto>>>
{
    public async Task<BaseResult<IReadOnlyList<PartyTypeDto>>> Handle(GetPartyTypesQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.PartyTypeCode))
            return BaseResult.Ok<IReadOnlyList<PartyTypeDto>>([]);

        var code = user.PartyTypeCode;
        var asTarget = db.PartyTypeContractRules.AsNoTracking()
            .Where(r => r.ToPartyType.Code == code && r.FromPartyType.IsActive)
            .Select(r => r.FromPartyType)
            .Distinct();
        //var asSource = db.PartyTypeContractRules.AsNoTracking()
        //    .Where(r => r.FromPartyType.Code == code && r.ToPartyType.IsActive)
        //    .Select(r => r.ToPartyType);

        return BaseResult.Ok<IReadOnlyList<PartyTypeDto>>(await asTarget
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.Name)
            .Select(t => new PartyTypeDto(t.Id, t.Code, t.Name))
            .ToListAsync(cancellationToken));
    }
}
