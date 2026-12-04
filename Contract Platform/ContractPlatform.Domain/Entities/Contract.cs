using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.DomainEvents;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class Contract : AggregateRoot
{
    public string ContractNumber { get; private set; } = string.Empty;
    public string ContractType { get; private set; } = string.Empty;
    public ContractStatus Status { get; private set; }
    public Guid RequesterPartyId { get; private set; }
    public Party RequesterParty { get; private set; } = null!;
    public Guid TargetPartyId { get; private set; }
    public Party TargetParty { get; private set; } = null!;
    public Guid? TemplateId { get; private set; }
    public ContractTemplate? Template { get; private set; }
    public Guid? TemplateVersionId { get; private set; }
    public ContractTemplateVersion? TemplateVersion { get; private set; }
    public Guid CurrentVersionId { get; private set; }
    public Guid? ContractRequestId { get; private set; }
    public ContractRequest? ContractRequest { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public bool RequiresPayment { get; private set; }
    public bool RequesterManagesContract { get; private set; }
    public PaymentResponsibility PaymentResponsibility { get; private set; } = PaymentResponsibility.Requester;

    public Guid ContentEditorPartyId => RequesterManagesContract ? RequesterPartyId : TargetPartyId;
    public Guid PaymentPayerPartyId => PaymentResponsibilityRules.PayerPartyId(RequesterPartyId, TargetPartyId, PaymentResponsibility);
    public Guid PaymentPayeePartyId => PaymentResponsibilityRules.PayeePartyId(RequesterPartyId, TargetPartyId, PaymentResponsibility);
    public string? EffectiveFrom { get; private set; }
    public string? EffectiveTo { get; private set; }

    private readonly List<ContractVersion> _versions = [];
    private readonly List<Signature> _signatures = [];
    private readonly List<Document> _documents = [];

    public IReadOnlyCollection<ContractVersion> Versions => _versions.AsReadOnly();
    public IReadOnlyCollection<Signature> Signatures => _signatures.AsReadOnly();
    public IReadOnlyCollection<Document> Documents => _documents.AsReadOnly();

    private Contract() { }

    public static Contract GenerateFromTemplate(
        string contractNumber,
        string contractType,
        Guid requesterPartyId,
        Guid targetPartyId,
        Guid templateId,
        Guid? contractRequestId,
        string body,
        Guid createdByPartyId,
        Guid createdByUserId,
        Guid? templateVersionId = null,
        bool openNegotiation = true,
        bool requiresPayment = false,
        bool requesterManagesContract = false,
        PaymentResponsibility paymentResponsibility = PaymentResponsibility.Requester,
        string? effectiveFrom = null,
        string? effectiveTo = null)
    {
        var contract = new Contract
        {
            Id = Guid.NewGuid(),
            ContractNumber = contractNumber,
            ContractType = contractType,
            Status = ContractStatus.DraftGenerated,
            RequesterPartyId = requesterPartyId,
            TargetPartyId = targetPartyId,
            TemplateId = templateId,
            TemplateVersionId = templateVersionId,
            ContractRequestId = contractRequestId,
            RequesterManagesContract = requesterManagesContract,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow
        };
        // The creating user acts for one of the two sides; only its user is stored.
        contract.EnsureParty(createdByPartyId);
        contract.ApplyPaymentSettings(requiresPayment, paymentResponsibility);
        if (!string.IsNullOrWhiteSpace(effectiveFrom) || !string.IsNullOrWhiteSpace(effectiveTo))
        {
            if (string.IsNullOrWhiteSpace(effectiveFrom) || string.IsNullOrWhiteSpace(effectiveTo))
                throw new DomainException("contract.dates.required", "تاریخ شروع و پایان قرارداد الزامی است.");
            contract.SetEffectivePeriod(effectiveFrom, effectiveTo);
        }

        var version = ContractVersion.Create(
            contract.Id, 1, body, createdByUserId, "نسخه اولیه از قالب");
        contract._versions.Add(version);
        contract.CurrentVersionId = version.Id;
        if (openNegotiation)
            contract.TransitionTo(ContractStatus.Negotiation);
        contract.Raise(new ContractCreated(contract.Id, contractNumber));
        return contract;
    }

    public void AttachDocument(Document document) => _documents.Add(document);

    public void ApplyReviewOutcome(Guid partyId, ContractStatus outcome)
    {
        EnsureParty(partyId);
        if (outcome is not (ContractStatus.DraftGenerated or ContractStatus.Negotiation or ContractStatus.PendingSignature))
            throw new DomainException("contract.review.outcome.invalid", "وضعیت انتخاب‌شده برای نتیجه بررسی نامعتبر است.");
        if (Status != ContractStatus.DraftGenerated)
            throw new DomainException("contract.review.outcome.invalid", "فقط قرارداد تازه‌تولیدشده را می‌توان در این وضعیت قرار داد.");

        if (outcome == ContractStatus.DraftGenerated)
            return;

        TransitionTo(ContractStatus.Negotiation);
        if (outcome == ContractStatus.PendingSignature)
            AcceptCurrentVersion(partyId);
    }

    public ContractVersion ProposeVersion(string body, Guid partyId, Guid userId, string? changeSummary)
    {
        EnsureParty(partyId);
        EnsureContentEditor(partyId);
        if (Status is not (ContractStatus.DraftGenerated or ContractStatus.Negotiation))
            throw new DomainException("contract.not.negotiable", "در این وضعیت امکان پیشنهاد نسخه جدید وجود ندارد.");

        if (Status == ContractStatus.DraftGenerated)
            TransitionTo(ContractStatus.Negotiation);

        var nextNumber = _versions.Count == 0 ? 1 : _versions.Max(v => v.VersionNumber) + 1;
        var version = ContractVersion.Create(Id, nextNumber, body, userId, changeSummary);
        _versions.Add(version);
        CurrentVersionId = version.Id;
        UpdatedAt = DateTime.UtcNow;
        Raise(new ContractVersionCreated(Id, version.Id, nextNumber));
        return version;
    }

    public void Cancel(Guid partyId)
    {
        EnsureParty(partyId);
        TransitionTo(ContractStatus.Cancelled);
    }

    public void AcceptCurrentVersion(Guid partyId)
    {
        EnsureParty(partyId);
        if (partyId == RequesterPartyId)
            throw new DomainException("contract.finalize.requester.forbidden", "متقاضی قرارداد نمی‌تواند قرارداد را برای امضا ارسال کند.");
        if (Status is not (ContractStatus.DraftGenerated or ContractStatus.Negotiation or ContractStatus.Final))
            throw new DomainException("contract.cannot.finalize", "این قرارداد قابل نهایی‌سازی نیست.");

        var current = CurrentVersion();
        current.MarkFinal();
        TransitionTo(ContractStatus.Final);
        // payment part
        // if (RequiresPayment)
        //     TransitionTo(ContractStatus.PendingInvoice);
        // else
        // {
        TransitionTo(ContractStatus.PendingSignature);
        EnsureSignatureSlots();
        // }
        Raise(new ContractSubmitted(Id));
    }

    public void EnsureCanIssueInvoice()
    {
        if (!RequiresPayment)
            throw new DomainException("contract.payment.not.required", "این قرارداد مشمول پرداخت نیست.");
        if (Status is not (ContractStatus.PendingInvoice or ContractStatus.PendingPayment))
            throw new DomainException("contract.not.awaiting.invoice", "صدور صورتحساب فقط در انتظار صدور صورتحساب مجاز است.");
    }

    public void MarkInvoiceIssued()
    {
        EnsureCanIssueInvoice();
        if (Status == ContractStatus.PendingInvoice)
            TransitionTo(ContractStatus.PendingPayment);
    }

    public void ReleaseForSignature()
    {
        if (Status != ContractStatus.PendingPayment)
            throw new DomainException("contract.not.payable", "امضا فقط پس از واریز به کیف طرف قرارداد مجاز است.");
        TransitionTo(ContractStatus.PendingSignature);
        EnsureSignatureSlots();
    }

    public void RequestOtp(Guid partyId, string otpHash, DateTime expiresAt)
    {
        EnsureParty(partyId);
        // payment part
        SkipPaymentWaitForSignature();
        if (Status is not (ContractStatus.PendingSignature or ContractStatus.PartiallySigned))
            throw new DomainException("contract.not.signable", "قرارداد در وضعیت امضا نیست.");

        EnsureSignatureSlots();
        var signature = SignatureFor(partyId);
        signature.SetOtp(otpHash, expiresAt);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Sign(Guid partyId, Guid userId, string? ipAddress, string? phone)
    {
        EnsureParty(partyId);
        // payment part
        SkipPaymentWaitForSignature();
        if (Status is not (ContractStatus.PendingSignature or ContractStatus.PartiallySigned))
            throw new DomainException("contract.not.signable", "قرارداد در وضعیت امضا نیست.");

        var signature = SignatureFor(partyId);
        signature.Complete(userId, ipAddress, phone);
        Raise(new ContractSigned(Id,  partyId, userId));

        var signedCount = _signatures.Count(s => s.Status == SignatureStatus.Signed);
        if (signedCount == 1)
            TransitionTo(ContractStatus.PartiallySigned);
        else if (signedCount >= 2)
        {
            TransitionTo(ContractStatus.Signed);
            Activate();
        }

        UpdatedAt = DateTime.UtcNow;
    }

    public ContractVersion CurrentVersion()
        => _versions.Single(v => v.Id == CurrentVersionId);

    public bool IsParty(Guid partyId)
        => partyId == RequesterPartyId || partyId == TargetPartyId;

    public void SetRequiresPayment(bool requiresPayment, PaymentResponsibility? paymentResponsibility = null)
    {
        if (Status is not (ContractStatus.DraftGenerated or ContractStatus.Negotiation))
            throw new DomainException("contract.payment.locked", "پس از نهایی‌سازی امکان تغییر وضعیت پرداخت وجود ندارد.");
        ApplyPaymentSettings(requiresPayment, paymentResponsibility);
        UpdatedAt = DateTime.UtcNow;
    }

    private void ApplyPaymentSettings(bool requiresPayment, PaymentResponsibility? paymentResponsibility)
    {
        PaymentResponsibility = PaymentResponsibilityRules.Normalize(
            requiresPayment,
            RequesterManagesContract,
            paymentResponsibility,
            PaymentResponsibility);
        RequiresPayment = requiresPayment;
    }

    public void SetEffectivePeriod(string start, string end)
    {
        if (Status is ContractStatus.Active or ContractStatus.Expired or ContractStatus.Terminated or ContractStatus.Cancelled)
            throw new DomainException("contract.dates.locked", "تاریخ قرارداد در این وضعیت قابل تغییر نیست.");
        ContractDateRules.EnsureRange(start, end);
        EffectiveFrom = ContractDateRules.Parse(start);
        EffectiveTo = ContractDateRules.Parse(end);
        UpdatedAt = DateTime.UtcNow;
    }

    private void Activate()
    {
        TransitionTo(ContractStatus.Active);
        Raise(new ContractActivated(Id,  ContractNumber));
    }

    // payment part
    private void SkipPaymentWaitForSignature()
    {
        if (Status == ContractStatus.PendingInvoice)
            TransitionTo(ContractStatus.PendingPayment);
        if (Status == ContractStatus.PendingPayment)
            ReleaseForSignature();
    }

    private void EnsureSignatureSlots()
    {
        if (_signatures.All(s => s.PartyId != RequesterPartyId))
            _signatures.Add(Signature.Pending(Id, RequesterPartyId));
        if (_signatures.All(s => s.PartyId != TargetPartyId))
            _signatures.Add(Signature.Pending(Id, TargetPartyId));
    }

    private Signature SignatureFor(Guid partyId)
        => _signatures.SingleOrDefault(s => s.PartyId == partyId)
           ?? throw new DomainException("signature.missing", "امضای این طرف تعریف نشده است.");

    private void EnsureParty(Guid partyId)
    {
        if (!IsParty(partyId))
            throw new DomainException("contract.party.forbidden", "این طرف در قرارداد حضور ندارد.");
    }

    private void EnsureContentEditor(Guid partyId)
    {
        if (partyId != ContentEditorPartyId)
            throw new DomainException(
                "contract.body.editor.forbidden",
                "فقط طرف مسئول متن قرارداد می‌تواند نسخه جدید پیشنهاد کند.");
    }

    private void TransitionTo(ContractStatus next)
    {
        ContractStatusMachine.EnsureCanTransition(Status, next);
        var previous = Status;
        Status = next;
        UpdatedAt = DateTime.UtcNow;
        Raise(new ContractStatusChanged(Id, previous, next));
    }
}
