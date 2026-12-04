using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Commands.AddContractComment;

public sealed class AddContractCommentCommandHandler(
    IContractRepository contracts,
    IContractRequestRepository requests,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<AddContractCommentCommand, BaseResult<RequestCommentDto>>
{
    public async Task<BaseResult<RequestCommentDto>> Handle(AddContractCommentCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        ContractAccess.EnsureMember(user, contract);
        if (contract.ContractRequestId is not Guid requestId)
            throw new NotFoundException("این قرارداد به درخواستی متصل نیست.");

        var entity = await requests.GetByIdAsync(user.TenantId, requestId, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        user.RequireActingParty();
        var comment = entity.AddComment(user.UserId, request.Body);
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(await RequestCommentMapping.ToDtoAsync(db, comment, cancellationToken));
    }
}
