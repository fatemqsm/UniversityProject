using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Contracts;

public sealed record ContractListItemDto(
    Guid Id,
    string ContractNumber,
    string Status,
    string RequesterName,
    string TargetName,
    int CurrentVersion,
    DateTime CreatedAt,
    string? EffectiveFrom,
    string? EffectiveTo,
    string? ExpirationStatus = null)
{
    public string StatusLabel => AuditText.Label(Status);
    public string? ExpirationStatusLabel => ExpirationStatus is null ? null : AuditText.Label(ExpirationStatus);
}

public sealed record ContractVersionDto(Guid Id, string Body);

public sealed record SignatureDto(
    Guid Id,
    Guid PartyId,
    string PartyName,
    string Status,
    DateTime? SignedAt,
    DateTime? OtpExpiresAt,
    string? Phone)
{
    public string StatusLabel => AuditText.Label(Status);
}

public sealed record ContractDetailDto(
    Guid Id,
    string ContractNumber,
    string ContractType,
    string Status,
    Guid RequesterPartyId,
    string RequesterName,
    Guid TargetPartyId,
    string TargetName,
    Guid CurrentVersionId,
    string? EffectiveFrom,
    string? EffectiveTo,
    IReadOnlyList<ContractVersionDto> Versions,
    IReadOnlyList<SignatureDto> Signatures,
    string? ExpirationStatus = null)
{
    public string StatusLabel => AuditText.Label(Status);
    public string? ExpirationStatusLabel => ExpirationStatus is null ? null : AuditText.Label(ExpirationStatus);
}

public sealed record AuditLogDto(
    Guid Id,
    string Action,
    string EntityType,
    Guid? UserId,
    Guid? ContractId,
    int? VersionNumber,
    string? PreviousStatus,
    string? NewStatus,
    DateTime CreatedAt);

public sealed record GetContractByIdQuery(Guid Id) : IRequest<BaseResult<ContractDetailDto>>;

public sealed record CreateContractVersionCommand(Guid ContractId, string Body, string? ChangeSummary)
    : IRequest<BaseResult<ContractVersionDto>>;

public sealed record AcceptContractVersionCommand(Guid ContractId, int? AmountRial, string? BaleBotToken, string? BaleWalletId)
    : IRequest<BaseResult<ContractDetailDto>>;

public sealed record RequestSignatureOtpCommand(Guid ContractId) : IRequest<BaseResult<RequestOtpResult>>;

public sealed record RequestOtpResult(string Message, string? DevCode, DateTime ExpiresAt);

public sealed record SignContractCommand(Guid ContractId, string OtpCode) : IRequest<BaseResult<ContractDetailDto>>;

public sealed record GetContractAuditQuery(Guid ContractId) : IRequest<BaseResult<IReadOnlyList<AuditLogDto>>>;

public sealed class CreateContractVersionValidator : AbstractValidator<CreateContractVersionCommand>
{
    public CreateContractVersionValidator()
    {
        RuleFor(x => x.Body).NotEmpty();
        RuleFor(x => x.ContractId).NotEmpty();
    }
}

public sealed class AcceptContractVersionValidator : AbstractValidator<AcceptContractVersionCommand>
{
    public AcceptContractVersionValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
        // payment part
        // RuleFor(x => x.AmountRial)
        //     .GreaterThan(0)
        //     .When(x => x.AmountRial.HasValue);
        // RuleFor(x => x.BaleBotToken)
        //     .MaximumLength(100)
        //     .When(x => !string.IsNullOrWhiteSpace(x.BaleBotToken));
        // RuleFor(x => x.BaleWalletId)
        //     .MaximumLength(100)
        //     .When(x => !string.IsNullOrWhiteSpace(x.BaleWalletId));
    }
}

public sealed class SignContractValidator : AbstractValidator<SignContractCommand>
{
    public SignContractValidator()
    {
        RuleFor(x => x.OtpCode).NotEmpty().Length(6);
    }
}

