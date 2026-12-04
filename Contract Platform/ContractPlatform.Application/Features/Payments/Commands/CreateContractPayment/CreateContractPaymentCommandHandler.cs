using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Application.Features.Payments;
using ContractPlatform.Application.Features.Payments.Dtos;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.Payments.Commands.CreateContractPayment;

public sealed class CreateContractPaymentCommandHandler(
    IContractRepository contracts,
    IContractPaymentRepository payments,
    IPartyRepository parties,
    IAppDbContext db,
    IBaleBotClient bale,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<CreateContractPaymentCommand, BaseResult<ContractPaymentDto>>
{
    public async Task<BaseResult<ContractPaymentDto>> Handle(CreateContractPaymentCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        if (!user.BelongsTo(contract.PaymentPayeePartyId))
            throw new ForbiddenException("فقط طرف دریافت‌کننده می‌تواند صورتحساب را صادر کند.");

        var existing = await payments.GetOpenByContractIdAsync(user.TenantId, contract.Id, cancellationToken);
        if (existing is not null)
            throw new DomainException("payment.already.open", "برای این قرارداد یک پرداخت باز وجود دارد.");

        var (payer, payee) = await ContractPaymentIssue.LoadPartiesAsync(
            contract, parties, user.TenantId, cancellationToken);

        var payment = await ContractPaymentIssue.CreateInvoiceAsync(
            contract, payer, payee, request.AmountRial, request.BaleBotToken, request.BaleWalletId, user.UserId, payments, bale, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractPaymentIssued,
            AuditEntityType.ContractPayment,
            payment.Id,
            contract.Id,
            data: new { payment.AmountRial, payment.PayeeWalletId },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(await ContractPaymentMapping.ToDtoAsync(contract, payment, payer, payee, user, bale, cancellationToken));
    }
}
