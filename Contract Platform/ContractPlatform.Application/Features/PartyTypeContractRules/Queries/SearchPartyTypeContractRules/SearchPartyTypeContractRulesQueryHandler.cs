using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypeContractRules.Dtos;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Queries.SearchPartyTypeContractRules;

public sealed class SearchPartyTypeContractRulesQueryHandler(
    IAppDbContext db) : IRequestHandler<SearchPartyTypeContractRulesQuery, BaseResult<PagedResult<PartyTypeContractRuleDto>>>
{
    public async Task<BaseResult<PagedResult<PartyTypeContractRuleDto>>> Handle(
        SearchPartyTypeContractRulesQuery request,
        CancellationToken cancellationToken)
    {
        var query = db.PartyTypeContractRules.IgnoreQueryFilters().AsNoTracking()
            .Where(r => r.TenantId == request.TenantId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(r =>
                r.FromPartyType.Name.Contains(term) ||
                r.FromPartyType.Code.Contains(term) ||
                r.ToPartyType.Name.Contains(term) ||
                r.ToPartyType.Code.Contains(term) ||
                r.ContractType.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query
                .OrderByDescending(r => r.CreatedAt);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "frompartytype" => descending
                    ? query.OrderByDescending(r => r.FromPartyType.Name).ThenByDescending(r => r.ToPartyType.Name)
                    : query.OrderBy(r => r.FromPartyType.Name).ThenBy(r => r.ToPartyType.Name),
                "topartytype" => descending
                    ? query.OrderByDescending(r => r.ToPartyType.Name).ThenByDescending(r => r.FromPartyType.Name)
                    : query.OrderBy(r => r.ToPartyType.Name).ThenBy(r => r.FromPartyType.Name),
                _ => query
                    .OrderBy(r => r.FromPartyType.DisplayOrder)
                    .ThenBy(r => r.FromPartyType.Name)
                    .ThenBy(r => r.ToPartyType.DisplayOrder)
                    .ThenBy(r => r.ToPartyType.Name)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new PartyTypeContractRuleDto(
                r.Id,
                new PartyTypeDto(r.FromPartyType.Id, r.FromPartyType.Code, r.FromPartyType.Name),
                new PartyTypeDto(r.ToPartyType.Id, r.ToPartyType.Code, r.ToPartyType.Name),
                r.ContractType))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<PartyTypeContractRuleDto>(items, total, page, pageSize));
    }
}
