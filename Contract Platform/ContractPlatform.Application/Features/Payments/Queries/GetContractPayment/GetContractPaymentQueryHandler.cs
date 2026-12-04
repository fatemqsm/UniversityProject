using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Application.Features.Payments;
using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Payments.Queries.GetContractPayment;

public sealed class GetContractPaymentQueryHandler(
    IContractRepository contracts,
    IContractPaymentRepository payments,
    IPartyRepository parties,
    IBaleBotClient bale,
    ICurrentUser user) : IRequestHandler<GetContractPaymentQuery, BaseResult<ContractPaymentDto>>
{
    public async Task<BaseResult<ContractPaymentDto>> Handle(GetContractPaymentQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        ContractAccess.EnsureCanView(user, contract);

        var payment = await payments.GetLatestByContractIdAsync(user.TenantId, contract.Id, cancellationToken);
        var (payer, payee) = await ContractPaymentIssue.LoadPartiesAsync(
            contract, parties, user.TenantId, cancellationToken);
        return BaseResult.Ok(await ContractPaymentMapping.ToDtoAsync(contract, payment, payer, payee, user, bale, cancellationToken));
    }
}
