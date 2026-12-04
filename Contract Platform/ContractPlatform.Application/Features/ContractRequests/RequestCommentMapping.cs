using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests;

internal static class RequestCommentMapping
{
    // A comment stores only its author; the party shown is the author's party.
    public static async Task<IReadOnlyDictionary<Guid, AuthorParty>> LoadAuthorPartiesAsync(
        IAppDbContext db,
        IEnumerable<Guid> authorUserIds,
        CancellationToken cancellationToken)
    {
        var ids = authorUserIds.Where(id => id != Guid.Empty).Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<Guid, AuthorParty>();

        return await db.Users.AsNoTracking()
            .Where(u => ids.Contains(u.Id) && u.PartyId != null)
            .Select(u => new { u.Id, PartyId = u.PartyId!.Value, u.Party!.Name })
            .ToDictionaryAsync(x => x.Id, x => new AuthorParty(x.PartyId, x.Name), cancellationToken);
    }

    public static RequestCommentDto ToDto(ContractRequestComment comment, IReadOnlyDictionary<Guid, AuthorParty> authors)
    {
        var party = authors.GetValueOrDefault(comment.AuthorUserId);
        return new(
            comment.Id,
            party?.PartyId ?? Guid.Empty,
            party?.PartyName ?? string.Empty,
            comment.Body,
            comment.CreatedAt);
    }

    public static async Task<RequestCommentDto> ToDtoAsync(
        IAppDbContext db,
        ContractRequestComment comment,
        CancellationToken cancellationToken)
    {
        var authors = await LoadAuthorPartiesAsync(db, [comment.AuthorUserId], cancellationToken);
        return ToDto(comment, authors);
    }

    public sealed record AuthorParty(Guid PartyId, string PartyName);
}
