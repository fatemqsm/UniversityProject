namespace ContractPlatform.Application.Features.Tenants.Dtos;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Code">کد رکورد.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
public sealed record TenantDto(Guid Id, string Name, string Code, bool IsActive);
