using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.SearchContractTemplates;

public sealed class SearchContractTemplatesQueryHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<SearchContractTemplatesQuery, BaseResult<PagedResult<ContractTemplateListItemDto>>>
{
    public async Task<BaseResult<PagedResult<ContractTemplateListItemDto>>> Handle(
        SearchContractTemplatesQuery request,
        CancellationToken cancellationToken)
    {
        // The management list: templates the caller's party owns.
        var query = db.ContractTemplates.AsNoTracking()
            .Include(t => t.PartyType)
            .Include(t => t.ApplicablePartyTypes)
                .ThenInclude(x => x.PartyType)
            .Include(t => t.OwnerParty)
            .Where(t => t.OwnerParty.Id == user.PartyId);

        if (!string.IsNullOrWhiteSpace(request.PartyTypeCode))
        {
            var code = request.PartyTypeCode.Trim();
            query = query.Where(t =>
                t.ApplicablePartyTypes.Any(x => x.PartyType.Code == code)
                || (!t.ApplicablePartyTypes.Any() && t.PartyType.Code == code));
        }

        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<TemplateStatus>(request.Status, true, out var status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(request.Scope)
            && Enum.TryParse<TemplateScope>(request.Scope, true, out var scope))
            query = query.Where(t => t.Scope == scope);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t => t.Name.Contains(term) || (t.Description != null && t.Description.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderByDescending(t => t.CreatedAt);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "name" => descending
                    ? query.OrderByDescending(t => t.Name)
                    : query.OrderBy(t => t.Name),
                "partytype" => descending
                    ? query.OrderByDescending(t => t.PartyType.Name)
                    : query.OrderBy(t => t.PartyType.Name),
                "status" => descending
                    ? query.OrderByDescending(t => t.Status)
                    : query.OrderBy(t => t.Status),
                "scope" => descending
                    ? query.OrderByDescending(t => t.Scope)
                    : query.OrderBy(t => t.Scope),
                "ownerpartyname" => descending
                    ? query.OrderByDescending(t => t.OwnerParty.Name)
                    : query.OrderBy(t => t.OwnerParty.Name),
                "updatedat" => descending
                    ? query.OrderByDescending(t => t.UpdatedAt ?? t.CreatedAt)
                    : query.OrderBy(t => t.UpdatedAt ?? t.CreatedAt),
                "createdat" => descending
                    ? query.OrderByDescending(t => t.CreatedAt)
                    : query.OrderBy(t => t.CreatedAt),
                _ => query.OrderByDescending(t => t.UpdatedAt ?? t.CreatedAt)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(t => TemplateDtoMapper.ToListItem(t)).ToList();

        return BaseResult.Ok(new PagedResult<ContractTemplateListItemDto>(dtos, total, page, pageSize));
    }
}
