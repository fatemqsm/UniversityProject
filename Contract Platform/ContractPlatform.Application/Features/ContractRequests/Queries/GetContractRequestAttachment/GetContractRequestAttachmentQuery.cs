using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAttachment;

/// <param name="RequestId">شناسهٔ درخواست قرارداد.</param>
/// <param name="AttachmentId">شناسهٔ فایل پیوست.</param>
public sealed record GetContractRequestAttachmentQuery(Guid RequestId, Guid AttachmentId)
    : IRequest<FileDownloadDto>;
