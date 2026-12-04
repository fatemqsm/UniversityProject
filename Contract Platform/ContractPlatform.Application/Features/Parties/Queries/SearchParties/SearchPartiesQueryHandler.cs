using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Parties.Queries.SearchParties;

public sealed class SearchPartiesQueryHandler(IAppDbContext db)
    : IRequestHandler<SearchPartiesQuery, BaseResult<PagedResult<PartyListItemDto>>>
{
    public async Task<BaseResult<PagedResult<PartyListItemDto>>> Handle(SearchPartiesQuery request, CancellationToken cancellationToken)
    {
        var query = db.Parties.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(request.PartyTypeCode))
        {
            var code = request.PartyTypeCode.Trim();
            query = query.Where(p => p.PartyType.Code == code);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.NormalizeForSearch();
            if (term.Length == 0)
            {
                var (emptyPage, emptySize) = ListPaging.Normalize(request.Page, request.PageSize);
                return BaseResult.Ok(new PagedResult<PartyListItemDto>([], 0, emptyPage, emptySize));
            }

            query = query.Where(SearchText.ContainsNormalized<Party>(
                term,
                p => p.Name));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderByDescending(p => p.CreatedAt);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "name" => descending
                    ? query.OrderByDescending(p => p.Name)
                    : query.OrderBy(p => p.Name),
                "partytype" => descending
                    ? query.OrderByDescending(p => p.PartyType.Name)
                    : query.OrderBy(p => p.PartyType.Name),
                "email" => descending
                    ? query.OrderByDescending(p => p.Users.OrderBy(u => u.CreatedAt).Select(u => u.Email).FirstOrDefault())
                    : query.OrderBy(p => p.Users.OrderBy(u => u.CreatedAt).Select(u => u.Email).FirstOrDefault()),
                _ => query.OrderBy(p => p.Name)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PartyListItemDto(
                p.Id,
                p.Name,
                new PartyTypeDto(p.PartyType.Id, p.PartyType.Code, p.PartyType.Name),
                p.Users.OrderBy(u => u.CreatedAt).Select(u => u.Email).FirstOrDefault()))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<PartyListItemDto>(items, total, page, pageSize));
    }
}