public sealed class GetContractByIdHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<GetContractByIdQuery, BaseResult<ContractDetailDto>>
{
    public async Task<BaseResult<ContractDetailDto>> Handle(GetContractByIdQuery request, CancellationToken cancellationToken)
    {
        var detail = await ContractMapper.GetAsync(db, user, request.Id, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        return BaseResult.Ok(detail);
    }
}

public sealed class CreateContractVersionHandler(
    IContractRepository contracts,
    IAppDbContext db,
    ICurrentUser user,
    IFileStorage files,
    IAuditLogger audit) : IRequestHandler<CreateContractVersionCommand, BaseResult<ContractVersionDto>>
{
    public async Task<BaseResult<ContractVersionDto>> Handle(CreateContractVersionCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");

        var partyId = user.RequireActingPartyOn(contract.RequesterPartyId, contract.TargetPartyId);
        var version = contract.ProposeVersion(request.Body, partyId, user.UserId, request.ChangeSummary);

        var path = $"{user.TenantId}/{contract.Id}/v{version.VersionNumber}.txt";
        try
        {
            path = await files.SaveTextAsync(path, version.Body, cancellationToken);
            contract.AttachDocument(Document.Create(
                contract.Id, version.Id,
                $"contract-v{version.VersionNumber}.txt", "text/plain", path, version.Body.Length));
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            try
            {
                await files.DeleteAsync(path, CancellationToken.None);
            }
            catch
            {
                // Best-effort cleanup of a newly written file.
            }
            throw;
        }
        await audit.WriteAsync(
            AuditAction.ContractVersionCreated, AuditEntityType.Contract, contract.Id, contract.Id, version.VersionNumber,
            data: new { request.ChangeSummary },
            cancellationToken: cancellationToken);

        return BaseResult.Ok(new ContractVersionDto(version.Id, version.Body));
    }
}

public sealed class AcceptContractVersionHandler(
    IContractRepository contracts,
    IContractPaymentRepository payments,
    IPartyRepository parties,
    IAppDbContext db,
    IBaleBotClient bale,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<AcceptContractVersionCommand, BaseResult<ContractDetailDto>>
{
    public async Task<BaseResult<ContractDetailDto>> Handle(AcceptContractVersionCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");

        var partyId = user.RequireActingPartyOn(contract.RequesterPartyId, contract.TargetPartyId);
        var previous = contract.Status;
        // payment part
        _ = payments;
        _ = parties;
        _ = bale;
        // ContractPaymentIssue.EnsureAmountWhenPayee(user, contract, request.AmountRial);
        // if (contract.RequiresPayment)
        // {
        //     var existing = await payments.GetOpenByContractIdAsync(user.TenantId, contract.Id, cancellationToken);
        //     if (existing is not null)
        //         throw new DomainException("payment.already.open", "برای این قرارداد یک پرداخت باز وجود دارد.");
        // }

        contract.AcceptCurrentVersion(partyId);
        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractFinalized, AuditEntityType.Contract, contract.Id, contract.Id, contract.CurrentVersion().VersionNumber,
            previous, contract.Status,
            cancellationToken: cancellationToken);
        // payment part
        // if (contract.RequiresPayment)
        // {
        //     var payment = await ContractPaymentIssue.CreateInvoiceIfCurrentUserIsPayeeAsync(
        //         contract,
        //         user,
        //         request.AmountRial,
        //         request.BaleBotToken,
        //         request.BaleWalletId,
        //         parties,
        //         payments,
        //         bale,
        //         user.TenantId,
        //         cancellationToken);
        //     await db.SaveChangesAsync(cancellationToken);
        //     await audit.WriteAsync(
        //         "ContractFinalized", "Contract", contract.Id, contract.Id, contract.CurrentVersion().VersionNumber,
        //         previous, contract.Status.ToString(),
        //         cancellationToken: cancellationToken);
        //     if (payment is not null)
        //     {
        //         await audit.WriteAsync(
        //             "ContractPaymentIssued",
        //             "ContractPayment",
        //             payment.Id,
        //             contract.Id,
        //             data: new { payment.AmountRial, payment.PayeeWalletId },
        //             cancellationToken: cancellationToken);
        //     }
        // }
        // else
        // {
        //     await db.SaveChangesAsync(cancellationToken);
        //     await audit.WriteAsync(
        //         "ContractFinalized", "Contract", contract.Id, contract.Id, contract.CurrentVersion().VersionNumber,
        //         previous, contract.Status.ToString(),
        //         cancellationToken: cancellationToken);
        // }

        return BaseResult.Ok((await ContractMapper.GetAsync(db, user, contract.Id, cancellationToken))!);
    }
}

public sealed class RequestSignatureOtpHandler(
    IContractRepository contracts,
    IAppDbContext db,
    ICurrentUser user,
    IOtpService otp,
    IPhoneOtpService phoneOtp,
    OtpOptions otpOptions,
    IAuditLogger audit) : IRequestHandler<RequestSignatureOtpCommand, BaseResult<RequestOtpResult>>
{
    public async Task<BaseResult<RequestOtpResult>> Handle(RequestSignatureOtpCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");

        var partyId = user.RequireActingPartyOn(contract.RequesterPartyId, contract.TargetPartyId);
        var phone = await db.Parties.AsNoTracking()
            .Where(p => p.TenantId == user.TenantId && p.Id == partyId)
            .Select(p => p.Phone)
            .FirstOrDefaultAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(phone))
            throw new DomainException("otp.phone.missing", "شماره موبایل طرف قرارداد برای ارسال کد تأیید ثبت نشده است.");

        var code = otp.GenerateCode();
        var expires = DateTime.UtcNow.AddSeconds(otpOptions.ExpirationInSeconds);
        contract.RequestOtp(partyId, otp.Hash(code), expires);
        await db.SaveChangesAsync(cancellationToken);
        await phoneOtp.StoreAndSendAsync(phone, PhoneOtpPurposes.ContractSignature, code, cancellationToken);
        await audit.WriteAsync(AuditAction.SignatureOtpRequested, AuditEntityType.Contract, contract.Id, contract.Id, cancellationToken: cancellationToken);

        return BaseResult.Ok(new RequestOtpResult("کد تأیید ارسال شد.", otpOptions.ReturnDevCode ? code : null, expires));
    }
}

