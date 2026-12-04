using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;
//todo: it is not used any more
public sealed class ContractRequestAttachment : Entity
{
    public Guid ContractRequestId { get; private set; }
    public ContractRequest ContractRequest { get; private set; } = null!;
    public Guid UploadedByUserId { get; private set; }
    // The uploading party is UploadedByUser.Party; a user only acts for its own party.
    public User UploadedByUser { get; private set; } = null!;
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string StoragePath { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }

    private ContractRequestAttachment() { }

    internal static ContractRequestAttachment Create(
        Guid contractRequestId,
        Guid uploadedByUserId,
        string fileName,
        string contentType,
        string storagePath,
        long sizeBytes)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new DomainException("request.file.name", "نام پرونده الزامی است.");
        if (uploadedByUserId == Guid.Empty)
            throw new DomainException("request.file.user", "کاربر بارگذاری‌کننده الزامی است.");

        return new ContractRequestAttachment
        {
            Id = Guid.NewGuid(),
            ContractRequestId = contractRequestId,
            UploadedByUserId = uploadedByUserId,
            FileName = fileName.Trim(),
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType.Trim(),
            StoragePath = storagePath,
            SizeBytes = sizeBytes,
            CreatedAt = DateTime.UtcNow
        };
    }
}
