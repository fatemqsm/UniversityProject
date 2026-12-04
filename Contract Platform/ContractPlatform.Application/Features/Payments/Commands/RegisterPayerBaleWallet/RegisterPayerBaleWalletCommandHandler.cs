using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Application.Features.Payments;
using ContractPlatform.Application.Features.Payments.Dtos;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.Payments.Commands.RegisterPayerBaleWallet;

public sealed class RegisterPayerBaleWalletCommandHandler(
    IContractRepository contracts,
    IContractPaymentRepository payments,
    IPartyRepository parties,
    IAppDbContext db,
    IBaleBotClient bale,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<RegisterPayerBaleWalletCommand, BaseResult<ContractPaymentDto>>
{
    public async Task<BaseResult<ContractPaymentDto>> Handle(RegisterPayerBaleWalletCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        if (!user.BelongsTo(contract.PaymentPayerPartyId))
            throw new ForbiddenException("فقط طرف پرداخت‌کننده می‌تواند توکن بله خود را هنگام پرداخت ثبت کند.");
        if (contract.Status != ContractStatus.PendingPayment)
            throw new DomainException("payment.contract.not.payable", "ثبت توکن بله پرداخت فقط در انتظار پرداخت مجاز است.");

        var (payer, payee) = await ContractPaymentIssue.LoadPartiesAsync(
            contract, parties, user.TenantId, cancellationToken);
        payer.EnsureBaleWallet(request.BaleWalletId);
        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.PartyBaleWalletRegistered,
            AuditEntityType.Party,
            payer.Id,
            contract.Id,
            data: new { Role = "Payer" },
            cancellationToken: cancellationToken);

        var payment = await payments.GetLatestByContractIdAsync(user.TenantId, contract.Id, cancellationToken);
        return BaseResult.Ok(await ContractPaymentMapping.ToDtoAsync(contract, payment, payer, payee, user, bale, cancellationToken));
    }
}
