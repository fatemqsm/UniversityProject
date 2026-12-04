using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAttachment;

public sealed class GetContractRequestAttachmentQueryHandler(
    IContractRequestRepository requests,
    IFileStorage files,
    ICurrentUser user) : IRequestHandler<GetContractRequestAttachmentQuery, FileDownloadDto>
{
    public async Task<FileDownloadDto> Handle(GetContractRequestAttachmentQuery request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.RequestId, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        ContractRequestAccess.EnsureCanView(user, entity);

        var attachment = entity.Attachments.FirstOrDefault(a => a.Id == request.AttachmentId)
            ?? throw new NotFoundException("پیوست یافت نشد.");

        if (!await files.ExistsAsync(attachment.StoragePath, cancellationToken))
            throw new NotFoundException("پرونده یافت نشد.");

        try
        {
            var stream = await files.OpenReadAsync(attachment.StoragePath, cancellationToken);
            return new FileDownloadDto(stream, attachment.ContentType, attachment.FileName);
        }
        catch (FileNotFoundException)
        {
            throw new NotFoundException("پرونده یافت نشد.");
        }
    }
}
