using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.DeleteContractRequestAttachment;

public sealed class DeleteContractRequestAttachmentCommandHandler(
    IContractRequestRepository requests,
    IFileStorage files,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<DeleteContractRequestAttachmentCommand>
{
    public async Task Handle(DeleteContractRequestAttachmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.RequestId, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        var partyId = user.RequireActingPartyOn(entity.RequesterPartyId, entity.TargetPartyId);
        var attachment = entity.RemoveAttachment(request.AttachmentId, partyId);
        db.Remove(attachment);
        await db.SaveChangesAsync(cancellationToken);

        try
        {
            await files.DeleteAsync(attachment.StoragePath, CancellationToken.None);
        }
        catch
        {
            // Best-effort cleanup of the stored file after the row is gone.
        }
    }
}
