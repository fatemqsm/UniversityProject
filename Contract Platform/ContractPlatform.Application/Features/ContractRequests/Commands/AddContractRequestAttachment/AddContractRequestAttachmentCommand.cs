using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.AddContractRequestAttachment;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="FileName">نام فایل.</param>
/// <param name="ContentType">نوع رسانه‌ای فایل (MIME).</param>
/// <param name="Content">محتوای فایل.</param>
/// <param name="SizeBytes">اندازهٔ فایل به بایت.</param>
public sealed record AddContractRequestAttachmentCommand(
    Guid Id,
    string FileName,
    string ContentType,
    Stream Content,
    long SizeBytes) : IRequest<BaseResult<RequestAttachmentDto>>;

public sealed class AddContractRequestAttachmentCommandHandler(
    IContractRequestRepository requests,
    IFileStorage files,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<AddContractRequestAttachmentCommand, BaseResult<RequestAttachmentDto>>
{
    public async Task<BaseResult<RequestAttachmentDto>> Handle(AddContractRequestAttachmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        user.EnsureMemberOfAny(entity.RequesterPartyId, entity.TargetPartyId);
        if (request.SizeBytes <= 0)
            throw new ForbiddenException("پرونده خالی است.");
        if (request.SizeBytes > 10 * 1024 * 1024)
            throw new ForbiddenException("حجم پرونده نباید بیشتر از ۱۰ مگابایت باشد.");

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
