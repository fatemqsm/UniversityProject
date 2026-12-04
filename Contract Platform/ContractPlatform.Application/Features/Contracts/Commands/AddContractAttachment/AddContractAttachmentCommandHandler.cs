using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Commands.AddContractAttachment;

public sealed class AddContractAttachmentCommandHandler(
    IContractRepository contracts,
    IContractRequestRepository requests,
    IFileStorage files,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<AddContractAttachmentCommand, BaseResult<RequestAttachmentDto>>
{
    public async Task<BaseResult<RequestAttachmentDto>> Handle(AddContractAttachmentCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        ContractAccess.EnsureMember(user, contract);
        if (contract.ContractRequestId is not Guid requestId)
            throw new NotFoundException("این قرارداد به درخواستی متصل نیست.");
        if (request.SizeBytes <= 0)
            throw new ForbiddenException("پرونده خالی است.");
        if (request.SizeBytes > 10 * 1024 * 1024)
            throw new ForbiddenException("حجم پرونده نباید بیشتر از ۱۰ مگابایت باشد.");

        var entity = await requests.GetByIdAsync(user.TenantId, requestId, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        var safeName = StoredAttachmentNames.OriginalFileName(request.FileName);
        var path = StoredAttachmentNames.RequestPath(user.TenantId, entity.Id, Guid.NewGuid(), safeName);
        try
        {
            path = await files.SaveAsync(path, request.Content, cancellationToken);
            // The uploader's party is its own party; only the user is stored.
            var partyId = user.RequireActingParty();
            var attachment = entity.AddAttachment(
                user.UserId,
                safeName, request.ContentType, path, request.SizeBytes);
            await db.SaveChangesAsync(cancellationToken);
            return BaseResult.Ok(new RequestAttachmentDto(
                attachment.Id, attachment.FileName, attachment.ContentType, attachment.SizeBytes,
                attachment.UploadedByUserId, partyId, attachment.CreatedAt));
        }
        catch
        {
            try
            {
                await files.DeleteAsync(path, CancellationToken.None);
            }
            catch
            {
                // Best-effort cleanup of a newly written file.
            }
            throw;
        }
    }
}
