using ContractPlatform.Application.Features.ContractRequests;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CancelContractRequest;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Reason">دلیل انجام عملیات.</param>
public sealed record CancelContractRequestCommand(Guid Id, string? Reason) : IRequest<BaseResult<ContractRequestDto>>;
