using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetContractAttachment;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="AttachmentId">شناسهٔ فایل پیوست.</param>
public sealed record GetContractAttachmentQuery(Guid ContractId, Guid AttachmentId)
    : IRequest<FileDownloadDto>;
