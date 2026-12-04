using ContractPlatform.Application.Common;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.LookupParties;

public sealed record LookupPartiesQuery(
    string? Search = null,
    int? Skip = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<LookupPartiesQueryResult>>>;




public sealed record LookupPartiesQueryResult(
    Guid Id,
    string Name);