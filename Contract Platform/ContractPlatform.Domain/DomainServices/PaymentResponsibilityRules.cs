using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.DomainServices;

public static class PaymentResponsibilityRules
{
    public static PaymentResponsibility Normalize(
        bool requiresPayment,
        bool requesterManagesContract,
        PaymentResponsibility? requested,
        PaymentResponsibility current = PaymentResponsibility.Requester)
    {
        if (requested is { } value && value is not (PaymentResponsibility.Requester or PaymentResponsibility.TargetParty))
            throw new DomainException("payment.responsibility.invalid", "مسئولیت پرداخت نامعتبر است.");

        if (!requiresPayment || !requesterManagesContract)
        {
            if (requested == PaymentResponsibility.TargetParty)
                throw new DomainException(
                    "payment.responsibility.not.allowed",
                    "تعیین پرداخت توسط طرف قرارداد فقط وقتی مجاز است که مدیریت با متقاضی باشد و قرارداد مشمول پرداخت باشد.");
            return PaymentResponsibility.Requester;
        }

        return requested ?? current;
    }

    public static Guid PayerPartyId(Guid requesterPartyId, Guid targetPartyId, PaymentResponsibility responsibility)
        => responsibility == PaymentResponsibility.TargetParty ? targetPartyId : requesterPartyId;

    public static Guid PayeePartyId(Guid requesterPartyId, Guid targetPartyId, PaymentResponsibility responsibility)
        => responsibility == PaymentResponsibility.TargetParty ? requesterPartyId : targetPartyId;
}
