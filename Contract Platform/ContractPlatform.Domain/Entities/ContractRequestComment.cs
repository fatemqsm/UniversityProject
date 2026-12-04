using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractRequestComment : Entity
{
    public Guid ContractRequestId { get; private set; }
    public ContractRequest ContractRequest { get; private set; } = null!;
    // The author's party is AuthorUser.Party; a user only acts for its own party.
    public Guid AuthorUserId { get; private set; }
    public User AuthorUser { get; private set; } = null!;
    public string Body { get; private set; } = string.Empty;

    private ContractRequestComment() { }

    internal static ContractRequestComment Create(
        Guid contractRequestId,
        Guid authorUserId,
        string body)
    {
        if (authorUserId == Guid.Empty)
            throw new DomainException("request.comment.author", "نویسنده نظر الزامی است.");

        return new ContractRequestComment
        {
            Id = Guid.NewGuid(),
            ContractRequestId = contractRequestId,
            AuthorUserId = authorUserId,
            Body = body.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
}
