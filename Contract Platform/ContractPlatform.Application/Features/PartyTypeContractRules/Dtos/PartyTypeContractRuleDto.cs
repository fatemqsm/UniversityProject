using ContractPlatform.Application.Features.PartyTypes.Dtos;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Dtos;

public sealed record PartyTypeContractRuleDto(int Id, PartyTypeDto FromPartyType, PartyTypeDto ToPartyType, string ContractType);
