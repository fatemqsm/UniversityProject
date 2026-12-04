using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CreateContractRequestAmendment;

public sealed record CreateContractRequestAmendmentCommand(
    Guid Id,
    Guid? TemplateId,
    string? ContentHtml,
    string? ChangeSummary) : IRequest<BaseResult<RequestAmendmentDto>>;
