using ContractPlatform.Application.Features.ContractRequests;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.ApproveContractRequestAmendment;

public sealed record ApproveContractRequestAmendmentCommand(
    Guid Id,
    int? AmountRial,
    string? BaleBotToken,
    string? BaleWalletId) : IRequest<BaseResult<ApproveContractRequestResult>>;
