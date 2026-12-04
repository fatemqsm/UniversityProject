using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Payments.Commands.InquireContractPayment;

public sealed class InquireContractPaymentCommandHandler(
    IContractRepository contracts,
    IContractPaymentRepository payments,
    IPartyRepository parties,
    IAppDbContext db,
    IBaleBotClient bale,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<InquireContractPaymentCommand, BaseResult<ContractPaymentDto>>
{
    public async Task<BaseResult<ContractPaymentDto>> Handle(InquireContractPaymentCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        ContractAccess.EnsureMember(user, contract);

        var payment = await payments.GetLatestByContractIdAsync(user.TenantId, contract.Id, cancellationToken)
            ?? throw new NotFoundException("پرداختی برای این قرارداد یافت نشد.");

        var payer = await parties.GetByIdAsync(user.TenantId, contract.RequesterPartyId, cancellationToken);
        var payee = await parties.GetByIdAsync(user.TenantId, contract.TargetPartyId, cancellationToken);
        var chargeId = payment.BaleChargeId ?? payment.ProviderChargeId;
        if (string.IsNullOrWhiteSpace(chargeId)
            && payment.InvoiceLink is { } link
            && link.StartsWith("test:", StringComparison.Ordinal))
            chargeId = link;
        if (!string.IsNullOrWhiteSpace(chargeId) && payment.IsOpen)
        {
            var creds = ContractPaymentBaleCredentials.For(payment, payee);
            var transaction = await bale.InquireTransactionAsync(
                chargeId,
                creds.BotToken,
                creds.ProviderToken,
                cancellationToken);
            await ContractPaymentSettlement.TryCompleteAsync(
                contract, payment, transaction,
                bale.IsTestProvider(creds.ProviderToken),
                db, audit, cancellationToken);
        }

        return BaseResult.Ok(await ContractPaymentMapping.ToDtoAsync(contract, payment, payer, payee, user, bale, cancellationToken));
    }
}
