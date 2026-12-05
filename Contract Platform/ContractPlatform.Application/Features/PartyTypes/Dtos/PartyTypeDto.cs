using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.PartyTypes.Dtos;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Code">کد رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
public sealed record PartyTypeLookupDto(int Id, string Code, string Name, bool IsActive);

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Code">کد رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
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
