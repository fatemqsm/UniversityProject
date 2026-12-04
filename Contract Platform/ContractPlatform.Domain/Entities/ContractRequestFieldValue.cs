using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractRequestFieldValue : Entity
{
    public Guid ContractRequestId { get; private set; }
    public ContractRequest ContractRequest { get; private set; } = null!;
    public Guid FieldId { get; private set; }
    public ContractTemplateField Field { get; private set; } = null!;
    //todo: i think it is not necessary 
    public string FieldKey { get; private set; } = string.Empty;
    public string? Value { get; private set; }

    private ContractRequestFieldValue() { }

    internal static ContractRequestFieldValue Create(
        Guid contractRequestId,
        Guid fieldId,
        string fieldKey,
        string? value)
    {
        return new ContractRequestFieldValue
        {
            Id = Guid.NewGuid(),
            ContractRequestId = contractRequestId,
            FieldId = fieldId,
            FieldKey = fieldKey,
            Value = value,
            CreatedAt = DateTime.UtcNow
        };
    }

    internal void SetValue(string? value)
    {
        Value = value;
        UpdatedAt = DateTime.UtcNow;
    }
}
