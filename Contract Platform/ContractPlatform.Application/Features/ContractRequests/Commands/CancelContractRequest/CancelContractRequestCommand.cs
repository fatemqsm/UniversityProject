using ContractPlatform.Application.Features.ContractRequests;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CancelContractRequest;

public sealed record CancelContractRequestCommand(Guid Id, string? Reason) : IRequest<BaseResult<ContractRequestDto>>;
