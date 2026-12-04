using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;
//todo: it is not necessary any more
public sealed class Document : Entity
{
    public Guid ContractId { get; private set; }
    public Contract Contract { get; private set; } = null!;
    public Guid? ContractVersionId { get; private set; }
    public ContractVersion? ContractVersion { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string StoragePath { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }

    private Document() { }

    public static Document Create(
        Guid contractId,
        Guid? contractVersionId,
        string fileName,
        string contentType,
        string storagePath,
        long sizeBytes)
    {
        return new Document
        {
            Id = Guid.NewGuid(),
            ContractId = contractId,
            ContractVersionId = contractVersionId,
            FileName = fileName,
            ContentType = contentType,
            StoragePath = storagePath,
            SizeBytes = sizeBytes,
            CreatedAt = DateTime.UtcNow
        };
    }
}
