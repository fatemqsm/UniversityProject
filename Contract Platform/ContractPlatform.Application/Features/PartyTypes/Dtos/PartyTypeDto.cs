using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.PartyTypes.Dtos;

public sealed record PartyTypeLookupDto(int Id, string Code, string Name, bool IsActive);

public sealed record PartyTypeDto(
    int Id,
    string Code,
    string Name,
    string? Description = null,
    int DisplayOrder = 0,
    bool IsActive = true)
{
    public static PartyTypeDto From(PartyType type)
        => new(type.Id, type.Code, type.Name, type.Description, type.DisplayOrder, type.IsActive);
}
