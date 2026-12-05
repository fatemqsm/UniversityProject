using ContractPlatform.Application.Features.PartyTypes.Dtos;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Dtos;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="FromPartyType">اطلاعات نوع طرف مبدأ.</param>
/// <param name="ToPartyType">اطلاعات نوع طرف مقصد.</param>
/// <param name="ContractType">نوع قرارداد.</param>
public sealed record PartyTypeContractRuleDto(int Id, PartyTypeDto FromPartyType, PartyTypeDto ToPartyType, string ContractType);
