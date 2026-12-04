using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetContractAttachment;

public sealed record GetContractAttachmentQuery(Guid ContractId, Guid AttachmentId)
    : IRequest<FileDownloadDto>;