public sealed class SignContractHandler(
    IContractRepository contracts,
    IAppDbContext db,
    ICurrentUser user,
    IOtpService otp,
    IPhoneOtpService phoneOtp,
    IAuditLogger audit) : IRequestHandler<SignContractCommand, BaseResult<ContractDetailDto>>
{
    public async Task<BaseResult<ContractDetailDto>> Handle(SignContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");

        var partyId = user.RequireActingPartyOn(contract.RequesterPartyId, contract.TargetPartyId);
        var signature = contract.Signatures.SingleOrDefault(s => s.PartyId == partyId)
            ?? throw new NotFoundException("چالش امضا یافت نشد. ابتدا کد تأیید را درخواست کنید.");

        if (!signature.HasValidOtpChallenge || signature.OtpHash is null || !otp.Verify(request.OtpCode, signature.OtpHash))
            throw new DomainOtpException("کد تأیید نادرست یا منقضی است.");

        var previous = contract.Status;
        var phone = await db.Parties.AsNoTracking()
            .Where(p => p.TenantId == user.TenantId && p.Id == partyId)
            .Select(p => p.Phone)
            .FirstOrDefaultAsync(cancellationToken);
        contract.Sign(partyId, user.UserId, user.IpAddress, phone);
        await db.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(phone))
        {
            try
            {
                await phoneOtp.RemoveAsync(phone, PhoneOtpPurposes.ContractSignature, cancellationToken);
            }
            catch
            {
                // Signature is already persisted; Redis TTL still expires the copy.
            }
        }
        await audit.WriteAsync(
            AuditAction.ContractSigned, AuditEntityType.Contract, contract.Id, contract.Id, contract.CurrentVersion().VersionNumber,
            previous, contract.Status,
            cancellationToken: cancellationToken);

        return BaseResult.Ok((await ContractMapper.GetAsync(db, user, contract.Id, cancellationToken))!);
    }
}

