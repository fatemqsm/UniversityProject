using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.AddContractRequestComment;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Body">متن محتوا.</param>
public sealed record AddContractRequestCommentCommand(Guid Id, string Body) : IRequest<BaseResult<RequestCommentDto>>;

public sealed class AddContractRequestCommentCommandValidator : AbstractValidator<AddContractRequestCommentCommand>
{
    public AddContractRequestCommentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Body).NotEmpty().MaximumLength(4000);
    }
}

public sealed class AddContractRequestCommentCommandHandler(
    IContractRequestRepository requests,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<AddContractRequestCommentCommand, BaseResult<RequestCommentDto>>
{
    public async Task<BaseResult<RequestCommentDto>> Handle(AddContractRequestCommentCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        user.EnsureMemberOfAny(entity.RequesterPartyId, entity.TargetPartyId);
        if (entity.Status is ContractRequestStatus.Approved or ContractRequestStatus.Rejected or ContractRequestStatus.Cancelled)
            throw new ForbiddenException("پس از تأیید، رد یا انصراف امکان ثبت نظر وجود ندارد.");

        user.RequireActingParty();
        var comment = entity.AddComment(user.UserId, request.Body);
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(await RequestCommentMapping.ToDtoAsync(db, comment, cancellationToken));
    }
}
