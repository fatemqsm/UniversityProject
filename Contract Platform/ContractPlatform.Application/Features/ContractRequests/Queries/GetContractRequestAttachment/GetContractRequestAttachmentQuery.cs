using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAttachment;

public sealed record GetContractRequestAttachmentQuery(Guid RequestId, Guid AttachmentId)
    : IRequest<FileDownloadDto>;