public sealed class GetContractAuditHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<GetContractAuditQuery, BaseResult<IReadOnlyList<AuditLogDto>>>
{
    public async Task<BaseResult<IReadOnlyList<AuditLogDto>>> Handle(GetContractAuditQuery request, CancellationToken cancellationToken)
    {
        var parties = await db.Contracts.AsNoTracking()
            .Where(c => c.Id == request.ContractId)
            .Select(c => new { c.RequesterPartyId, c.TargetPartyId })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        user.EnsureCanView(PermissionCatalog.ContractsViewAll, parties.RequesterPartyId, parties.TargetPartyId);

        return BaseResult.Ok<IReadOnlyList<AuditLogDto>>(await db.AuditLogs.AsNoTracking()
            .Where(a => a.TenantId == user.TenantId && a.ContractId == request.ContractId)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AuditLogDto(
                a.Id, AuditText.Action(a.Action), a.EntityType.ToString(), a.UserId, a.ContractId, a.VersionNumber,
                AuditText.Status(a.PreviousStatus), AuditText.Status(a.NewStatus), a.CreatedAt))
            .ToListAsync(cancellationToken));
    }
}

file static class ContractMapper
{
    public static async Task<ContractDetailDto?> GetAsync(IAppDbContext db, ICurrentUser user, Guid id, CancellationToken ct)
    {
        var contract = await db.Contracts.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (contract is null)
            return null;

        ContractAccess.EnsureCanView(user, contract);

        var parties = await db.Parties.AsNoTracking()
            .Where(p => p.Id == contract.RequesterPartyId || p.Id == contract.TargetPartyId)
            .Select(p => new { p.Id, p.Name, p.Phone })
            .ToDictionaryAsync(p => p.Id, ct);

        // A version's party is its author's party.
        var versions = await db.ContractVersions.AsNoTracking()
            .Where(v => v.ContractId == id)
            .OrderBy(v => v.VersionNumber)
            .Select(v => new { Version = v, PartyId = v.CreatedByUser.PartyId ?? Guid.Empty })
            .ToListAsync(ct);

        var signatures = await db.Signatures.AsNoTracking()
            .Where(s => s.ContractId == id)
            .ToListAsync(ct);

        var partyIds = versions.Select(v => v.PartyId).Concat(signatures.Select(s => s.PartyId)).Distinct().ToList();
        var extra = await db.Parties.AsNoTracking()
            .Where(p => partyIds.Contains(p.Id))
            .Select(p => new { p.Id, p.Name, p.Phone })
            .ToDictionaryAsync(p => p.Id, ct);
        foreach (var kv in extra)
            parties[kv.Key] = kv.Value;

        var signerIds = signatures
            .Where(s => s.SignedByUserId.HasValue)
            .Select(s => s.SignedByUserId!.Value)
            .Distinct()
            .ToList();
        var signerNames = signerIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await db.Users.AsNoTracking()
                .Where(u => signerIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.DisplayName, ct);

        var hideBody = !ContractAccess.CanViewBody(user, contract);

        string PartyName(Guid partyId)
            => parties.TryGetValue(partyId, out var party) ? party.Name : "—";

        string SignerName(Signature signature)
        {
            if (signature.SignedByUserId is Guid userId &&
                signerNames.TryGetValue(userId, out var signedName) &&
                !string.IsNullOrWhiteSpace(signedName))
                return signedName;
            return PartyName(signature.PartyId);
        }

        return new ContractDetailDto(
            contract.Id,
            contract.ContractNumber,
            contract.ContractType,
            contract.Status.ToString(),
            contract.RequesterPartyId,
            PartyName(contract.RequesterPartyId),
            contract.TargetPartyId,
            PartyName(contract.TargetPartyId),
            contract.CurrentVersionId,
            contract.EffectiveFrom,
            contract.EffectiveTo,
            versions.Select(x => new ContractVersionDto(
                x.Version.Id, hideBody ? string.Empty : x.Version.Body)).ToList(),
            signatures.Select(s => new SignatureDto(
                s.Id, s.PartyId, SignerName(s),
                s.Status.ToString(), s.SignedAt,
                s.HasValidOtpChallenge ? s.OtpExpiresAt : null,
                !string.IsNullOrWhiteSpace(s.Phone)
                    ? s.Phone
                    : parties.TryGetValue(s.PartyId, out var party) ? party.Phone : null)).ToList(),
            ContractExpirationRules.Resolve(contract.EffectiveFrom, contract.EffectiveTo, DateTime.UtcNow)?.ToString());
    }
}

public sealed class DomainOtpException : Exception
{
    public string Code { get; } = "otp.invalid";
    public DomainOtpException(string message) : base(message) { }
}
