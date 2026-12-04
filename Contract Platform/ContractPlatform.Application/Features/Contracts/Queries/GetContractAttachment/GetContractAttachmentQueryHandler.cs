using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetContractAttachment;

public sealed class GetContractAttachmentQueryHandler(
    IContractRepository contracts,
    IContractRequestRepository requests,
    IFileStorage files,
    ICurrentUser user) : IRequestHandler<GetContractAttachmentQuery, FileDownloadDto>
{
    public async Task<FileDownloadDto> Handle(GetContractAttachmentQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        ContractAccess.EnsureCanView(user, contract);
        if (contract.ContractRequestId is not Guid requestId)
            throw new NotFoundException("این قرارداد به درخواستی متصل نیست.");

        var entity = await requests.GetByIdAsync(user.TenantId, requestId, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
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
